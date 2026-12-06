namespace FileAnalysisService.UseCases.FileStoring;

public sealed class StoreUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
