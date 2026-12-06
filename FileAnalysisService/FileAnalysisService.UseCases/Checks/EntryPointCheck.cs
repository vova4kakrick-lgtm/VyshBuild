using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Checks;

internal sealed class EntryPointCheck : IBuildCheck
{
    public string Name => "Проверяем точку входа";

    public CheckResult Run(CheckContext context)
    {
        if (!context.IsArchive)
            return new CheckResult(Name, false, "Нельзя проверить: архив не открывается");

        var found = context.ArchivePaths!.FirstOrDefault(path =>
            Path.GetFileName(path) == "Program.cs");

        return found is not null
            ? new CheckResult(Name, true, $"Найдена: {found}")
            : new CheckResult(Name, false, "Не найдена точка входа (Program.cs)");
    }
}
