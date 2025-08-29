using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace UMS.Common.Utilities.Utility
{

    public class AppleReceiptVerification
    {
        private const string ProductionUrl = "https://buy.itunes.apple.com/verifyReceipt";
        private const string SandboxUrl = "https://sandbox.itunes.apple.com/verifyReceipt";

        public async Task<bool> VerifyReceiptAsync(string receiptData, bool useSandbox = false)
        {
            using (var client = new HttpClient())
            {
                var verificationUrl = useSandbox ? SandboxUrl : ProductionUrl;
                var requestData = new { receipt_data = receiptData };
                var json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(verificationUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    dynamic responseObject = JsonConvert.DeserializeObject(responseContent);
                    var result = responseObject.status == 0;
                    return result;
                }

                return false;
            }
        }
    }

}
