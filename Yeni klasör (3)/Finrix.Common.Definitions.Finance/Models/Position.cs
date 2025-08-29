using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(Position.ticket), IsUnique = true)]
    public class Position : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        /// <summary>
        ///  Unique number assigned to each newly opened position
        ///  
        /// </summary>
        public string? NotionPageId { get; set; }
        public string ticket { get; set; }
        /// <summary>
        /// Position opening time in milliseconds since 01.01.1970
        /// </summary>
        public long timeMiliseconds { get; set; }

        /// <summary>
        /// Buy or Sell 
        /// </summary>
        [Column(TypeName = "varchar(64)")]
        public Direction direction { get; set; }

        /// <summary>
        /// Position changing time in milliseconds since 01.01.1970
        /// </summary>
        public long timeUpdateMiliseconds { get; set; }

        /// <summary>
        /// Position Volume
        /// </summary> 
        public double volume { get; set; }

        /// <summary>
        ///	   Position open price
        /// </summary>
        public double openingPrice { get; set; }


        /// <summary>
        /// Current Price of the position Symbol
        /// </summary>

        public double currentPrice { get; set; }


        /// <summary>
        /// Profit from position
        /// </summary>
        public double profit { get; set; }

        /// <summary>
        /// Pair of this position
        /// </summary>

        public virtual Pair? Pair { get; set; }

        /// <summary>
        /// utility field
        /// </summary>

        public string comment { get; set; }

        public bool isFinalized { get; set; } = false;
        public DateTime DateAdded { get; set; }

        public int? GetHash()
        {
            if(_hash == null)
            {
                _hash = ticket != null ? ticket.GetHashCode() : null;
            }
            return _hash;
        }
    }
}
