namespace test.Models;

public class CreateCommentDto
{
    public int ProductId { get; set; }
    public int UserId    { get; set; }
    public string CommentText { get; set; } = string.Empty;
}

