using Finrix.Common.Definitions.Finance.DTO.CapitalDto;
using Finrix.Common.Definitions.Finance.DTO.OrderDto;
using Finrix.Common.Definitions.Finance.DTO.TradingPathDto;
using System;
using System.Collections.Generic;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.BistSpotFuturesArbitrageDto
{
    public class GetBistSpotFuturesArbitrageDto: IDto
    {
        public int Id { get; set; }
        public string FriendlyId { get; set; }
        public string Description { get; set; }

        public string ProfitCurrency { get; set; }
        public DateTime DateExecuted { get; set; }
        public virtual ICollection<GetOrderDto> Orders { get; set; } = new List<GetOrderDto>();
        public virtual GetCapitalDto Capital { get; set; }
        public virtual GetTradingPathDto TradingPath { get; set; }
        public decimal ExpectedReturn { get; set; }
        public decimal ExpectedReturnRatio { get; set; }
        public decimal RealizedReturn { get; set; }
        public decimal RealizedReturnRatio { get; set; }
        public bool IsDemo { get; set; }
        public bool ManuallyHandled { get; set; }
        public bool IsFinalized { get; set; }


        public decimal? TargetPrice1 { get; set; }
        public decimal? TargetPrice2 { get; set; }
        public decimal? TargetPrice3 { get; set; }
        public decimal? TargetPrice4 { get; set; }
        public decimal? TargetPrice5 { get; set; }
        public decimal? TargetPrice6 { get; set; }
    }
}
