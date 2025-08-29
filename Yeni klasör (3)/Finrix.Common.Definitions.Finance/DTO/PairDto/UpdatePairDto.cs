using Finrix.Common.Definitions.Finance.Enums;
using System;

namespace Finrix.Common.Definitions.Finance.DTO.PairDto
{
    public class UpdatePairDto
    {
        public long Id { get; set; }
        public decimal? Collateral { get; set; }
        public long ExchangeId { get; set; }
        public long Asset1Id { get; set; }
        public long Asset2Id { get; set; }
        public bool isBrutTakas { get; set; }
        public bool TradingFeeTakenFromBoughtAmount { get; set; }
        public bool TradingFeeTakenFromSoldAmount { get; set; } 
        public bool isActive { get; set; } 
        public bool isExpired { get; set; }
        public bool isDeleted { get; set; }
        public TradeContext Context { get; set; }
        public string FriendlyName { get; set; }
        public string RawName { get; set; }
        public string ExchangeName { get; set; }
        public string SocketExchangeName { get; set; }
        public DateTime DateAdded { get; set; }
        public decimal MinimumOrderAmount { get; set; }
        public decimal MaximumOrderAmount { get; set; }
        public long? PairGroupId { get; set; }
        public TradingFeeLevel TradingFeeLevel { get; set; } 
        public int LotDigit { get; set; } 
        public decimal LotIncrement { get; set; } 
        public int PriceDigit { get; set; }
        public decimal PriceIncrement { get; set; }
        public decimal TakerFeeRate { get; set; }
        public decimal MakerFeeRate { get; set; }
        public string BlockchainAdress { get; set; }
        public string Blockchain { get; set; }
        public bool isDuzActive { get; set; }
        public bool isTersActive { get; set; }
        public string SmartContractAddress { get; set; }
        public PairType PairType { get; set; }
    }

}
