using Blo;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace SemestrLab1_CSHARP.ApiClients
{
    public class TgroupApiClient : IDisposable
    {
        private readonly HttpClient client;
        private readonly JsonSerializerOptions serializer;

        public TgroupApiClient(string baseUrl = "https://localhost:7286/api/")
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

        public async Task<bool> CREATE(TgroupBlo group)
        {
            var response = await client.PostAsJsonAsync("uil/TGROUP", group, serializer);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<TgroupBlo>> GETAll()
        {
            return await client.GetFromJsonAsync<List<TgroupBlo>>("uil/TGROUP", serializer) ?? new List<TgroupBlo>();
        }

        public async Task<TgroupBlo> GETById(long id)
        {
            var response = await client.GetAsync($"uil/TGROUP/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TgroupBlo>(serializer);
            }

            return null;
        }

        public async Task<TgroupBlo> GETLast()
        {
            var response = await client.GetAsync("uil/TGROUP/last");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TgroupBlo>(serializer);
            }

            return null;
        }

        public async Task<bool> UPDATE(TgroupBlo group)
        {
            var response = await client.PutAsJsonAsync("uil/TGROUP", group, serializer);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DELETE(long id)
        {
            var response = await client.DeleteAsync($"uil/TGROUP/{id}");
            return response.IsSuccessStatusCode;
        }

        public void Dispose()
        {
            client.Dispose();
        }
    }
}