namespace ArbitrageSignalR.Models
{
    public class AssetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Blockchain { get; set; }
        public string BlockchainAddress { get; set; }
        public string AssetType { get; set; }
        public int? Leverage { get; set; }
        public int DisplayDecimals { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime? Expiration { get; set; }
        public string Hash { get; set; }

        public decimal BtcTurkPrice { get; set; }
        public decimal ParibuPrice { get; set; }
        public decimal IcrypexPrice { get; set; }
        public decimal BitciPrice { get; set; }
        public decimal BitexenPrice { get; set; }
    }
}