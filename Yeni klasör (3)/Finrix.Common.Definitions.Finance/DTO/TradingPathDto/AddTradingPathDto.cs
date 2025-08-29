using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;
using System.Collections.Generic;
using Finrix.Common.Definitions.Finance.DTO.TradeActionDto;

namespace Finrix.Common.Definitions.Finance.DTO.TradingPathDto
{
    public class AddTradingPathDto
    {
        [J("TradingActionSerializeds", NullValueHandling = N.Ignore)] public List<AddTradeActionDto> TradingActionSerializeds { get; set; }
        [J("OperationalPathInput", NullValueHandling = N.Ignore)] public string OperationalPathInput { get; set; }
    }
}
