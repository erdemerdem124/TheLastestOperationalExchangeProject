using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using Finrix.Common.Definitions.Finance.DTO.PairDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.TradeActionDto
{
    public class GetTradeActionDto : IDto
    {
        public long Id { get; set; }
        public virtual GetPairDto Pair { get; set; }
        public Direction Direction { get; set; } // Direction
        public int TradeOrder { get; set; }
        public bool IsStarter { get; set; }

        public GetAssetDto StartingAsset { get; set; }
        public GetAssetDto FinishingAsset { get; set; }

        public GetExchangeDto StartingExchange { get; set; }
        public GetExchangeDto FinishingExchange { get; set; }
    }
}
