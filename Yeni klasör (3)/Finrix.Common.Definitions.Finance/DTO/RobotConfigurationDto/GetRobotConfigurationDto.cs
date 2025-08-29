using Finrix.Common.Definitions.Finance.Enums;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance.DTO.RobotConfigurationDto
{
    public class GetRobotConfigurationDto : IDto
    {
        public int Id { get; set; }
        public RobotConfigurationType Type { get; set; } // RobotConfigurationType
        public string Name { get; set; }
        public double? DoubleValue { get; set; }
        public string StringValue { get; set; }
        public bool? BoolValue { get; set; }
        public double? PercentageValue { get; set; }
        public string Unit { get; set; }
        public int DigitCount { get; set; }
        public decimal EditorChangeStep { get; set; }
        public bool IsVisible { get; set; }
        public string CssClass { get; set; }
        public string UserFriendlyName { get; set; }
        public string CustomerFriendlyName { get; set; }
        public decimal OrderNumber { get; set; }
        public WebValueEditorType EditorType { get; set; } // WebValueEditorType
    }
}
