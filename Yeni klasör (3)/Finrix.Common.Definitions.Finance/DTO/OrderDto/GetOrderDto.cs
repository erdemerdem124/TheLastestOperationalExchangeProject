using Finrix.Common.Definitions.Finance.DTO.PairDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.OrderDto
{
    public class GetOrderDto : IDto
    {
        public int Id { get; set; }
        public string ExchangeOrderId { get; set; }
        public string ExchangeClientId { get; set; }
        public virtual GetPairDto Pair { get; set; }
        public OrderExecutionMethod ExecutionMethod { get; set; }
        public decimal AvgExecutedPrice { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public decimal ExecutedAmount { get; set; }
        public OrderType OrderType { get; set; }
        public Direction Direction { get; set; }
        public double Timestamp { get; set; }
        public OrderState State { get; set; }
        public decimal TradingFee { get; set; }


    }
}
