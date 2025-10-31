using Newtonsoft.Json;

namespace Invoice.Models
{
    public class TransactionQueryRequestModel
    {
        [JsonProperty("toDate")]
        public DateTime? ToDate { get; set; }
        [JsonProperty("fromDate")]
        public DateTime? FromDate { get; set; }
        [JsonProperty("currency")]
        public string? Currency {  get; set; }
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
