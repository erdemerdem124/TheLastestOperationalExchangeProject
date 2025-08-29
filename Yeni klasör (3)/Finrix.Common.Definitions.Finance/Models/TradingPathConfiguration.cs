using Finrix.Common.Definitions.Finance.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finrix.Common.Definitions.Finance
{
    public class TradingPathConfiguration : IEntity
    {
        public long Id { get; set; }
        public bool IsPossible { get; set; } = false;
        public string InvalidationReason { get; set; } = PathInvalidationReason.InitiallyDisabled;
        public bool IsActive { get; set; } = false;
        public decimal TargetReturn { get; set; } = 0.01m;
        public decimal ExecutionLimit { get; set; } = 100000;
        public decimal MaximumTradeVolumeAmount { get; set; } = 0;
        public Asset? VolumeAsset { get; set; }
        public int OrderDelayMs { get; set; } = 0;
        public decimal SlippageProtection { get; set; } = 0.5m;
        public long TradingPathId { get; set; }
        //public virtual TradingPath TradingPath { get; set;}
        public bool IsLocked { get; set; } = false;

        public int? GetHash()
        {
            return (int?)Id;
        }
    }


}
