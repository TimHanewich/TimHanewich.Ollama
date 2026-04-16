using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TimHanewich.Ollama
{
    public class ChatResponse
    {
        public string Model {get; set;}
        public DateTimeOffset CreatedAt {get; set;}
        public Message Message {get; set;}
        public int InputTokens {get; set;}
        public int OutputTokens {get; set;}

        public ChatResponse()
        {
            Model = string.Empty;
            Message = new Message();
        }

        public static ChatResponse Parse(JObject root)
        {
            //To return
            ChatResponse ToReturn = new ChatResponse();

            //created_at
            JProperty? prop_created_at = root.Property("created_at");
            if (prop_created_at != null)
            {
                ToReturn.CreatedAt = DateTime.Parse(prop_created_at.Value.ToString());
            }

            //model
            JProperty? prop_model = root.Property("model");
            if (prop_model != null)
            {
                ToReturn.Model = prop_model.Value.ToString();
            }

            //Get prompt tokens
            JToken? prompt_tokens = root.SelectToken("prompt_eval_count");
            if (prompt_tokens != null)
            {
                ToReturn.InputTokens = Convert.ToInt32(prompt_tokens.ToString());
            }

            //Get completion tokens
            JToken? completion_tokens = root.SelectToken("eval_count");
            if (completion_tokens != null)
            {
                ToReturn.OutputTokens = Convert.ToInt32(completion_tokens.ToString());
            }
            
            //Strip out message portion
            JToken? message = root.SelectToken("message");
            if (message == null)
            {
                throw new Exception("Property 'message' not in model's response. Full content of response: " + root.ToString());
            }
            JObject ResponseMessage = (JObject)message;
            ToReturn.Message = Message.Parse(ResponseMessage);

            return ToReturn;
        }
    }
}