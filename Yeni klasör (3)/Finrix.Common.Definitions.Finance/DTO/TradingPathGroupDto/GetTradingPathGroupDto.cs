using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.TradingPathGroupDto
{
    public class GetTradingPathGroupDto : IDto
    {
        public long Id { get; set; }
        public ArbitrageOperationType ArbitrageOperationType { get; set; } //ArbitrageOperationType
        public long OrderNumber { get; set; }
        public string? UserFriendlyString { get; set; }
        public virtual GetAssetDto ProfitCurrency { get; set; }
        public string? UniqueInputString { get; set; }
        public virtual GetAssetDto StartingAsset { get; set; }
        public virtual GetAssetDto FinishingAsset { get; set; }
    }
}
