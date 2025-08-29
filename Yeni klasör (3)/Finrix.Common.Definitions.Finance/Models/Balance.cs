using Finrix.Common.Definitions.Finance.Enums;
using Finrix.Common.Definitions.Finance.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class Balance : ConcurrentDictionary<Asset, BalanceEntity>, IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public Exchange? OwnerExchange { get; }
        public Blockchain? Blockchain { get; }
        public DateTime DateFetched { get; }
        public DateTime DateAdded { get; set; }

        public Balance()
        {

        }

        public Balance(Exchange exchange)
        {
            this.OwnerExchange = exchange;
            this.DateFetched = DateTime.UtcNow.AddHours(3);  //Parsing.DbSafeUtcDateTimeNow.AddHours(3);
        }

        public Balance(Blockchain blockchain)
        {
            this.Blockchain = blockchain;
            this.DateFetched = DateTime.UtcNow.AddHours(3);  //Parsing.DbSafeUtcDateTimeNow.AddHours(3);
        }

        public int? GetHash()
        {
            throw new NotImplementedException();
        }
    }

    public class BalanceSnapshot : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public long OwnerExchangeId { get; set; }
        public Exchange? OwnerExchange { get; set; }
        public DateTime DateFetched { get; set; }
        public DateTime DateAdded { get; set; }
        [Column(TypeName = "varchar(64)")]
        public BalanceSnapshotType Type { get; set; }
        public virtual List<Capital> TotalAssets { get; set; } = new List<Capital>();







        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }
        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = OwnerExchange.Name != null ? (OwnerExchange.Name + Type.ToString()).GetHashCode() : null;
            }
            return _hash;
        }
    }

    public class BalanceEntity
    {
        public Capital? Available { get; set; }
        public Capital? Total { get; set; }


        public override string ToString() { return Total.ToString(); }
    }

}
