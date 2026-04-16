using System;

namespace TimHanewich.Ollama
{
    public class ChatResponse
    {
        public string Model {get; set;}
        public DateTimeOffset CreatedAt {get; set;}
        public Message Message {get; set;}
        public int InputTokens {get; set;}
        public int OutputTokens {get; set;}
    }
}