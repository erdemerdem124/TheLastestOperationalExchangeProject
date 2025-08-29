using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    public class RobotConfiguration : IEntity
    {
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        [Column(TypeName = "varchar(64)")]
        public RobotConfigurationType Type { get; set; }
        public string Name { get; set; }
        public double? DoubleValue { get; set; }
        public string StringValue { get; set; }
        public bool? BoolValue { get; set; }
        public double? PercentageValue { get; set; }
        public string Unit { get; set; }
        public int DigitCount { get; set; }
        public decimal EditorChangeStep { get; set; }
        public bool IsVisible { get; set; } = true;
        public string CssClass { get; set; }
        public string UserFriendlyName { get; set; }
        public string CustomerFriendlyName { get; set; }
        public decimal OrderNumber { get; set; }

        [Column(TypeName = "varchar(64)")]
        public WebValueEditorType EditorType { get; set; }
        
        [Column(TypeName = "varchar(64)")]
        public GeneralRobotConfigurationType GeneralRobotConfigurationType { get; set; }
        public DateTime DateAdded { get; set; }
        public int? GetHash()
        {
            return (int?)Type; 
        }
    }

}
