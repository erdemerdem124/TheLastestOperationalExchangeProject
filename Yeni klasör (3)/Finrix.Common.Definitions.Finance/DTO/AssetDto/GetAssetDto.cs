using Finrix.Common.Definitions.Finance.Enums;
using System;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.AssetDto
{
    public class GetAssetDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateAdded { get; set; }
        public AssetType AssetType { get; set; } // AssetType
        public bool IsPerpetual { get; set; }
        public string AbbreviationSymbol { get; set; }

        //public NumberFormatInfo DisplayFormatInfo { get; set; }

    }
}
