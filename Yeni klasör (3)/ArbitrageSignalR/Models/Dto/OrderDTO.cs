using Newtonsoft.Json;

namespace ArbitrageSignalR.Models
{
    public class OrderDTO
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("lot")]
        public double Lot { get; set; }
        [JsonProperty("price")]
        public double Price { get; set; }
    }
}
