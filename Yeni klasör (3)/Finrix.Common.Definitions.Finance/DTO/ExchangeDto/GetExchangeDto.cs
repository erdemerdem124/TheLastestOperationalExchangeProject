using Finrix.Common.Definitions.Finance.DTO.ExchangeConfigurationDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.ExchangeDto
{
    public class GetExchangeDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsCurrencyConvertor { get; set; }

        public GetExchangeConfigurationDto Config { get; set; }
        public TradeContext Context { get; set; } // TradeContext

    }
}
