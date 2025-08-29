namespace Finrix.Common.Definitions.Finance.GraphModel
{
    public enum GraphActionType
    {
        TradeOnLOB, // Limit Order Book
        TransferInsideBlockchain,
        TransferBetweenCEXes,
        BridgeToBlockchain,
        SwapOnLP, // Liquidity Pool
        WrapToken,
        UnwrapToken,
        WithdrawFromDex, // Decentralized Exchange
        DepositToDex
    }
    public enum GraphAssetType
    {
        Stock,
        Cryptocurrency,
        Commodity,
        Bond,
        RealEstate,
        ETF,
        MutualFund
    }

    public enum GraphTradingType
    {
        Spot,
        Margin,
        Futures,
        Options
    }

    public enum GraphRegulatoryStatus
    {
        Regulated,
        Unregulated
    }
}
