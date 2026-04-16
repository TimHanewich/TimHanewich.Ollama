using System;
using TimHanewich.Ollama;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace OllamaTesting
{
    public class Program
    {
        public static void Main(string[] args)
        {
            TestAsync().Wait();
        }

        public static async Task TestAsync()
        {
            ChatRequest req = new ChatRequest();
            req.Messages.Add(new Message(Role.user, "What is the temperature in Chicago?"));
            req.Model = "qwen3.5:0.8b";
            
            //Add tool
            Tool t = new ("check_weather", "Check the weather for any city.");
            t.Parameters.Add(new ToolInputParameter("city", "The name of the city to check the weather for, e.g. 'atlanta' or 'boston'"));
            req.Tools.Add(t);
            


            OllamaClient ollama = new OllamaClient();
            ChatResponse resp = await ollama.ChatAsync(req);
            Console.WriteLine(JsonConvert.SerializeObject(resp, Formatting.Indented));
        }
    }
}