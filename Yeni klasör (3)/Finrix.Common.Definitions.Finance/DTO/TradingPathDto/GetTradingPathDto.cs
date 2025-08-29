using Finrix.Common.Definitions.Finance.DTO.TradingPathConfigurationDto;
using Finrix.Common.Definitions.Finance.DTO.TradingPathGroupDto;
using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.TradingPathDto
{
    public class GetTradingPathDto : IDto
    {
        public long Id { get; set; }
        public DateTime DateAdded { get; set; }
        public virtual GetTradingPathConfigurationDto TradingPathConfiguration { get; set; }
        public string FriendlyName { get; set; }
        public GetTradingPathGroupDto TradingPathGroup { get; set; }
        public int StepCount { get; set; }
        public bool IsVisible { get; set; }

    }
}
