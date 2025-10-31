using Newtonsoft.Json;

namespace Invoice.Models
{
    public class TransactionItemModel
    {
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("transactionAmount")]
        public string TransactionAmount { get; set; }
        [JsonProperty("transactionStatus")]
        public string TransactionStatus { get; set; }
    }
}
