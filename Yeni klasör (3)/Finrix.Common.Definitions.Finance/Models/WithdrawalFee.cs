using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Models
{
    public class WithdrawalFee : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string NotionPageId { get; set; }
        public decimal Fee { get; set; }
        public int AssetId { get; set; }
        public virtual Asset Asset { get; set; }
        public int ExchangeId { get; set; }
        public virtual Exchange Exchange { get; set; }
        public DateTime DateAdded { get; set; }
        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = Exchange != null ? Exchange.GetHash().Value : null;
            }
            return _hash;
        }
    }
}
