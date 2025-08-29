using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Apis.AndroidPublisher.v3;
using Google.Apis.AndroidPublisher.v3.Data;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using System;
using System.Threading.Tasks;

namespace UMS.Common.Utilities.Utility
{

    public class GooglePlayReceiptVerification
    {
        private readonly AndroidPublisherService _publisherService;

        public GooglePlayReceiptVerification(string jsonKeyPath)
        {
            var credential = GoogleCredential.FromFile(jsonKeyPath)
                .CreateScoped(AndroidPublisherService.Scope.Androidpublisher);

            _publisherService = new AndroidPublisherService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "InstaGenius"
            });
        }

        public async Task<bool> VerifyPurchaseAsync(string packageName, string productId, string purchaseToken)
        {
            try
            {
                var purchase = await _publisherService.Purchases.Products.Get(packageName, productId, purchaseToken).ExecuteAsync();
                return purchase.PurchaseState == 0; // 0 indicates purchased
            }
            catch (Exception)
            {
                // Handle exceptions
                return false;
            }
        }
    }

}
