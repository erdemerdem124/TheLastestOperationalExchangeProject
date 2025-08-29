using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.DTO.TradingPathDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.TradingPathConfigurationDto
{
    public class GetTradingPathConfigurationDto : IDto
    {
        public long Id { get; set; }
        public bool IsPossible { get; set; } = false;
        public string InvalidationReason { get; set; }
        public bool IsActive { get; set; }
        public decimal TargetReturn { get; set; }
        public decimal ExecutionLimit { get; set; }
        public decimal MaximumTradeVolumeAmount { get; set; }
        public virtual GetAssetDto VolumeAsset { get; set; }
        public int OrderDelay { get; set; }
        public decimal SlippageProtection { get; set; }
        public virtual GetTradingPathDto TradingPath { get; set; }
        public bool IsLocked { get; set; }
    }
}
