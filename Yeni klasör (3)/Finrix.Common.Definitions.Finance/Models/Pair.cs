using Finrix.Common.Definitions.Finance.Enums;
using Finrix.Common.Definitions.Finance.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(Pair.FriendlyName), IsUnique = true)]
    public class Pair : IEquatable<Pair>, IEntity
    {
        /// <summary>
        /// Generate unique hash and cache it.
        /// 
        /// </summary>
        private int? _hash=null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public DateTime DateAdded { get; set; }
        public decimal? Collateral { get; set; }
        public long ExchangeId { get; set; }
        public PairGroup? PairGroup { get; set; }
        public long? PairGroupId { get; set; }
        public Exchange Exchange { get; set; }
        [Column(TypeName = "varchar(64)")]
        public TradeContext Context { get; set; } = TradeContext.Spot;
        public string? FriendlyName { get; set; }
        public string? RawName { get; set; }
        public string? ExchangeName { get; set; }
        public string? SocketExchangeName { get; set; }
        public long Asset1Id { get; set; }
        public Asset Asset1 { get; set; }
        public long Asset2Id { get; set; }
        public Asset Asset2 { get; set; }
        [Column(TypeName = "varchar(64)")]
        public TradingFeeLevel TradingFeeLevel { get; set; } = TradingFeeLevel.Primary;
        [Column(TypeName = "varchar(64)")]
        public PairType PairType { get; set; } = PairType.LOB;

        public string? SmartContractAddress { get; set; } = "CEXPair";
        /// <summary>
        /// Required 
        /// </summary>
        public int LotDigit { get; set; } = 0;
        /// <summary>
        /// Required 
        /// </summary>
        public decimal LotIncrement { get; set; } = 1;  //(decimal) Math.Pow(10,-8);
        /// <summary>
        /// Required 
        /// </summary>
        public int PriceDigit { get; set; } = 2;
        /// <summary>
        /// Required 
        /// </summary>
        public decimal PriceIncrement { get; set; } = 0.01m;  //(decimal)Math.Pow(10, -8);

        /// <summary>
        /// Required 
        /// </summary>
        public decimal MinimumOrderAmount { get; set; }
        public decimal MaximumOrderAmount { get; set; }
        public decimal TakerFeeRate { get; set; } = 999;
        public decimal MakerFeeRate { get; set; } = 999;

        public string? BlockchainAddress { get; set; }
        public string? Blockchain { get; set; }
        public bool TradingFeeTakenFromBoughtAmount { get; set; } = false;
        public bool TradingFeeTakenFromSoldAmount { get; set; } = true;
        public bool isActive { get; set; } = true;
        public bool isExpired { get; set; } = false;
        public bool isDeleted { get; set; } = false;

        public bool isBrutTakas { get; set; } = true;  
        public bool isDuzActive { get; set; } = true;  
        public bool isTersActive { get; set; } = true;  

        public Pair(){}

        public Pair(Asset baseAsset,Asset quoteAsset, Exchange exchange)
        {
            this.Exchange = exchange;
            this.Asset1 = baseAsset;
            this.Asset2 = quoteAsset;
            this.RawName = this.Asset1.Name + "_" + this.Asset2.Name;

            //this.TradingFeeLevel = (this.Exchange.RestIntegrator?.IsInitialized ?? false) ?
            //    (this.Exchange.RestIntegrator?.GetTradingFeeLevel(this)?? this.TradingFeeLevel) : this.TradingFeeLevel;

            //this.ExchangeName = Exchange.RestIntegrator?.PairToMarketString(this) ?? null;
            //this.SocketExchangeName = Exchange.SocketIntegrator?.PairToMarketString(this) ?? null;

            this.FriendlyName = this.ToString();
            this.DateAdded = DateTime.UtcNow.AddHours(3);  //Parsing.DbSafeUtcDateTimeNow.AddHours(3);
        }

        //public decimal GetTakerFee()
        //{
        //    try
        //    {
        //        if (this.Exchange.Config.TradingFeesAutomated)
        //            return this.TakerFeeRate;
        //        else
        //        {
        //            var TradingFeeObj = ConfigController.TradingFeeDictionary[this.Exchange];
                
        //            switch (this.TradingFeeLevel)
        //            {
        //                case TradingFeeLevel.Primary:
        //                    return TradingFeeObj.PrimaryTakerFeeRate;
        //                case TradingFeeLevel.Secondary:
        //                    return TradingFeeObj.SecondaryTakerFeeRate;
        //                case TradingFeeLevel.Tertiary:
        //                    return TradingFeeObj.TertiaryTakerFeeRate;
        //            }
        //        }
            
        //        return this.TakerFeeRate;
        //    }
        //    catch
        //    {
        //        return this.TakerFeeRate;
        //    }
        //}

        //public decimal GetMakerFee()
        //{
        //    if (this.Exchange.Config.TradingFeesAutomated)
        //        return this.MakerFeeRate;
        //    else
        //    {
        //        var TradingFeeObj = ConfigController.TradingFeeDictionary[this.Exchange];
                
        //        switch (this.TradingFeeLevel)
        //        {
        //            case TradingFeeLevel.Primary:
        //                return TradingFeeObj.PrimaryMakerFeeRate;
        //            case TradingFeeLevel.Secondary:
        //                return TradingFeeObj.SecondaryMakerFeeRate;
        //            case TradingFeeLevel.Tertiary:
        //                return TradingFeeObj.TertiaryMakerFeeRate;
        //        }
        //    }

        //    return 999;
        //}



        public List<Asset?> GetAssets()
        {
            return new List<Asset?>() { Asset1, Asset2 };
        }

        /// <summary>
        /// Does this pair contains given currency.
        /// </summary>
        /// <param name="currency">Must be uppercase.</param>
        /// <returns></returns>
        public bool IsSymbolOfCurrency(string currency)
        {
            if (this.RawName == null)
                return false;

            return this.Asset1.Name == currency || this.Asset2.Name == currency;
        }

        ///// <summary>
        ///// Convert pair to required exchange format
        ///// </summary>
        ///// <param name="exchange"></param>
        ///// <returns></returns>
        //public string ToMarketSymbol(bool ForSocketIntegrator = false)
        //{
        //    if(ForSocketIntegrator)
        //        return ExchangeName ?? this.Exchange.SocketIntegrator.PairToMarketString(this);
        //    else
        //        return SocketExchangeName ?? this.Exchange.RestIntegrator.PairToMarketString(this);
        //}

        /// <summary>
        /// ex. "BTC_TRY-Kraken"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return this.RawName + " - " + this.Exchange.Name;
        }

        /// <summary>
        /// ex. from BTC_TRY to BTC/TRY
        /// </summary>
        /// <returns></returns>
        public string ToIsoFormat()
        {
            return this.RawName.Replace("_", "/");
        }
        private NumberFormatInfo lotNumberFormat { get; set; } = null;

        [NotMapped]
        public NumberFormatInfo LotNumberFormat
        {
            get
            {
                if (lotNumberFormat != null)
                {
                    return lotNumberFormat;
                }
                else
                {
                    lotNumberFormat = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = this.LotDigit, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
                    return lotNumberFormat;
                }
            }
        }
        private NumberFormatInfo priceNumberFormat { get; set; } = null;

        [NotMapped]
        public NumberFormatInfo PriceNumberFormat
        {
            get
            {
                if (priceNumberFormat != null)
                {
                    return priceNumberFormat;
                }
                else
                {
                    priceNumberFormat = new NumberFormatInfo() { NumberDecimalSeparator = ",", NumberDecimalDigits = this.PriceDigit, NumberGroupSeparator = ".", NumberGroupSizes = new int[] { 3 } };
                    return priceNumberFormat;
                }
            }
        }


        #region Override Equality for Dictionary

        public static bool operator ==(Pair pair1, Pair pair2)
        {
            if (object.ReferenceEquals(pair1, null))
                return object.ReferenceEquals(pair2, null);

            return pair1.Equals(pair2);
        }

        public static bool operator !=(Pair pair1, Pair pair2)
        {
            return !(pair1 == pair2);
        }

        public override bool Equals(object? obj)
        {
            Pair? other = obj as Pair;

            if (other is null)
                return false;

            return Equals(other);
        }

        public bool Equals(Pair? other)
        {
            if (other is null)
                return false;

            return (_hash ?? GetHash().Value) == other._hash;
        }

        #endregion

        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }
        public int? GetHash()
        {
            if(_hash == null)
            {
                _hash = FriendlyName != null ? (FriendlyName + SmartContractAddress).GetHashCode() : null;
            }
            return _hash;
        }

    }
}
