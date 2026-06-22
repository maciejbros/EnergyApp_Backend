namespace DTO.ExternalApi;

public class ApiErrorDto
{
    public ApiErrorDetailsDto Error { get; set; } = new();
}

public class ApiErrorDetailsDto
{
    public string Code { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}