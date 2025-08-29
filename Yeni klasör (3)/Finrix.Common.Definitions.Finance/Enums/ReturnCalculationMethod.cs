namespace Finrix.Common.Definitions.Finance.Enums
{
    public enum ReturnCalculationMethod
    {
        CalculateArbitrageProfit1LevelDepth, 
        CalculateDualArbitrageProfitDepthByTargetReturn,
        CalculateBistViopSpotFutures,
        CalculateBistViopSpotFuturesQuad,
        CalculateDexToCex,
        CalculateDexToDex
    }
}