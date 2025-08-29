using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.TradingFeeDto
{
    public class GetTradingFeeDto : IDto
    {
        public long Id { get; set; }
        public decimal PrimaryMakerFeeRate { get; set; }
        public decimal PrimaryTakerFeeRate { get; set; }
        public decimal SecondaryMakerFeeRate { get; set; }
        public decimal SecondaryTakerFeeRate { get; set; }
        public decimal TertiaryMakerFeeRate { get; set; }
        public decimal TertiaryTakerFeeRate { get; set; }

        public virtual GetExchangeDto Exchange { get; set; }
    }
}
