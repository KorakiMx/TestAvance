namespace test.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using test.Data;
using test.Models;
using test.Services;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly SentimentAnalyzer _analyzer;

public CommentsController(ApplicationDbContext context, SentimentAnalyzer analyzer)
{
    _context  = context;
    _analyzer = analyzer;
}
[HttpGet]
public async Task<ActionResult<List<Comment>>> GetComments(
    [FromQuery] int? productId,
    [FromQuery] string? sentiment)
{
    IQueryable<Comment> query = _context.Comments;

    if (productId.HasValue)
        query = query.Where(c => c.ProductId == productId.Value);

    if (!string.IsNullOrWhiteSpace(sentiment))
    {
        var s = sentiment.ToLower();
        query = query.Where(c => c.Sentiment.ToLower() == s);
    }

    query = query.OrderByDescending(c => c.CreatedAt);

    var list = await query.ToListAsync();
    return list;
}



    [HttpPost]
    public async Task<ActionResult<Comment>> PostComment([FromBody] CreateCommentDto dto)
    {
        // 1) Mapear el DTO a la entidad, excepto Sentiment
        var comment = new Comment
        {
            ProductId   = dto.ProductId,
            UserId      = dto.UserId,
            CommentText = dto.CommentText,
            CreatedAt   = DateTime.UtcNow
        };

        // 2) Clasificar sentimiento con GPT
        comment.Sentiment = await _analyzer.ClassifyAsync(comment.CommentText);

        // 3) Guardar en base de datos
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        // 4) Devolver 201 Created con ubicación del recurso
        return CreatedAtAction(
            nameof(GetComments),
            new { id = comment.Id },
            comment
        );
    }

[HttpGet("sentiment-summary")]
public async Task<ActionResult<SentimentSummaryDto>> GetSentimentSummary()
{
    // Total de comentarios
    var total = await _context.Comments.CountAsync();

    // Conteo por sentimiento
    var groups = await _context.Comments
        .GroupBy(c => c.Sentiment)
        .Select(g => new { Sentiment = g.Key, Count = g.Count() })
        .ToListAsync();

    var dict = groups.ToDictionary(x => x.Sentiment, x => x.Count);

    return new SentimentSummaryDto
    {
        TotalComments   = total,
        SentimentCounts = dict
    };
}


}
