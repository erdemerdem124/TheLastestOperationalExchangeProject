using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;

namespace Finrix.Common.Definitions.Finance.DTO.TradeActionDto
{
    public class AddTradeActionDto
    {
        [J("Exchange", NullValueHandling = N.Ignore)] public string Exchange { get; set; }
        [J("Pair", NullValueHandling = N.Ignore)] public string Pair { get; set; }
        [J("Direction", NullValueHandling = N.Ignore)] public string Direction { get; set; }
        [J("IsStarterNode", NullValueHandling = N.Ignore)] public string IsStarterNode { get; set; }
    }
}
