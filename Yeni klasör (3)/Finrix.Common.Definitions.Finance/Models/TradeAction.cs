using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class TradeAction : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public int TradingPathId { get; set; }
        public int PairId { get; set; }
        public virtual Pair Pair { get; set; }
        [Column(TypeName = "varchar(64)")]
        public Direction Direction { get; set; } 
        public int TradeOrder { get; set; }
        public bool IsStarter { get; set; }
        public DateTime DateAdded { get; set; }
        public override string ToString()
        {
            return (Direction == Direction.Buy ? "Buy" : "Sell") + " - " + Pair.ToString();
        }

        public int? GetHash()
        {
            return (int?)Id;
        }

        public Asset StartingAsset => this.Direction == Direction.Buy ? this.Pair.Asset2 : this.Pair.Asset1;
        public Asset FinishingAsset => this.Direction == Direction.Buy ? this.Pair.Asset1 : this.Pair.Asset2;

        public Exchange StartingExchange => this.Pair.Exchange;
        public Exchange FinishingExchange => this.Pair.Exchange;

    }




}