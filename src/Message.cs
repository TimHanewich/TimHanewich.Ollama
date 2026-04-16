using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TimHanewich.Ollama
{
    public class Message
    {
        public Role Role {get; set;}
        public string? Thinking {get; set;}                //if there are thinking tokens
        public string? Content {get; set;}                 //if there is text content
        public ToolCall[] ToolCalls {get; set;}            //Used for messages from the model that calls tools

        public Message()
        {
            ToolCalls = new ToolCall[]{};
        }

        public Message(Role role, string content)
        {
            Role = role;
            Content = content;
            ToolCalls = new ToolCall[]{};
        }

        public static Message Parse(JObject message)
        {
            Message ToReturn = new Message();

            //get role
            JProperty? role = message.Property("role");
            if (role != null)
            {
                string rolestr = role.Value.ToString();
                if (rolestr == "system")
                {
                    ToReturn.Role = Role.system;
                }
                else if (rolestr == "user")
                {
                    ToReturn.Role = Role.user;
                }
                else if (rolestr == "assistant")
                {
                    ToReturn.Role = Role.assistant;
                }
                else if (rolestr == "tool")
                {
                    ToReturn.Role = Role.tool;
                }
            }

            //Get thinking
            JProperty? prop_thinking = message.Property("thinking");
            if (prop_thinking != null)
            {
                if (prop_thinking.Value.Type != JTokenType.Null)
                {
                    ToReturn.Thinking = prop_thinking.Value.ToString();
                }
            }

            //Get content
            JProperty? content = message.Property("content");
            if (content != null)
            {
                if (content.Value.Type != JTokenType.Null)
                {
                    ToReturn.Content = content.Value.ToString();
                }
            }

            //Get tool calls
            JToken? tool_calls = message.SelectToken("tool_calls");
            if (tool_calls != null)
            {
                List<ToolCall> ToolCallsMadeByModel = new List<ToolCall>();
                JArray tool_calls_ja = (JArray)tool_calls;
                foreach (JObject tool_call_jo in tool_calls_ja)
                {
                    ToolCall tc = ToolCall.Parse(tool_call_jo);
                    ToolCallsMadeByModel.Add(tc);
                }
                ToReturn.ToolCalls = ToolCallsMadeByModel.ToArray();
            }

            return ToReturn;
        }
    }
}