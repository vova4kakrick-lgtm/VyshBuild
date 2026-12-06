using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Checks;

internal sealed class ZipArchiveCheck : IBuildCheck
{
    public string Name => "Проверяем формат архива";

    public CheckResult Run(CheckContext context)
    {
        if (!context.IsArchive)
            return new CheckResult(Name, false, $"Архив не открывается: {context.ArchiveError}");

        return context.ArchivePaths!.Count > 0
            ? new CheckResult(Name, true, $"Файлов в архиве: {context.ArchivePaths.Count}")
            : new CheckResult(Name, false, "Архив пустой");
    }
}
