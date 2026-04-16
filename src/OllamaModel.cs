using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Encodings;
using System.Text;
using System.Net.Http;
using System.Net;

namespace TimHanewich.AgentFramework
{
    public class OllamaModel : IModelConnection
    {
        public string ModelIdentifier {get; set;} //i.e. "llama3.2:3b"

        public OllamaModel()
        {
            ModelIdentifier = "";
        }

        public OllamaModel(string model_identifier)
        {
            ModelIdentifier = model_identifier;
        }

        
    }
}