using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.BalanceSnapshotDto
{
    public class GetBalanceSnapshotDto : IDto
    {
        public int Id { get; set; }
        public GetExchangeDto OwnerExchange { get; set; }
        public DateTime DateFetched { get; set; }
    }
}
