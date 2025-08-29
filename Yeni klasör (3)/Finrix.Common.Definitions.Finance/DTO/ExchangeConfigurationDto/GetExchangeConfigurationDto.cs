using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.ExchangeConfigurationDto
{
    public class GetExchangeConfigurationDto : IDto
    {
        public int Id { get; set; }
        public long ExchangeId { get; set; }
        public bool IsActive { get; set; }
        public virtual GetAssetDto AccumulateProfitIn { get; set; }

    }
}
