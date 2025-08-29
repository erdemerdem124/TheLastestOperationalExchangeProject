using System.ComponentModel.DataAnnotations.Schema;
using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class TradingPath : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public DateTime DateAdded { get; set; }
        public virtual List<TradeAction> Steps { get; set; } = new List<TradeAction>(); 

        //public long? tradingPathConfigurationId { get; set; } //{ get { return this.TradingPathConfiguration.Id; } }
        //public virtual TradingPathConfiguration TradingPathConfiguration { get; set; }
        public string FriendlyName { get; set; }
        public int TradingPathGroupId { get; set; }
        public TradingPathGroup TradingPathGroup { get; set; }
        public int StepCount { get; set; }
        public bool IsVisible { get; set; } = true;
        public TradingPath()
        {
            DateAdded = DateTime.UtcNow.AddHours(3);  //Parsing.DbSafeUtcDateTimeNow.AddHours(3);
        }


        [NotMapped]
        public ValueTransitionPattern TransitionPattern { get; set; }


        public decimal? minimumOrderInUsd { get; set; } //TODO fix this - take the function to assistant and initialize 
        
        public bool IsPossible { get; set; } = false;
        public string InvalidationReason { get; set; } = PathInvalidationReason.InitiallyDisabled;
        public bool IsActive { get; set; } = false;
        public decimal TargetReturn { get; set; } = 0.01m;
        public decimal ExecutionLimit { get; set; } = 100000;
        public decimal MaximumTradeVolumeAmount { get; set; } = 0;
        public Asset? VolumeAsset { get; set; }
        public int OrderDelayMs { get; set; } = 0;
        public decimal SlippageProtection { get; set; } = 0.5m;
        public long? VolumeAssetId { get; set; }
        //public virtual TradingPath TradingPath { get; set;}
        public bool IsLocked { get; set; } = false;


        public override string ToString()
        {
            return string.Join
                ("|", Steps.OrderBy(s => s.Id)
                .Select(st => (st.Direction == Direction.Buy ? "Buy" : "Sell") 
                              + "-" + st.Pair?.RawName + "-" + st.Pair?.Exchange?.Name + "-" + st.IsStarter));
        }

        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }
        public int? GetHash()
        {
            if(_hash == null)
            {
                _hash = FriendlyName != null ? FriendlyName.GetHashCode() : null;
            }
            return _hash;
        }
    }

    public static class PathInvalidationReason
    {
        public static string InsufficientFunds { get { return "Borsada yeterli coin yok"; } }
        public static string DisabledByUser { get { return "Kullanıcı tarafından deaktive edildi"; } }
        public static string DisabledBySystem { get { return "Admin tarafından deaktive edildi"; } }
        public static string InitiallyDisabled { get { return "Default deaktif olarak başlatılmıştır."; } }
        public static string NonWithdrawableExchange { get { return "Borsadan para çekimi yapılamaz"; } }
        public static string None { get { return ""; } }
    }

}
