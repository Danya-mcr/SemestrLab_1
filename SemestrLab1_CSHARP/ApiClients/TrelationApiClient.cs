using Blo;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace SemestrLab1_CSHARP.ApiClients
{
    public class TrelationApiClient : IDisposable
    {
        private readonly HttpClient client;
        private readonly JsonSerializerOptions serializer;

        public TrelationApiClient(string baseUrl = "https://localhost:7286/api/")
        {
            client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };

            serializer = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<TrelationBlo>> GETAllChild(long parentId)
        {
            return await client.GetFromJsonAsync<List<TrelationBlo>>($"uil/TRELATION/child/{parentId}", serializer) ?? new List<TrelationBlo>();
        }

        public async Task<TrelationBlo> GETParent(long childId)
        {
            return await client.GetFromJsonAsync<TrelationBlo>($"uil/TRELATION/parent/{childId}", serializer) ?? null;
        }

        public async Task<bool> CREATE(TrelationBlo relation)
        {
            var response = await client.PostAsJsonAsync("uil/TRELATION", relation, serializer);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DELETE(long parentId, long childId)
        {
            var response = await client.DeleteAsync($"uil/TRELATION/{parentId}/{childId}");
            return response.IsSuccessStatusCode;
        }

        public void Dispose()
        {
            client.Dispose();
        }
    }
}