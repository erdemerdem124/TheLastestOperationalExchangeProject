using Finrix.Common.Definitions.Finance.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UMS.Common.Base.Abstract;

namespace Finrix.Common.Definitions.Finance
{
    //[Index(nameof(ExchangeConfiguration.ExchangeId), IsUnique = true)]
    public class ExchangeConfiguration : IEntity
    {
        private int? _hash = null;
        public int Id { get; set; }
        public string? NotionPageId { get; set; }

        //[Required]
        //public virtual Exchange Exchange { get; set; }

        public long ExchangeId { get; set; }
        public bool IsActive { get; set; } = false;
        public DateTime DateAdded { get; set; }

        //Exchange Properties
        public int RiskFactor { get; set; } = 0;
        public bool TradingFeesAutomated { get; set; } = false;
        public virtual Asset AccumulateProfitIn { get; set; } //= Assets.USDT;

        //Will call Integrator.InitializeAsync
        public bool RestIntegratorNeedsToBeInitialized { get; set; } = false;
        public bool SocketIntegratorNeedsToBeInitialized { get; set; } = false;
        public bool FixIntegratorNeedsToBeInitialized { get; set; } = false;

        //Will create new object of the class by reflection
        public string? RestIntegratorClassName { get; set; }
        public string? SocketIntegratorClassName { get; set; }
        public string? FixIntegratorClassName { get; set; }

        //Will be used for executions or subscriptions
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationOrderbookSubscription { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationBalanceSubscription { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationNewLimitOrderSubmission{ get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationNewMarketOrderSubmission{ get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationOrderCancellation { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationOrderUpdate { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationOrderInfoQuerying { get; set; } = IntegrationType.NotSupported;

        //Limit Order Execution Methods
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationGoodTillDate { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationDayOrder { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationSessionOrder { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationNightSession { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationFillOrKill { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationFillAndKill { get; set; } = IntegrationType.NotSupported;

        //Transfers
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationCryptoWithdrawalSubmission { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationFiatWithdrawalSubmission { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationDepositInfoQuerying { get; set; } = IntegrationType.NotSupported;
        [Column(TypeName = "varchar(64)")]
        public IntegrationType IntegrationWitdrawalInfoQuerying { get; set; } = IntegrationType.NotSupported;

        public override int GetHashCode()
        {
            return this.GetHash().Value;
        }
        public int? GetHash()
        {
            if (_hash == null)
            {
                _hash = ExchangeId != null ? (int) ExchangeId : null;
            }
            return _hash;
        }
    }
}
