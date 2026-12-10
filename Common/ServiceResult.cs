namespace FarmaciaV1Api.Common;

// Resultado simple para que el Service le diga al Controller qué pasó (200, 400 o 404).
public class ServiceResult<T>
{
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public bool IsNotFound { get; private set; }

    public static ServiceResult<T> Success(T data) => new() { Data = data };
    public static ServiceResult<T> Invalid(string error) => new() { Error = error };
    public static ServiceResult<T> Missing(string error) => new() { Error = error, IsNotFound = true };
}
