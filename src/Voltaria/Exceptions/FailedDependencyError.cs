namespace Voltaria;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class FailedDependencyError(object body)
    : VoltariaApiApiException("FailedDependencyError", 424, body);
