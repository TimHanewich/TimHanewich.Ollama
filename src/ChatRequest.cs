using System;
using TimHanewich.AgentFramework;

namespace TimHanewich.Ollama
{
    public class ChatRequest
    {
        public string Model {get; set;}
        public List<Message> Messages {get; set;}
        public List<Tool> Tools {get; set;}

        public ChatRequest()
        {
            Model = string.Empty;
            Messages = new List<Message>();
            Tools = new List<Tool>();
        }
    }
}