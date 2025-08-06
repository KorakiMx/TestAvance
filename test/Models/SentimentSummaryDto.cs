namespace test.Models;
//clase para el totoal de comentarios que se inyectan, creacion propia
public class SentimentSummaryDto
{
    public int TotalComments { get; set; }
    public Dictionary<string,int> SentimentCounts { get; set; } = new();
}
