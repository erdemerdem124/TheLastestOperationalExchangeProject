using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using RestSharp.Authenticators;

namespace UMS.Common.Utilities.Helpers
{
    public class RestHelper
    {
        private RestClient client = new RestClient();

        public RestResponse SendRequest(string url, Method method)
        {
            var client = new RestClient();
            var request = new RestRequest(url, method);

            return client.ExecuteAsync(request).Result;
        }

        public async Task<RestResponse> SendRequestAsync(string url, Method method)
        {
            var request = new RestRequest(url, method);

            return await client.ExecuteAsync(request);
        }
    }
}
