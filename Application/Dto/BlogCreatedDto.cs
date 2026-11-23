namespace AspApi.Dto;

public record BlogCreatedDto
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
};