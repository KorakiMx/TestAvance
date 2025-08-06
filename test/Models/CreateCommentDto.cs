namespace test.Models;
//clase de comentario para la transferencia del objeto, solo para encapsular lo necesario para evitar inyecciones
//inecesarias, creacion propia
public class CreateCommentDto
{
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string CommentText { get; set; } = string.Empty;
}

