using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Models
{
    //[Index(nameof(CryptoTransfer.FriendlyId), IsUnique = true)]
    public class CryptoTransfer : IEntity
    {
        private int? _hash = null;

        public int Id { get; set; }
        public string NotionPageId { get; set; }
        public string OperationalId { get; set; }
        public virtual Exchange From { get; set; }
        public virtual Exchange To { get; set; }
        public DateTime Date { get; set; }
        public DateTime DateUpdated { get; set; }
        public string FriendlyId { get; set; }
        [Column(TypeName = "varchar(64)")]
        public CryptoTransferState Status { get; set; }
        public virtual Capital Capital { get; set; }
        public bool IsDemo { get; set; }
        [Column(TypeName = "varchar(64)")]
        public CryptoTransferType Type { get; set; } = CryptoTransferType.Algorithmic;
        public decimal Fee { get; set; }
        public string Message { get; set; }
        public DateTime DateAdded { get; set; }

        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = OperationalId != null ? OperationalId.GetHashCode() : null;
            }

            return _hash;
        }
    }

}
