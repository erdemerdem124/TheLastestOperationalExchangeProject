namespace Finrix.Common.Definitions.Finance.Enums
{
    public enum RobotConfigurationType
    {
        //Initial Configs
        IsRobotOn = 1,
        IsGeneralModeOn = 2, 
        OrderDelaySec = 3, 
        MaxOrderAmountUSD = 4, 
        ButtonOrderAmountUSD = 5, 
        OrderThreshold = 6, 
        TrackThreshold = 7, 
        IsDemoMode = 8, 
        SlippageProtection = 9, 
        UsdTryConversionRateAdditionBid = 10, 
        UsdTryConversionRateAdditionAsk = 11, 
        EurTryConversionRateAdditionBid = 12, 
        EurTryConversionRateAdditionAsk = 13, 
        EurUsdConversionRateAdditionBid = 14, 
        EurUsdConversionRateAdditionAsk = 15, 
        TrackLevel1 = 16, 
        TrackLevel2 = 17, 
        TrackLevel3 = 18, 
        TrackLevel4 = 19,
        PortfolioCrossCheckTimeSec = 20, 
        PortfolioCrossCheckErrorThreshold = 21, 
        PortfolioCrossCheckWarningThreshold = 22, 
        OrderTimeoutSec = 23, 
        MaxConcurrentArbitrage = 24,

        OpportunitiesRefreshPeriodInSeconds = 25, 
        ArbitrageExecutionCompletionTimeoutInSeconds = 26,
        
        IsRebalancerRobotOn = 27, 
        StopArbitrageWhilePortfolioCrossCheck = 28,
        
        InterArbitrageDelay = 29, 
        MaxOrderbookTimeDifferenceMs = 30,
        
        OpportunityLifeSpanThresholdMs = 31,
        
        AutomaticPortfolioCleanupEnabled = 32,
        RunRobotOnStartup = 33,
        TimeoutReturnDropStep = 34,
        MaxReturnDropCount = 35, 
        FirstReturnDropTarget = 36,

        RestartIntervalInHours = 37, 
        OpportunityDumpThresholdPercentage = 38,



        //Tavan Taban Algo Configs
        ClosePositionOnOpen = 113,
        OpenPositionAfter = 114,
        // Entry Parameters
        PositionEntryAmountLot = 100,
        PositionEntryAmountTRY = 101,
        PositionEntryThresholdAmountTRY = 112,
        OpportunityPriceChangePercentage = 102,
        RobotPriceChangePercentage = 103,
        MaxPositionCount = 108,
        RemainingLevelCount = 109,
        IsBrutTakasTradeOn = 110,


        // Stop Loss Parameters
        PositionExitLot = 104,
        PositionExitThresholdAmountTRY = 111,
        PositionExitMarketOrder = 105,
        PositionExitPercentage = 106,
        ExitTimer = 107,
        


        // Spot Futures Arbitrage Config
        ForcedCapitalToFree = 115,
        ViopMinFreeCapital = 116,
        BistMinFreeCapital = 117,
        ViopInterestRate = 118,
        ViopPortfolioRatio = 119,
        BistPortfolioRatio = 120,
        OrderDelayMs = 121,
        RobotOrderAmountTRY = 122,
        MaxMarketOpportunityReturn = 123,
        ClosePositionThreshold = 124,
        PortfolioDominationLimit = 125,
        BISTShortPrevention = 126,
        VIOPLongPrevention = 127,
        RunOnlyInBistWorkHours = 128,
        ReturnDropStep = 129,
        OpenOrdersTableRefreshPeriod = 130,
        BistBalanceCanBeNegative = 131,



        //Crypto Market Maker 
        OpenOrderCount = 132,
        Spread = 133,
        MinPrice = 134,
        MaxPrice = 135,
        SkewnessFactor = 136,
        CurtosisFactor = 137,
        WashTradingAmountUsdMin = 138,
        WashTradingAmountUsdMax = 139,
        WashTradingPeriodMin = 140,
        WashTradingPeriodMax = 141,
        WashTradingTakerDelayMin = 142,
        WashTradingTakerDelayMax = 143,
        WashTradingExecuteOnMid = 144,
        BalanceFetchPeriod =145,
        WashTradingIsRobotOn=146,
        WashTradingPriceRandomnessFactor=147,
        WashTradingMinExpectedSpread=148,
        WashTradingDailyUSDTVolumeLimit = 149,

        //Spot Futures
        SameAssetArbitrageDelay = 150,

        //Crypto Market Maker
        StartAutomatically = 151,

        //Spot Futures
        StopRobotAfterUnsuccessfulOrders = 152,

        //Crypto Market Maker
        MarketMakerMaxOrderPrice = 153,
        MarketMakerMinOrderPrice = 154,
        MarketMakerOrderCount = 155,
        MarketMakerMeanValueMargin = 156,
        MarketMakerVariance = 157,
        MarketMakerOrderbookVolume = 158,

        //Spot Futures
        AutomaticCleanupOrdersEnabled = 159,
        AutoPilotMode = 160,
        AutoPilotPeriod = 161,
        AutoPilotOrderThresholdAddition = 162,
        AutoPilotOrderThresholdBackwardAddition = 163,
        AutoPilotIncludeDominationLimit = 164


    }

}
