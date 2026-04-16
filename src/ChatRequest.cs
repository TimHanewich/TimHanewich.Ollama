using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TimHanewich.Ollama
{
    public class ChatRequest
    {
        public string Model {get; set;}
        public List<Message> Messages {get; set;}
        public List<Tool> Tools {get; set;}
        public bool JsonMode {get; set;}

        public ChatRequest()
        {
            Model = string.Empty;
            Messages = new List<Message>();
            Tools = new List<Tool>();
            JsonMode = false;
        }

        public JObject ToJSON()
        {
            JObject body = new JObject();

            //Add ollama specific stuff
            body.Add("model", Model);
            body.Add("stream", false);

            //Add messages
            JArray jmessages = new JArray();
            foreach (Message msg in Messages)
            {
                //Add new message
                JObject msgJson = new JObject();
                jmessages.Add(msgJson);

                //Add role
                msgJson.Add("role", msg.Role.ToString());
                
                //Add content
                if (msg.Content != null)
                {
                    msgJson.Add("content", msg.Content);
                }

                //tool calls?
                if (msg.ToolCalls.Length > 0)
                {
                    JArray ToolCallsJson = new JArray();
                    msgJson.Add("tool_calls", ToolCallsJson);
                    foreach (ToolCall tc in msg.ToolCalls)
                    {
                        JObject ToolCallJson = new JObject();
                        ToolCallsJson.Add(ToolCallJson);
                        JObject function = new JObject();
                        ToolCallJson.Add("function", function);
                        function.Add("name", tc.ToolName);
                        function.Add("arguments", tc.Arguments); //add as direct JSON (NOT encoded string like Azure OpenAI calls for)
                    }
                }
            }
            body.Add("messages", jmessages);

            //Add tools
            if (Tools.Count> 0)
            {
                JArray jtools = new JArray();
                foreach (Tool tool in Tools)
                {
                    jtools.Add(tool.ToJSON());
                }
                body.Add("tools", jtools);
            }

            //Json mode?
            if (JsonMode)
            {
                body.Add("format", "json");
            }
            
            //return
            return body;
        }
    }
}