using Newtonsoft.Json;

namespace Invoice.Models
{
    public class ConfigModel
    {
        [JsonProperty("currencyCodeList")]
        public List<string> CurrencyCodeList { get; set; }
        [JsonProperty("statusCodeList")]
        public List<string> StatusCodeList { get; set; }
    }
}
