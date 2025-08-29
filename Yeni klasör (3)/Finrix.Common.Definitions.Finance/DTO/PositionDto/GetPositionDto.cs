using Finrix.Common.Definitions.Finance.DTO.PairDto;
using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.PositionDto
{
    public class GetPositionDto : IDto
    {
        public int Id { get; set; }
        public string ticket { get; set; }
        public long timeMiliseconds { get; set; }
        public Direction direction { get; set; } // Direction
        public long timeUpdateMiliseconds { get; set; }
        public double volume { get; set; }
        public double openingPrice { get; set; }
        public double currentPrice { get; set; }
        public double profit { get; set; }
        public virtual GetPairDto Pair { get; set; }
        public string comment { get; set; }
        public bool isFinalized { get; set; }
    }
}
