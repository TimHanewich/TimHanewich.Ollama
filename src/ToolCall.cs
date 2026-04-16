using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TimHanewich.Ollama
{
    public class ToolCall
    {
        public string ID {get; set;}
        public string ToolName {get; set;}
        public JObject Arguments {get; set;}
        
        public ToolCall()
        {
            ToolName = "";
            Arguments = new JObject();
            ID = "";
        }

        public static ToolCall Parse(JObject tool_call)
        {
            ToolCall ToReturn = new ToolCall();

            //get tool call ID
            JProperty? id = tool_call.Property("id");
            if (id != null)
            {
                ToReturn.ID = id.Value.ToString();
            }

            //Get tool name
            JToken? name = tool_call.SelectToken("function.name");
            if (name != null)
            {
                ToReturn.ToolName = name.ToString();
            }

            //Get arguments
            JToken? arguments = tool_call.SelectToken("function.arguments");
            if (arguments != null)
            {
                string arguments_json = arguments.ToString();
                ToReturn.Arguments = JObject.Parse(arguments_json);
            }

            return ToReturn;
        }


    }
}