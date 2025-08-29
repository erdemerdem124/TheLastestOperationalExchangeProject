using System;
using System.Collections.Generic;

namespace ArbitrageSignalR.Models
{
    public class ArbitrageOpportunityDTO
    {
        public int Id { get; set; }
        public string Exchange { get; set; }
        public string Direction { get; set; }
        public string Type { get; set; }
        public double Lot1 { get; set; }
        public double Price1 { get; set; }
        public double Lot2 { get; set; }
        public double Price2 { get; set; }
        public double Lot3 { get; set; }
        public double Price3 { get; set; }
        public double GrossProfitMargin { get; set; }
        public double NetProfitMargin { get; set; }
        public string TradingPath { get; set; }
        public long TimestampUs { get; set; }
        public double Latency { get; set; }
        public double MarketDirection { get; set; }
        public string LaggingStep { get; set; }
        public double UsdVolume { get; set; }
        public double ExpectedReturnRatio { get; set; }
        public DateTime DateAdded { get; set; }
        public long LifeSpan { get; set; }
        public double StartingVolume { get; set; }
        public double CoinVolume { get; set; }
        public string ReturnCalculation { get; set; }
        public string ArbitrageCalculation { get; set; }
        public List<double> PriceLevels { get; set; }
        public List<double> LimitProfitablePrices { get; set; }
        public int Hash { get; set; }
    }
}