using Newtonsoft.Json;

namespace MIS_Core_API.Utilities
{
    public class ErrorResponse
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? ReferenceKey { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? Code { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? CodeInfo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IDictionary<string, string[]>? Errors { get; set; }

        public ErrorResponse()
        {

        }

        public ErrorResponse(string? message, string? referenceKey = null, int? code = null, string? codeInfo = null)
        {
            Message = message;
            ReferenceKey = referenceKey;
            Code = code;
            CodeInfo = codeInfo;
        }
    }
}