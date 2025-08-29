namespace ArbitrageSignalR.Models
{
    public class ArbitrageSummaryDTO
    {
        public int Id { get; set; }
        public string FriendlyId { get; set; }
        public DateTime DateAdded { get; set; }
        public string Status { get; set; }
        public decimal InitialCapital { get; set; }
        public decimal RealizedReturn { get; set; }
        public decimal RealizedReturnRatio { get; set; }
        public long TotalDurationUs { get; set; }
        public long MarketRiskDurationUs { get; set; }
        public bool IsDemo { get; set; }
        public bool IsFinalized { get; set; }
        public bool IsSuccessful { get; set; }
        public TradingPathDTO TradingPath { get; set; }
        public List<OrderDTO> Orders { get; set; }
    }
}
