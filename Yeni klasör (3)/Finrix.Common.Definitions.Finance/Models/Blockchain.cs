using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Models
{
    public class Blockchain : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public string BlockchainName { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "varchar(64)")]
        public BlockchainType BlockchainType { get; set; }
        public string RpcUrl { get; set; }


        public override bool Equals(object? obj)
        {
            var other = obj as Blockchain;

            if (other == null)
                return false;

            return Equals(other);
        }

        public bool Equals(Blockchain? other)
        {
            return this.BlockchainName == other?.BlockchainName;
        }
        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = BlockchainName != null ? BlockchainName.GetHashCode() : null;
            }

            return _hash;
        }
    }
}
