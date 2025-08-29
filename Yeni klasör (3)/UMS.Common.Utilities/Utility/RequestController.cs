using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMS.Common.Utilities.Utility
{
    class RequestController
    {
        public static string WaitAndSend(AsyncRateGate rateGate, RestSharpRequest request)
        {
            rateGate.WaitAsync().Wait();

            var response = request.Execute();

            if (!response.IsSuccessful)
                Console.WriteLine(DateTime.UtcNow.AddHours(3).ToString("dd/MM/yyyy HH:mm:ss.fff") + " " + request.Request.Resource + " Response is not successful.");

            return response.Content;
        }

        public static async Task<string> WaitAndSendAsync(AsyncRateGate rateGate, RestSharpRequest request)
        {
            await rateGate.WaitAsync();

            var response = await request.ExecuteAsync();

            if (!response.IsSuccessful)
                Console.WriteLine(DateTime.UtcNow.AddHours(3).ToString("dd/MM/yyyy HH:mm:ss.fff") + " " + request.Request.Resource + " Response is not successful.");

            return response.Content;
        }
    }
}
