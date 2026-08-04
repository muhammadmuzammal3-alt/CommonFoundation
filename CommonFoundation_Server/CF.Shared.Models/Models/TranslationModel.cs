using CF.Shared.Models.Helpers;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CF.Shared.Models.Models
{
    public class TranslationModel
    {
        [JsonConverter(typeof(CustomDictionaryJsonConverter))]
        public Dictionary<string,string> Common { get; set; }
    }
}
