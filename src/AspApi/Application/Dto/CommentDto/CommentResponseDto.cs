namespace AspApi.Dto;
public class CommentResponseDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string FullName { get; set; }=string.Empty;
}
