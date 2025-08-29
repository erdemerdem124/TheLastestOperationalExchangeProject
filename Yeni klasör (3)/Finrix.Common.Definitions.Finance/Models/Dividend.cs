using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Models
{
    public class Dividend : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }
        public int AssetId { get; set; }
        public Asset Asset { get; set; }
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateAdded { get; set; }
        public int? GetHash()
        {
            return (int?)Id;
        }

        //public Dividend()
        //{
        //    //AssetId = Asset.Id;
        //}
    }
}
