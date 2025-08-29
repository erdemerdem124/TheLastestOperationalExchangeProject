using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ArbitrageSignalR.Models
{
    public class ArbitrageDTO
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("friendlyId")]
        public string FriendlyId { get; set; }
        [JsonProperty("dateAdded")]
        public string DateAdded { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("initialCapital")]
        public double InitialCapital { get; set; }
        [JsonProperty("realizedReturn")]
        public double RealizedReturn { get; set; }
        [JsonProperty("realizedReturnRatio")]
        public double RealizedReturnRatio { get; set; }
        [JsonProperty("totalDurationUs")]
        public long TotalDurationUs { get; set; }
        [JsonProperty("marketRiskDurationUs")]
        public long MarketRiskDurationUs { get; set; }
        [JsonProperty("isDemo")]
        public bool IsDemo { get; set; }
        [JsonProperty("isFinalized")]
        public bool IsFinalized { get; set; }
        [JsonProperty("isSuccessful")]
        public bool IsSuccessful { get; set; }
        [JsonProperty("tradingPath")]
        public TradingPathDTO TradingPath { get; set; }
        [JsonProperty("orders")]
        public List<OrderDTO> Orders { get; set; }
    }
}