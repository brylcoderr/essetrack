using Front_essetrack.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Front_essetrack.payload.api
{
    public class NcrApiResponse
    {
        //[JsonProperty("data")]
        //public NcrPaginationData Data { get; set; }
        public int status { get; set; }
        public string message { get; set; }
        public List<NcrApiData> data { get; set; }
    }

    public class NcrPaginationData
    {
        [JsonProperty("current_page")]
        public int CurrentPage { get; set; }

        [JsonProperty("data")]
        public List<Ncr> Data { get; set; }

        [JsonProperty("from")]
        public int From { get; set; }

        [JsonProperty("last_page")]
        public int LastPage { get; set; }

        [JsonProperty("to")]
        public int To { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }
    }
} 