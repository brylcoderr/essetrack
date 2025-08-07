using Newtonsoft.Json;

namespace Front_essetrack.payload.api
{
    public class GetSignatureResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public SignatureData Data { get; set; }
    }

    public class SignatureData
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("signature")]
        public string Signature { get; set; }

        [JsonProperty("signature_image")]
        public string SignatureImage { get; set; }

        [JsonProperty("signature_code")]
        public string SignatureCode { get; set; }
    }
} 