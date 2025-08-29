using Finrix.Common.Definitions.Finance.DTO.CapitalDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.BistSpotFuturesArbitrageOpportunityDto
{
    public class GetBistSpotFuturesArbitrageOpportunityDto: IDto
    {
        public GetCapitalDto TryVolume { get; set; }
        public int CloseMaturityInDays { get; set; }
        public int FarMaturityInDays { get; set; }
        public int MaturityDifferenceInDays { get; set; }
        public int DaysUntilFirstMaturity { get; set; }
        public int Lot { get; set; }
        public decimal ExpectedBruttoProfit { get; set; }
        public decimal ExpectedNettoProfit { get; set; }
        //public decimal ExpectedReturnRatio { get; set; }
        public decimal ExpectedAnnualizedReturnRatioSimple { get; set; }
        public decimal ExpectedAnnualizedReturnRatioCompounded { get; set; }
        public decimal ExpectedAnnualizedPortfolioReturnRatioCompounded { get; set; }
        public virtual ArbitrageReturnCalculation Calculation { get; set; }
    }
}
