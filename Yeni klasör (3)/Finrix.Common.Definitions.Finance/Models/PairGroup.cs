using System;
using System.Collections.Generic;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Models
{
    public class PairGroup: IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public DateTime DateAdded { get; set; }
        public string FriendlyName { get; set; }
        public List<Pair> Pair { get; set; }
        public bool IsActive { get; set; } = false;

        // Entry Parameters
        public int PositionEntryAmountTRY { get; set; }
        public int PositionEntryThresholdAmountTRY { get; set; }
        public int RemainingLevelCount { get; set; }

        // Stop Loss Parameters
        public int PositionExitLot { get; set; }
        public int PositionExitThresholdAmountTRY { get; set; }
        public bool PositionExitMarketOrder { get; set; }
        public double PositionExitPercentage { get; set; }
        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = FriendlyName != null ? FriendlyName.GetHashCode() : null;
            }
            return _hash;
        }
    }
}
