using Finrix.Common.Definitions.Finance.DTO.CapitalDto;
using Finrix.Common.Definitions.Finance.DTO.TradeActionDto;
using Finrix.Common.Definitions.Finance.DTO.TradingPathDto;
using Finrix.Common.Definitions.Finance.Enums;
using System.Collections.Generic;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.ArbitrageOpportunityDto
{
    public class GetArbitrageOpportunityDto : IDto
    {
        public int Id { get; set; }
        public GetCapitalDto UsdVolume { get; set; }
        public GetCapitalDto CoinVolume { get; set; }
        public decimal EstimatedMarketDirection { get; set; }
        public GetTradeActionDto LaggingStep { get; set; }
        public ArbitrageReturnCalculation ArbitrageCalculation { get; set; } // ArbitrageReturnCalculation
        public ReturnCalculationMethod ReturnCalculation { get; set; } // ReturnCalculationMethod

        public GetTradingPathDto Path { get; set; }
        public GetCapitalDto StartingVolume { get; set; }
        public List<decimal> Prices { get; set; }
        public List<decimal> LimitProfitablePrices { get; set; }
        public decimal ExpectedReturnRatio { get; set; }
        public decimal RealisedReturn { get; set; }
        public long LifeSpan { get; set; }
    }
}
