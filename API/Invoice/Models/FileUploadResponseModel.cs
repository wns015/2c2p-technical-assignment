using Newtonsoft.Json;

namespace Invoice.Models
{
    public class FileUploadResponseModel
    {
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
