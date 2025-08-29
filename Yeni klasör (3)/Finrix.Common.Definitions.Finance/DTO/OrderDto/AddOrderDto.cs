using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.OrderDto
{
    public class AddOrderDto : IDto
    {
        public string ExchangeOrderId { get; set; }
        public string ExchangeClientId { get; set; }
        public int PairId { get; set; }
        public OrderExecutionMethod ExecutionMethod { get; set; } = OrderExecutionMethod.GoodTillCancelled;
        public decimal AvgExecutedPrice { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public OrderType OrderType { get; set; } = OrderType.Limit;
        public Direction Direction { get; set; } = Direction.Buy;
        public double Timestamp { get; set; }
        public decimal ExecutedAmount { get; set; }
        public double? FinishedAt { get; set; }
        public OrderState State { get; set; } = OrderState.Submitted ;
        public bool IsDemo { get; set; }
        public bool IsManual { get; set; }
        public bool IsSent { get; set; } 
        public bool ManualOperationCompleted { get; set; } 
        public decimal TradingFee { get; set; }
        public int ReturnDropCount { get; set; } 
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
    }
}
