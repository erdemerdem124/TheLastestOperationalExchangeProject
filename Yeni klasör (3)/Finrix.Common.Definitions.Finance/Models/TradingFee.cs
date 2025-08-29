using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(TradingFee.ExchangeId), IsUnique = true)]
    public class TradingFee : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public decimal PrimaryMakerFeeRate { get; set; }
        public decimal PrimaryTakerFeeRate { get; set; }
        public decimal SecondaryMakerFeeRate { get; set; }
        public decimal SecondaryTakerFeeRate { get; set; }
        public decimal TertiaryMakerFeeRate { get; set; }
        public decimal TertiaryTakerFeeRate { get; set; }
        
        public virtual Exchange Exchange { get; set; }
        public long ExchangeId { get; set; }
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
