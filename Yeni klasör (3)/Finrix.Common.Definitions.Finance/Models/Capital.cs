using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(Capital.CurrencyId), IsUnique = true)]
    public class Capital : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        public long CurrencyId { get; set; }
        public virtual Asset Currency { get; set; }
        public decimal Amount { get; set; }
        public long BalanceSnapshotId { get; set; }
        public BalanceSnapshot BalanceSnapshot { get; set; }
        public DateTime DateAdded { get; set; } 
        public Capital(Asset currency, decimal amount)
        {
            Currency = currency;
            Amount = amount;
        }

        public Capital()
        {
        }
        public override string ToString()
        {
            return this.GetFormattedAmount()+ " " + Currency.Name;
        }

        //public Capital ConvertCapital(Asset TargetAsset, PriceType priceType = PriceType.Ask)
        //{
        //    decimal ConversionRate = OrderBookCrawler.GetPrice(TargetAsset + "_" + this.Currency.Name, priceType);

        //    if (ConversionRate == 0)
        //    {
        //        return new Capital(TargetAsset, 0);
        //    }
        //    else
        //    {
        //        return new Capital(TargetAsset, Math.Round(this.Amount / (ConversionRate + 0.0000000000001M), 8));
        //    }
        //}

        //public Capital ConvertCapital(Asset TargetAsset, Exchange TargetExchange, bool isMaker = false)
        //{
        //    decimal ConversionRate = OrderBookCrawler.GetPrice(TargetAsset + "_" + this.Currency.Name, TargetExchange, isMaker ? PriceType.Bid : PriceType.Ask);

        //    if (ConversionRate == 0)
        //    {
        //        return new Capital(TargetAsset, 0);
        //    }
        //    else
        //    {
        //        return new Capital(TargetAsset, Parsing.FloorDecimal(this.Amount / (ConversionRate + 0.0000000000001M), 8));
        //    }



        //    //if (this.Currency.Name == TargetAsset.Name) return this;

        //    //decimal? ConversionRate = 0;

        //    //string pairName = null;
        //    //string exchangeName = null;

        //    //var properResp = Pairs.GetPairs().TryGetValue(this.Currency.Name + "_" + TargetAsset + " - " + TargetExchange.Name, out Pair properNamedPair);

        //    //if (properResp)
        //    //{
        //    //    ConversionRate = OrderBookCrawler.GetWeightedPrice(properNamedPair, !isMaker ? Definitions.PriceType.Bid : Definitions.PriceType.Ask, !isMaker ? this.Amount : 0.000001m);

        //    //    return new Capital(TargetAsset, Math.Round(this.Amount * ConversionRate ?? 0, 8));
        //    //}

        //    //var unproperResp = Pairs.GetPairs().TryGetValue(TargetAsset + "_" + this.Currency.Name + " - " + TargetExchange.Name, out Pair unproperNamedPair);

        //    //if (unproperResp)
        //    //{
        //    //    ConversionRate = OrderBookCrawler.GetWeightedPrice(unproperNamedPair, !isMaker ? Definitions.PriceType.Ask : Definitions.PriceType.Bid, !isMaker ? this.ConvertCapital(TargetAsset).Amount : 0.000001m);

        //    //    return new Capital(TargetAsset, Math.Round(this.Amount / ConversionRate ?? 0, 8));
        //    //}

        //    //if(this.Currency == Assets.USD)
        //    //{
        //    //    return new Capital(Assets.USDT, this.Amount).ConvertCapital(TargetAsset, TargetExchange, isMaker);
        //    //}

        //    //return null;
        //}

        public string GetFormattedAmount(bool WithAbbverivationSuffix = false)
        {
            return this.Amount.ToString("N", this.Currency.DisplayFormatInfo);
        }

        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }
        public int? GetHash()
        {
            return (int?)Id;
        }
    }
}