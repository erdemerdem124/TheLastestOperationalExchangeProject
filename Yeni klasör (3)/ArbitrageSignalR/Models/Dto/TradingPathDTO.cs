using Newtonsoft.Json;

namespace ArbitrageSignalR.Models
{
    public class TradingPathDTO
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
