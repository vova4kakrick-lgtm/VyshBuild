using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Checks;

internal sealed class NotEmptyCheck : IBuildCheck
{
    public string Name => "Проверяем размер файла";

    public CheckResult Run(CheckContext context) =>
        context.FileSize > 0
            ? new CheckResult(Name, true, $"Размер: {context.FileSize} байт")
            : new CheckResult(Name, false, "Размер файла 0 байт");
}
