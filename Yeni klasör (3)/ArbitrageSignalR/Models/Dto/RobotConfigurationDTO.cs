using System;
using System.Text.Json.Serialization;

namespace ArbitrageSignalR.Models
{
    public class RobotConfigurationDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        // Functional type: "Order", "Arbitrage", "Risk", "Performance", "System"
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("userFriendlyName")]
        public string UserFriendlyName { get; set; }

        [JsonPropertyName("cssClass")]
        public string CssClass { get; set; }

        [JsonPropertyName("customerFriendlyName")]
        public string CustomerFriendlyName { get; set; }

        // Editor: "Textbox", "Checkbox", "Dropdown", "Slider", etc.
        [JsonPropertyName("editorType")]
        public string EditorType { get; set; }

        [JsonPropertyName("unit")]
        public string Unit { get; set; }

        // Display / formatting
        [JsonPropertyName("displayDecimals")]
        public int DisplayDecimals { get; set; }

        [JsonPropertyName("editorChangeStep")]
        public double EditorChangeStep { get; set; }

        // Value fields (nullable)
        [JsonPropertyName("booleanValue")]
        public bool? BooleanValue { get; set; }

        [JsonPropertyName("integerValue")]
        public int? IntegerValue { get; set; }

        [JsonPropertyName("decimalValue")]
        public decimal? DecimalValue { get; set; }

        // Bazı mock veriler decimal yerine doubleValue kullanıyor
        [JsonPropertyName("doubleValue")]
        public double? DoubleValue { get; set; }

        [JsonPropertyName("stringValue")]
        public string StringValue { get; set; }

        [JsonPropertyName("dateTimeValue")]
        public DateTime? DateTimeValue { get; set; }

        // Optional percentage representation (if needed by clients)
        [JsonPropertyName("percentageValue")]
        public double? PercentageValue { get; set; }

        [JsonPropertyName("orderNumber")]
        public double OrderNumber { get; set; }

        [JsonPropertyName("isVisible")]
        public bool IsVisible { get; set; }

        [JsonPropertyName("dateAdded")]
        public DateTime? DateAdded { get; set; }
    }
}


