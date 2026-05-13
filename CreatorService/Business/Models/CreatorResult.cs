namespace CreatorService.Business.Models;

public class CreatorResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
}

public class CreatorResult<T> : CreatorResult
{
    public T? Result { get; set; }
}