namespace test.Models;

public class SentimentSummaryDto
{
    public int TotalComments { get; set; }
    public Dictionary<string,int> SentimentCounts { get; set; } = new();
}
