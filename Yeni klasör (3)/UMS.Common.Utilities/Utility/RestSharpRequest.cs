using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RestSharp;

namespace UMS.Common.Utilities.Utility
{
    class RestSharpRequest
    {
        public RestClient Client { get; set; }
        public RestRequest Request { get; set; }

        public RestSharpRequest()
        {
        }

        public RestSharpRequest(RestClient client, RestRequest request)
        {
            this.Client = client;
            this.Request = request;
        }

        public RestSharpRequest(string url, Method method)
        {
            this.Client = new RestClient();
            this.Request = new RestRequest(url, method);
        }

        public RestResponse Execute()
        {
            return this.Client.ExecuteAsync(this.Request).Result;
        }

        public async Task<RestResponse> ExecuteAsync()
        {
            var response = await this.Client.ExecuteAsync(this.Request);

            return response;
        }
    }
}
