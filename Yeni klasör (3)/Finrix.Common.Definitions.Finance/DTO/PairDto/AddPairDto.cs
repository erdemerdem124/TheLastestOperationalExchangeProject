using Finrix.Common.Definitions.Finance.Enums;
using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.PairDto
{
    public class AddPairDto : IDto
    {
        public int Id { get; set; } 
        public DateTime DateAdded { get; set; } = DateTime.UtcNow.AddHours(3);
        public long ExchangeId { get; set; }
        public TradeContext Context { get; set; } = TradeContext.Spot;
        public string? FriendlyName { get; set; }
        public string? RawName { get; set; }
        public string? ExchangeName { get; set; }
        public string? SocketExchangeName { get; set; }
        public long Asset1Id { get; set; }
        public long Asset2Id { get; set; }
        public TradingFeeLevel TradingFeeLevel { get; set; } = TradingFeeLevel.Primary;
        /// <summary>
        /// Required 
        /// </summary>
        public int LotDigit { get; set; } = 8;
        /// <summary>
        /// Required 
        /// </summary>
        public decimal LotIncrement { get; set; } = (decimal)Math.Pow(10, -8);
        /// <summary>
        /// Required 
        /// </summary>
        public int PriceDigit { get; set; } = 8;
        /// <summary>
        /// Required 
        /// </summary>
        public decimal PriceIncrement { get; set; } = (decimal)Math.Pow(10, -8);

        /// <summary>
        /// Required 
        /// </summary>
        public decimal MinimumOrderAmount { get; set; }
        public decimal MaximumOrderAmount { get; set; }
        public decimal TakerFeeRate { get; set; } = 999;
        public decimal MakerFeeRate { get; set; } = 999;

        public string BlockchainAdress { get; set; }
        public string Blockchain { get; set; }
        public bool TradingFeeTakenFromBoughtAmount { get; set; } = false;
        public bool TradingFeeTakenFromSoldAmount { get; set; } = true;

        //public AddPairDto()
        //{
        //    DateAdded = DateTime.UtcNow.AddHours(3);
        //    Context = "Spot";
        //    TradingFeeLevel = "Primary";
        //    LotIncrement = (decimal)Math.Pow(10, -8);
        //    PriceIncrement = (decimal)Math.Pow(10, -8);

        //}

    }
}
