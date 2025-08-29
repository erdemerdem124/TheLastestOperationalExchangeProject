using System;
using System.Collections.Generic;
using Notion.Client;
using System.Threading;
using System.Threading.Tasks;
using UMS.Common.Utilities.Miscellaneous;
using System.Linq;

namespace UMS.Common.Utilities.Notion
{
    class NotionClientWrapper
    {
        private readonly INotionClient _notionClient;
        private readonly AsyncRateGate _rateGate;

        public NotionClientWrapper(string authToken, int maxRequests, TimeSpan timeSpan)
        {
            _notionClient = NotionClientFactory.Create(new ClientOptions
            {
                AuthToken = authToken
            });
            _rateGate = new AsyncRateGate(maxRequests, timeSpan);
        }

        public async Task<Page> CreatePageAsync(PagesCreateParameters parameters, CancellationToken cancellationToken = default)
        {
            await _rateGate.WaitAsync();
            return await _notionClient.Pages.CreateAsync(parameters, cancellationToken);
        }

        public async Task<Database> CreateDatabaseAsync(DatabasesCreateParameters parameters, CancellationToken cancellationToken = default)
        {
            await _rateGate.WaitAsync();
            return await _notionClient.Databases.CreateAsync(parameters, cancellationToken);
        }

        public async Task<Page> UpdatePageAsync(string pageId, PagesUpdateParameters parameters, CancellationToken cancellationToken = default)
        {
            await _rateGate.WaitAsync();
            return await _notionClient.Pages.UpdateAsync(pageId, parameters, cancellationToken);
        }

        public async Task<Database> RetrieveDatabaseAsync(string databaseId, CancellationToken cancellationToken = default)
        {
            await _rateGate.WaitAsync();
            return await _notionClient.Databases.RetrieveAsync(databaseId, cancellationToken);
        }

        public async Task<List<Database>> SearchDatabasesAsync()
        {
            await _rateGate.WaitAsync();
            var databases = new List<Database>();
            var startCursor = string.Empty;

            while (true)
            {
                var response = await _notionClient.Search.SearchAsync(new SearchParameters
                {
                    Filter = new SearchFilter
                    {
                        Value = SearchObjectType.Database,
                    }
                });
                databases.AddRange(response.Results.Select(s => (Database)s));

                if (!response.HasMore || string.IsNullOrEmpty(response.NextCursor))
                    break;

                startCursor = response.NextCursor;
            }

            return databases;
        }

        public async Task<PaginatedList<Page>> QueryDatabaseAsync(string databaseId, DatabasesQueryParameters queryParams)
        {
            await _rateGate.WaitAsync();
            return await _notionClient.Databases.QueryAsync(databaseId, queryParams);
        }
        public async Task<Page> RetrievePageAsync(string pageId)
        {
            try
            {
                var page = await _notionClient.Pages.RetrieveAsync(pageId);
                return page;
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed
                Console.WriteLine($"Error retrieving page: {ex.Message}");
                throw;
            }
        }
    }

}
