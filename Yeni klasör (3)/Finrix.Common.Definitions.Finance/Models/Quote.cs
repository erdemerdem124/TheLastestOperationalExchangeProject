//using Finrix.Common.Utilities;

using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public struct Quote: IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        public decimal? askPrice;
        public decimal? askSize;
        public decimal? bidPrice;
        public decimal? bidSize;
        public decimal? lastPrice;
        public DateTime DateAdded { get; set; }
        public int? GetHash()
        {
            throw new System.NotImplementedException();
        }
    }
}