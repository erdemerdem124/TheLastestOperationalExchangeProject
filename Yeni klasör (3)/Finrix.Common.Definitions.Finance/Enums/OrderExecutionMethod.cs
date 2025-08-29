namespace Finrix.Common.Definitions.Finance.Enums
{
    public enum OrderExecutionMethod
    {
        MarketOrder,
        FinrixPseudoMarketOrder,
        GoodTillCancelled,
        GoodTillDate,
        DayOrder,
        SessionOrder,
        NightSession,
        FillOrKill,
        FillAndKill,
        FinrixPseudoFillAndKill,
        FinrixTrailingPrice
    }
}
