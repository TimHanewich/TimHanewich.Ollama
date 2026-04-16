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
            req.Model = "qwen3.5:0.8b";
            req.Messages.Add(new Message(Role.user, "What is the temperature in Chicago?"));
            
            //Add tool
            Tool t = new ("check_weather", "Check the weather for any city.");
            t.Parameters.Add(new ToolInputParameter("city", "The name of the city to check the weather for, e.g. 'atlanta' or 'boston'"));
            req.Tools.Add(t);


            OllamaClient ollama = new OllamaClient();
            ChatResponse resp = await ollama.ChatAsync(req);
            Console.WriteLine(JsonConvert.SerializeObject(resp, Formatting.Indented));

            foreach (ToolCall tc in resp.Message.ToolCalls)
            {
                if (tc.ToolName == "check_weather")
                {
                    JProperty? prop_city = tc.Arguments.Property("city");
                    if (prop_city != null)
                    {
                        string city = prop_city.Value.ToString();
                        Console.WriteLine("Tool call for weather in " + city);

                        //Add message with tool call
                        req.Messages.Add(resp.Message);

                        //Tool response
                        Message tool_response = new Message();
                        tool_response.Role = Role.tool;
                        tool_response.Content = "Weather in " + city + " 72 and sunny.";
                        req.Messages.Add(tool_response);
                    }
                }
            }

            if (req.Messages.Count > 1)
            {
                Console.WriteLine("Re-prompting");
                Console.WriteLine(req.ToJSON());Console.ReadLine();
                ChatResponse resp2 = await ollama.ChatAsync(req);
                Console.WriteLine(JsonConvert.SerializeObject(resp2, Formatting.Indented));
            }



        }
    }
}