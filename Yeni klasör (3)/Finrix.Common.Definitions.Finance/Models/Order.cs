using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(Order.exchangeName),nameof(Order.ExchangeClientId), IsUnique = true)]
    //[Index(nameof(Order.exchangeName), nameof(Order.ExchangeOrderId), IsUnique = true)]
    public class Order : IEntity
    {
        public int Id { get; set; }
        /// <summary>
        /// required
        /// </summary>

        public string? NotionPageId { get; set; }
        public string ExchangeOrderId { get; set; } = "0";
        public string ExchangeClientId { get; set; }
        /// <summary>
        /// required
        /// </summary>
        public long pairId { get; set; }
        public virtual Pair? Pair { get; set; }
        /// <summary>
        /// required
        /// </summary>
        /// 
        public virtual string exchangeName { get; set; }

        public long? BistSpotFuturesArbitrageId { get; set; }
        public long? ArbitrageId { get; set; }

        [Column(TypeName = "varchar(64)")]
        public OrderExecutionMethod ExecutionMethod { get; set; } = OrderExecutionMethod.GoodTillCancelled;
        public decimal AvgExecutedPrice { get; set; }
        /// <summary>
        /// required
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// required
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// required
        /// </summary>
        [Column(TypeName = "varchar(64)")]
        public OrderType OrderType { get; set; }
        /// <summary>
        /// required
        /// </summary>
        [Column(TypeName = "varchar(64)")]
        public Direction Direction { get; set; }
        /// <summary>
        /// required
        /// </summary>
        public double Timestamp { get; set; }
        /// <summary>
        /// required
        /// </summary>
        public decimal ExecutedAmount { get; set; }
        public double? FinishedAt { get; set; }
        public double? DurationUs { get; set; }

        /// <summary>
        /// required
        /// </summary>
        [Column(TypeName = "varchar(64)")]
        public OrderState State { get; set; }
        //public virtual TradeAction TradingStep { get; set; }
        public bool IsDemo { get; set; } = false;
        public bool IsManual { get; set; }
        public bool IsSent { get; set; } = true;
        public bool ManualOperationCompleted { get; set; } = false;
        public decimal TradingFee { get; set; }

        /// <summary>
        /// required
        /// </summary>
        public DateTime DateUpdated { get; set; }  //= Parsing.DbSafeUtcDateTimeNow;
        public DateTime DateAdded { get; set; }

        public string TransactionAddress { get; set; }

        //public int ExecutedOrderNumber { get; set; }
        //public int StepOrderNumber { get; set; }

        public int ReturnDropCount { get; set; } = 0;

        public decimal StartingBalanceAsset1Amount { get; set; }
        public decimal StartingBalanceAsset2Amount { get; set; }
        public decimal FinishingBalanceAsset1Amount { get; set; }
        public decimal FinishingBalanceAsset2Amount { get; set; }
        public decimal GivenAmount { get; set; }
        public string? GivenCurrency { get; set; }
        public string? TakenCurrency { get; set; }
        public decimal TakenAmount { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Description { get; set; }
        public string? Placeholder1 { get; set; }
        public string? Placeholder2 { get; set; }
        public string? Placeholder3 { get; set; }

        [NotMapped]
        public HashSet<Order> ExecutedTrades = new HashSet<Order>();


        [NotMapped]
        public bool IsActive 
        { 
            get 
            {
                return
                    !((this.State == OrderState.Cancelled) ||
                    (this.State == OrderState.Filled) ||
                    (this.State == OrderState.PartiallyFilledCancelled) ||
                    (this.State == OrderState.Rejected));
            } 
        }

        public int? GetHash()
        {
            return (int?)Id;
        }


        //public ExecutedOrder Clone()
        //{
        //    var tmp =  new ExecutedOrder
        //    {
        //        Amount = this.Amount,
        //        AvgExecutedPrice = this.AvgExecutedPrice,
        //        ExecutedAmount = this.ExecutedAmount,
        //        FinishedAt = this.FinishedAt,
        //        FinishingBalanceAsset1Amount = this.FinishingBalanceAsset1Amount,
        //        FinishingBalanceAsset2Amount = this.FinishingBalanceAsset2Amount,
        //        GivenAmount = this.GivenAmount,
        //        StartingBalanceAsset1Amount = this.StartingBalanceAsset1Amount,
        //        StartingBalanceAsset2Amount = this.StartingBalanceAsset2Amount,
        //        TakenAmount = this.TakenAmount,
        //        State = this.State,
        //        Direction = this.Direction,
        //        ExchangeOrderId = this.ExchangeOrderId,
        //        GivenCurrency = this.GivenCurrency,
        //        IsDemo = this.IsDemo,
        //        IsManual = this.IsManual,
        //        ManualOperationCompleted = this.ManualOperationCompleted,
        //        OrderType = this.OrderType,
        //        Pair = this.Pair,
        //        Price = this.Price,
        //        TakenCurrency = this.TakenCurrency,
        //        Timestamp = this.Timestamp,
        //        DateUpdated = this.DateUpdated,
        //        TradingFee = this.TradingFee,
        //        Id = this.Id,
        //        TradingStep = this.TradingStep,
        //    };
        //    tmp.Pair.Asset1 = this.Pair.GetAsset1();
        //    tmp.Pair.Asset2 = this.Pair.GetAsset2();
        //    tmp.Pair.Exchange = Exchanges.GetExchange(tmp.Pair.Exchange.Name);

        //    return tmp;
        //}

    }


    
}
