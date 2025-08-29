using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.PairDto
{
    public class GetPairWithoutDisplayInfoDto : IDto
    {
        public int Id { get; set; }
        public virtual GetExchangeDto Exchange { get; set; }
        public TradeContext Context { get; set; } //TradeContext
        public string? FriendlyName { get; set; }
        public virtual GetAssetWithoutDisplayInfoDto Asset1 { get; set; }
        public virtual GetAssetWithoutDisplayInfoDto Asset2 { get; set; }
        public TradingFeeLevel TradingFeeLevel { get; set; } // TradingFeeLevel
        public string BlockchainAdress { get; set; }
        public string Blockchain { get; set; }
    }
}
