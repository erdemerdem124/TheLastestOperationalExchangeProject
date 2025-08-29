using System;
using System.ComponentModel.DataAnnotations.Schema;
using Finrix.Common.Definitions.Finance.Enums;
using Finrix.Common.Definitions.Finance.Models;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(Exchange.Name), IsUnique = true)]
    public class Exchange :IEntity,  IEquatable<Exchange>
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public DateTime DateAdded { get; set; }
        public string Name { get; set; }
        public bool IsCurrencyConvertor { get; set; }
        public ExchangeConfiguration Config { get; set; }
        [Column(TypeName = "varchar(64)")]
        public TradeContext Context { get; set; } = TradeContext.Spot;
        [Column(TypeName = "varchar(64)")]
        public ExchangeType ExchangeType { get; set; } = ExchangeType.CEX;
        
        public string? RouterAddress { get; set; }
        public string? FactoryAddress { get; set; }
        public virtual Blockchain? Blockchain { get; set; }
        public long? BlockchainId { get; set; } 
        public Exchange()
        { 
        }
        
        public Exchange(string name)
        {
            this.Name = name;
            this.DateAdded = DateTime.UtcNow.AddHours(3); // Parsing.DbSafeUtcDateTimeNow.AddHours(3);
        }
        public Exchange(string name, bool IsCurrencyConvertor)
        {
            this.Name = name;
            this.IsCurrencyConvertor = IsCurrencyConvertor;
        }

        public override string ToString()
        {
            return this.Name;
        }

        #region Override Equality for Dictionary

        public override bool Equals(object? obj)
        {
            var other = obj as Exchange;

            if (other == null)
                return false;

            return Equals(other);
        }

        public bool Equals(Exchange? other)
        {
            return this.Name == other?.Name;
        }

        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }

        #endregion

        public int? GetHash()
        {
            if(_hash == null)
            {
                _hash = Name != null ? Name.GetHashCode() : null;
            }
            return _hash; 
        }
    }
}
