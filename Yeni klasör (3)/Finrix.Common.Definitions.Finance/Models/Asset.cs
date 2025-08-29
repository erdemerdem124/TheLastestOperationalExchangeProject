using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(Asset.Name), IsUnique = true)]
    //[Index(nameof(Asset.AbbreviationSymbol), IsUnique = true)]
    public class Asset : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public string Name { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        public Asset? ExtentionOf { get; set; }
        public decimal? ExtensionAssetAmount { get; set; }

        [Column(TypeName = "varchar(64)")]
        public AssetType? AssetType { get; set; }

        //[NotMapped]
        //public virtual Asset? Underlying { get; set; }

        public DateTime? Expiration { get; set; }

        public bool? IsPerpetual { get; set; }
        public decimal? FundingRate { get; set; }
        public TimeSpan? FundingPeriod { get; set; }

        public decimal? Leverage { get; set; }

        public string? AbbreviationSymbol { get; set; }
        public int? DisplayDecimals { get; set; } = 0;

        public string BlockchainAddress { get; set; } = "CexTokenOrEquity";
        public string Blockchain { get; set; } = "CEX";
        [Column(TypeName = "varchar(64)")]
        public AssetCategoryType AssetCategoryType { get; set; } = AssetCategoryType.Equity;

        public bool IsFiatCurrency => this.Name == "USD" || 
                                      this.Name == "EUR" || 
                                      this.Name == "TRY" || 
                                      this.Name == "GBP" || 
                                      this.Name == "CNH" || 
                                      this.Name == "JPY" || 
                                      this.Name == "AUD" ||
                                      this.Name == "CHF" ||
                                      this.Name == "CAD" ;
        
        public bool IsStableCoin => this.Name == "USDT" || 
                                      this.Name == "TUSD" || 
                                      this.Name == "USDC" || 
                                      this.Name == "UST" || 
                                      this.Name == "BUSD" || 
                                      this.Name == "USTF0" || 
                                      this.Name == "EURT" || 
                                      this.Name == "MXNT" || 
                                      this.Name == "CNHT" || 
                                      this.Name == "DAI";

        public NumberFormatInfo DisplayFormatInfo => new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = this.DisplayDecimals.Value, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };

        public Asset(string name)
        {
            Name = name.ToUpper();
            DateAdded = DateTime.UtcNow.AddHours(3);    //  Parsing.DbSafeUtcDateTimeNow.AddHours(3);
        }

        public Asset()
        {
        }

        public override string ToString()
        {
            return this.Name;
        }

        #region Override Equality

        public override bool Equals(object? obj)
        {
            var asset = obj as Asset;

            if (asset is null)
                return false;

            return this.Name + this.Blockchain == asset.Name + asset.Blockchain;
        }

        protected bool Equals(Asset other)
        {
            return Name + Blockchain == other.Name + other.Blockchain;
        }

        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }

        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = Name != null ? (Name + Blockchain).GetHashCode() : null;
            }

            return _hash;
        }

        //public static bool operator ==(Asset asset, string other)
        //{
        //    if (object.ReferenceEquals(asset, null))
        //        return object.ReferenceEquals(other, null);

        //    if (object.ReferenceEquals(other, null))
        //        return false;

        //    return asset.Name == other;
        //}

        //public static bool operator !=(Asset asset, string other)
        //{
        //    return !(asset == other);
        //}

        #endregion
    }
}