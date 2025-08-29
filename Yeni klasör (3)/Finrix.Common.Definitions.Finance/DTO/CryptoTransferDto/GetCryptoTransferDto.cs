using Finrix.Common.Definitions.Finance.DTO.CapitalDto;
using Finrix.Common.Definitions.Finance.DTO.ExchangeDto;
using Finrix.Common.Definitions.Finance.Enums;
using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.CryptoTransferDto
{
    public class GetCryptoTransferDto : IDto
    {
        public int Id { get; set; }
        public string OperationalId { get; set; }
        public virtual GetExchangeDto From { get; set; }
        public virtual GetExchangeDto To { get; set; }
        public DateTime Date { get; set; }
        public DateTime DateUpdated { get; set; }
        public string FriendlyId { get; set; }
        public CryptoTransferState Status { get; set; } // CryptoTransferState
        public virtual GetCapitalDto Capital { get; set; }
        public bool IsDemo { get; set; }
        public CryptoTransferType Type { get; set; } // CryptoTransferType
        public decimal Fee { get; set; }
        public string Message { get; set; }
    }
}
