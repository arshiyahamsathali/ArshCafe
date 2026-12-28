namespace RestaurantManagement.Api.Services;

public enum ServiceError
{
    None,
    NotFound,
    Invalid,
    Conflict
}

public class ServiceResult<T>
{
    public ServiceError Error { get; private set; } = ServiceError.None;
    public string? Message { get; private set; }
    public T? Value { get; private set; }

    public bool Succeeded => Error == ServiceError.None;

    public static ServiceResult<T> Ok(T value) => new() { Value = value };

    public static ServiceResult<T> Fail(ServiceError error, string message)
        => new() { Error = error, Message = message };
}
