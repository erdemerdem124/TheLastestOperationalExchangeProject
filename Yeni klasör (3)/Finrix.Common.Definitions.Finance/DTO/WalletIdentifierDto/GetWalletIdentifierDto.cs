using Finrix.Common.Definitions.Finance.DTO.AssetDto;
using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.WalletIdentifierDto
{
    public class GetWalletIdentifierDto : IDto
    {
        public long Id { get; set; }
        public GetAssetDto Currency { get; set; }
        public GetExchangeDto Owner { get; set; }
        public string? WalletId { get; set; }
        public string? DestinationTag { get; set; }
        public bool IsNew { get; set; }
        public long ExpireTime { get; set; }
    }
}
