using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Encodings;
using System.Text;
using System.Net;
using System.Net.Http;

namespace TimHanewich.Ollama
{
    public class OllamaClient
    {
        public async Task<ChatResponse> ChatAsync(ChatRequest request)
        {
            HttpRequestMessage req = new HttpRequestMessage();
            req.Method = HttpMethod.Post;
            req.RequestUri = new Uri("http://localhost:11434/api/chat"); //standard endpoint (assuming Ollama is running)
            req.Content = new StringContent(request.ToJSON().ToString(), Encoding.UTF8, "application/json"); //add body to request body
            
            //Make API call
            HttpClient hc = new HttpClient();
            hc.Timeout = new TimeSpan(24, 0, 0);
            HttpResponseMessage resp = await hc.SendAsync(req);
            string content = await resp.Content.ReadAsStringAsync();
            if (resp.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception("Call to model failed with code '" + resp.StatusCode.ToString() + "'. Msg: " + content);
            }
            JObject contentjo = JObject.Parse(content);

            //Parse
            Console.WriteLine(contentjo.ToString(Formatting.Indented));
            Console.ReadLine();
            ChatResponse ToReturn = ChatResponse.Parse(contentjo);

            return ToReturn;
        }
    }
}