using System.Collections.Generic;
using System.Text.Json.Serialization;
using System;

namespace ArbitrageSignalR.Models
{
    public class BalanceEntryDTO
    {
        [JsonPropertyName("currency")]
        public AssetDTO Currency { get; set; }

        [JsonPropertyName("available")]
        public double Available { get; set; }

        [JsonPropertyName("total")]
        public double Total { get; set; }
    }

    public class BalanceDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("dateAdded")]
        public DateTime DateAdded { get; set; }

        [JsonPropertyName("exchange")]
        public string Exchange { get; set; }

        [JsonPropertyName("blockchain")]
        public string Blockchain { get; set; }

        [JsonPropertyName("entries")]
        public List<BalanceEntryDTO> Entries { get; set; }
    }
}