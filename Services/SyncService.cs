using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Front_essetrack.database;
using Front_essetrack.Services;

namespace Front_essetrack.Services
{
    public class SyncService
    {
        private readonly AppDbContext _dbContext;
        private readonly HttpClient _httpClient;

        public SyncService()
        {
            _dbContext = new AppDbContext();
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://app.essetrack.com/report/apis/")
            };
        }

        public async Task SyncEntityAsync<T>(string endpoint) where T : class, ISyncEntity
        {
            var unsyncedItems = await _dbContext.Set<T>()
                .Where(e => !e.IsSynced)
                .ToListAsync();

            foreach (var item in unsyncedItems)
            {
                var json = JsonConvert.SerializeObject(item);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    item.IsSynced = true;
                }
            }

            await _dbContext.SaveChangesAsync();

            var serverResponse = await _httpClient.GetAsync(endpoint);
            if (serverResponse.IsSuccessStatusCode)
            {
                var json = await serverResponse.Content.ReadAsStringAsync();
                var itemsFromServer = JsonConvert.DeserializeObject<List<T>>(json);

                foreach (var serverItem in itemsFromServer)
                {
                    if (!_dbContext.Set<T>().Any(e => e.Id == serverItem.Id))
                    {
                        _dbContext.Set<T>().Add(serverItem);
                    }
                }

                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
