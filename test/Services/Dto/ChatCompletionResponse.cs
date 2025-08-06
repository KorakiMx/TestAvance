namespace test.Services.Dto
{
    public class ChatCompletionResponse
    {
        public Choice[] choices { get; set; } = default!;
    }
    public class Choice
    {
        public Message message { get; set; } = default!;
    }
    public class Message
    {
        public string content { get; set; } = string.Empty;
    }
}
