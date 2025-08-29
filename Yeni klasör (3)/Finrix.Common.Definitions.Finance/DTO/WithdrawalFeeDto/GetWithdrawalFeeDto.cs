using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.WithdrawalFeeDto
{
    public class GetWithdrawalFeeDto : IDto
    {
        public long Id { get; set; }
        public decimal Fee { get; set; }
        public virtual GetAssetDto Asset { get; set; }
        public virtual GetExchangeDto Exchange { get; set; }
    }
}
