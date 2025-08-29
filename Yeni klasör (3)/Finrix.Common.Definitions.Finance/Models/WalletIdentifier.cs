using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(WalletIdentifier.WalletId), IsUnique = true)]
    public class WalletIdentifier : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public Asset? Currency { get; set; }
        public Exchange? Owner { get; set; }
        public string? WalletId { get; set; }
        public string? DestinationTag { get; set; }
        public bool IsNew { get; set; }
        public long ExpireTime { get; set; }
        public DateTime DateAdded { get; set; }
        public int? GetHash()
        {
            if(_hash == null)
            {
                _hash = WalletId  != null ? WalletId.GetHashCode() : null;
            }
            return _hash;
        }
    }
}
