using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.DTO.BalanceSnapshotDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.CapitalDto
{
    public class GetCapitalDto : IDto
    {
        public int Id { get; set; }
        public virtual GetAssetDto Currency { get; set; }
        public decimal Amount { get; set; }
        public GetBalanceSnapshotDto BalanceSnapshot { get; set; }
    }
}
