# ВышBuild

Сервис приёма домашних работ с проверкой «на сборку».

## Запуск

```bash
docker compose up --build
```

- API (через gateway): http://localhost:9000
- Swagger Store: http://localhost:5001/swagger
- Swagger Analyze: http://localhost:5002/swagger
- Логи сборок (Dozzle): http://localhost:9999

## Архитектура

- **File Storing Service (Store)** — сохраняет файл и данные о сдаче (студент, задание, время). Своя БД `file_storing`.
- **File Analysis Service (Analyze)** — забирает файл из Store, проверяет его, сохраняет отчёт и отдаёт отчёты. Своя БД `file_analysis`.
- **API Gateway (nginx)** — единая точка входа, перенаправляет запросы в нужный сервис.

Сервисы общаются по HTTP (REST/JSON). Общей базы нет.

## API

| Метод | Путь | Сервис | Что делает |
|---|---|---|---|
| POST | `/submissions` | Store | Загрузить работу (form-data: `studentId`, `assignmentId`, `file`) |
| GET | `/submissions/{id}` | Store | Данные о сдаче |
| GET | `/submissions/{id}/file` | Store | Скачать файл |
| POST | `/analyses` | Analyze | Проверить сдачу (JSON: `{ "submissionId": "..." }`) |
| GET | `/submissions/{id}/report` | Analyze | Отчёт по сдаче |
| GET | `/assignments/{assignmentId}/reports` | Analyze | Сводка по заданию |

## Сценарий сдачи

1. Клиент → Gateway → Store: `POST /submissions`. Store сохраняет файл и запись о сдаче, возвращает `submissionId`.
2. Клиент → Gateway → Analyze: `POST /analyses` с этим `submissionId`.
3. Analyze → Store: `GET /submissions/{id}` (данные) и `GET /submissions/{id}/file` (файл).
4. Analyze прогоняет проверки, сохраняет отчёт и возвращает его клиенту.
5. Преподаватель: `GET /assignments/{assignmentId}/reports` — по каждому студенту последняя сдача, успешна ли она и сколько было попыток.

## Если сервис недоступен

- **Store упал:** gateway отвечает `503` с текстом `File Storing Service недоступен`. Если Analyze не может достучаться до Store, он тоже отвечает `503`.
- **Analyze упал:** gateway отвечает `503` с текстом `File Analysis Service недоступен`. Загруженные файлы при этом сохраняются в Store.

## Алгоритм проверки

Принимаются только проекты на C# в виде zip-архива. Выполняется 5 проверок:

1. Файл не пустой.
2. Файл — рабочий zip-архив, и в нём есть файлы.
3. Есть файл проекта: `.csproj`, `.sln` или `.slnx`.
4. Есть точка входа: `Program.cs`.
5. В архиве есть не только документация (файлы `.md` и `.txt`).

Сборка успешна, если пройдены все 5 проверок. Почему так: реально компилировать код долго и сложно, а эти правила быстро отсекают типичные ошибки — пустой файл, битый архив, архив из одного README.

Каждая проверка — отдельный класс с интерфейсом `IBuildCheck`, поэтому новую проверку легко добавить.

## Визуализация

Analyze пишет в лог ход каждой сборки (OK/FAIL по каждой проверке и итог SUCCESS/FAILED). Лог можно смотреть в Dozzle: http://localhost:9999 → контейнер `file-analysis-service`.

## Роль ИИ

ИИ (Claude) использовался для:

- написания README;
- текстов: сообщения об ошибках, сообщения проверок, строки логов (только сам текст, не код);
- шаблонных файлов, которые в основном состоят из типовой настройки:
  - `ReportsEndpoints.cs`
  - `FileAnalysisDbContext.cs`
  - `FileStoringDbContext.cs`
- запушил код в репу.
Остальное сделано мной.
