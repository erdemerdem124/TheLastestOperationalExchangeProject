using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.TradingPathDto
{
    public class TradingPathUpdateDto: IDto
    {
        public long Id { get; set; }
        public DateTime DateAdded { get; set; }
        public string FriendlyName { get; set; }
        public long TradingPathGroupId { get; set; }
        public int StepCount { get; set; }
        public bool IsVisible { get; set; }
        public decimal? minimumOrderInUsd { get; set; }
        public bool IsPossible { get; set; }
        public string InvalidationReason { get; set; } 
        public bool IsActive { get; set; } = false;
        public decimal TargetReturn { get; set; } 
        public decimal ExecutionLimit { get; set; } 
        public decimal MaximumTradeVolumeAmount { get; set; } 
        public int OrderDelayMs { get; set; } 
        public decimal SlippageProtection { get; set; } 
        public long? VolumeAssetId { get; set; }
        public bool IsLocked { get; set; }

    }
}
