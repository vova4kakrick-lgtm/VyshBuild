using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Checks;

internal sealed class NotOnlyDocsCheck : IBuildCheck
{
    private static readonly string[] DocExtensions = [".md", ".txt"];

    public string Name => "Проверяем наличие исходного кода";

    public CheckResult Run(CheckContext context)
    {
        if (!context.IsArchive)
            return new CheckResult(Name, false, "Нельзя проверить: архив не открывается");

        var codeFiles = context.ArchivePaths!.Count(path =>
            !DocExtensions.Contains(Path.GetExtension(path)));

        return codeFiles > 0
            ? new CheckResult(Name, true, $"Файлов кроме документации: {codeFiles}")
            : new CheckResult(Name, false, "В архиве только документация (.md, .txt)");
    }
}
