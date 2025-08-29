using Finrix.Common.Definitions.Finance.DTO.CapitalDto;
using Finrix.Common.Definitions.Finance.DTO.TradingPathDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.ArbitrageDto
{
    public class GetArbitrageDto: IDto
    {
        public long Id { get; set; }
        public string? Description { get; set; }
        public virtual GetCapitalDto Capital { get; set; }
        public virtual GetTradingPathDto TradingPath { get; set; }
        public decimal ExpectedReturnRatio { get; set; }
        public decimal RealizedReturn { get; set; }
        public decimal RealizedReturnRatio { get; set; }
        public bool IsFinalized { get; set; }

    }
}
