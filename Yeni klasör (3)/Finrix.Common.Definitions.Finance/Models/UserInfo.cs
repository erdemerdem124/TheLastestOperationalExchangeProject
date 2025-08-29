using System;
using System.ComponentModel.DataAnnotations;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.Models
{
    public class UserInfo : IEntity
    {
        [Key]
        public int UserId { get; set; }
        public string? DisplayName { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime DateAdded { get; set; }
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        public int? GetHash()
        {
            return (int?)UserId;
        }
    }

}
