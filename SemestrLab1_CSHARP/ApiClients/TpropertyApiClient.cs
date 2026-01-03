using Blo;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace SemestrLab1_CSHARP.ApiClients
{
    public class TpropertyApiClient : IDisposable
    {
        private readonly HttpClient client;
        private readonly JsonSerializerOptions serializer;

        public TpropertyApiClient(string baseUrl = "https://localhost:7286/api/")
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

        public async Task<bool> CREATE(TpropertyBlo property)
        {
            var response = await client.PostAsJsonAsync("uil/TPROPERTY", property, serializer);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<TpropertyBlo>> GETAll()
        {
            return await client.GetFromJsonAsync<List<TpropertyBlo>>("uil/TPROPERTY", serializer) ?? new List<TpropertyBlo>();
        }

        public async Task<TpropertyBlo> GETById(long id)
        {
            var response = await client.GetAsync($"uil/TPROPERTY/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<TpropertyBlo>(serializer);
            }

            return null;
        }

        public async Task<bool> UPDATE(TpropertyBlo property)
        {
            var response = await client.PutAsJsonAsync("uil/TPROPERTY", property, serializer);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DELETE(long id)
        {
            var response = await client.DeleteAsync($"uil/TPROPERTY/{id}");
            return response.IsSuccessStatusCode;
        }

        public void Dispose()
        {
            client.Dispose();
        }
    }
}