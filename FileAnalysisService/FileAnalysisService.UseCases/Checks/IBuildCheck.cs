using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Checks;

public interface IBuildCheck
{
    string Name { get; }

    CheckResult Run(CheckContext context);
}
