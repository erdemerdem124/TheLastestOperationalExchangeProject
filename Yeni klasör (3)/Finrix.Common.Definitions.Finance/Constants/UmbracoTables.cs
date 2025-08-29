namespace Finrix.Common.Definitions.Finance.Constants
{
    public static class UmbracoTables //TODO Convert to abstract class or interface
    {
        public const string BistFuturesViopCollateralTable = "bist-vadeli-sembol-tablosu";
        public const string ExchangeConfigurationsTable = "bot-yonetimi-table2";
        public const string GeneralArbitrageConfigurationTableSynchronizationMessage = "firsatlar-form-card";
        public const string ParseOrderstoWebDataTableDTO = "memory-acik-emirler-table";
        public const string OperationalPathConfigurationTable = "bist-vadeli-robot-yol-tablosu"; //"genel-robot-triangular-yol-tablosu";
        public const string OperationalPathConfigurationLiteTable = "bist-vadeli-robot-yol-hafif-tablosu"; //"genel-robot-triangular-yol-tablosu";
        public const string RobotConfigurationTableSynchronizationMessage = "firsatlar-form-card";
        public const string OpportunitiesTriangularByTargetReturnDataTableSynchronizationMessage = "triangular-firsatlar-table";
        public const string TradingFees = "bot-yonetimi-table2";
        public const string ExecutedTriangularArbitrageDataTableSynchronizationMessage = "ucgen-islemler-table";
        public const string InternalExecutedTriangularArbitrageDataTableSynchronizationMessage = "tum-ucgen-islemler-table";
        public const string FailedTrioArbitrageDataTableSynchronizationMessage = "basarisiz-ucgen-islemler-table";
        public const string ActiveTriangularArbitrageDataTableSynchronizationMessage = "acik-ucgen-islemler-table";
        public const string OrdersTable = "acik-emirler-table";
        public const string FailedDuoArbitrageDataTableSynchronizationMessage = "1";
        public const string BistFuturesSymbolExclusionAndViopReservationTable = "bist-vadeli-sembol-tablosu";
        public const string Dividends = "temettu-tablosu";
        public const string PortfolioCrossCheckTable = "portfolio-cross-check";
        public const string CrossCheckOrders = "cross-check-orders-table";
        

        public const string ExecutedArbitrageDataTableSynchronizationMessage = "bist-vadeli-tum-islemler-table";
        public const string FailedArbitrageDataTableSynchronizationMessage = "basarisiz-bist-vadeli-islemler-table";
        public const string HighestBistFuturesOpportunitiesTable = "bist-vadeli-en-yuksek-firsatlar-table";
        public const string OpportunitiesBistFuturesByTargetReturnDataTableSynchronizationMessage = "bist-vadeli-firsatlar-table";
        public const string OpportunitiesBackwardBistFuturesByTargetReturnDataTableSynchronizationMessage = "bist-vadeli-ters-firsatlar-table";
        public const string OpportunitiesLockedBackwardBistFuturesByTargetReturnDataTableSynchronizationMessage = "bist-vadeli-ters-kilitli-firsatlar-table";
        public const string UpdateExecutedBistFuturesArbitrageDataTable = "bist-vadeli-islemler-table";
        public const string UpdateBistFuturesArbitrageHistory = "bist-vadeli-islemler-history-table";
        public const string UpdateExecutedUnwindBistFuturesArbitrageDataTable = "bist-vadeli-dortlu-islemler-table";
        public const string UpdatePreviousExecutedBistFuturesArbitrageSummaryDataTable = "-ozet-bist-vadeli-islemler-table";

        public const string WebBalanceDataTableSynchronizationMessage = "bist-portfolio-table";
        public const string BalancesBIST_SummaryTable = "bist-portfolio-summary-table";
        public const string BalancesBIST_PortfolioTable = "bist-portfolio-table";
        public const string BalancesBIST_ViopSummaryTable = "viop-reservation-summary-table";      
        public const string OppTable = "triangular-firsatlar-table";
        public const string OpenOrders = "acik-emirler-table";
        public const string RobotConfigurationTable = "firsatlar-form-card";
        public const string ExchangeConfigurationTable = "bot-yonetimi-table2";
        public const string ExchangeBalancesIndividualTable = "hesaplarim-table1";
        public const string ActiveTriangularArbitrageDataTable = "acik-ucgen-islemler-table";


        
        public const string TavanTabanAlgoExecutionsTable = "gunluk-rapor-table";
        public const string TavanOpportunitiesDataTable = "tavan-firsatlar-tablosu";
        public const string TabanOpportunitiesDataTable = "taban-firsatlar-tablosu";
        public const string TavanTable = "son-tavan-hareketleri";
        public const string TabanTable = "son-taban-hareketleri";
        public const string PairGroupTable = "bot-yonetimi-pairConfig-table";

        public const string TeraIndicatorsTable = "indicators-table";

        public const string ViopTrioOpportunityTable = "viop-trio-oppotunities-table";
        public const string UpdateActiveBistFuturesArbitrageDataTable = "acik-bist-vadeli-islemler-table";

        public const string CryptoDualMonitorBTCFirsatlarTable = "btc-firsatlar-table";

        public const string UsedAsCollateralTable = "used-as-collateral-table";
        public const string CollateralRequirementsTable = "collateral-requirements-table";

        public const string CryptocurrencyNamesConfigsTable = "cryptocurrency-names-config-table";
        public const string CryptocurrencyNamesConfigsTableScreen5 = "cryptocurrency-names-config-table-screen-5";
        public const string FxRatesTable = "forex-fx-rates-table";


        public const string MarketMakerPortfolioTable = "market-maker-portfolio-table";
        public const string MarketMakerSummaryTable = "market-maker-daily-summary-table";
        public const string MarketMakerAvgCostTable = "market-maker-avg-cost-table";
        public const string MarketMakerSettingsTable = "crypto-market-maker-settings-table";
        public const string RobotConfigurationSettingsTable = "robot-configuration-settings-table";



        public const string UpdateReportTable = "update-daily-reports-table";
        public const string ShortSellingsTable = "aciga-satis-tablosu";
        public const string VirementHistoryTable = "transfer-history-table";


    }
}
