using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Checks;

internal sealed class ProjectFileCheck : IBuildCheck
{
    private static readonly string[] ProjectExtensions = [".csproj", ".sln", ".slnx"];

    public string Name => "Проверяем файл проекта";

    public CheckResult Run(CheckContext context)
    {
        if (!context.IsArchive)
            return new CheckResult(Name, false, "Нельзя проверить: архив не открывается");

        var found = context.ArchivePaths!.FirstOrDefault(path =>
            ProjectExtensions.Contains(Path.GetExtension(path)));

        return found is not null
            ? new CheckResult(Name, true, $"Найден: {found}")
            : new CheckResult(Name, false, "Не найден файл проекта (.csproj, .sln или .slnx)");
    }
}
