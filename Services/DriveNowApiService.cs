using DriveNow.MVC.Models;
using System.Net.Http.Json;

namespace DriveNow.MVC.Services
{
    public class DriveNowApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DriveNowApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Cliente>> GetClientesAsync()
        {
            var client = _httpClientFactory.CreateClient("DriveNowAPI");
            return await client.GetFromJsonAsync<List<Cliente>>("api/clientes");
        }

        public async Task<List<Veiculo>> GetVeiculosAsync()
        {
            var client = _httpClientFactory.CreateClient("DriveNowAPI");
            return await client.GetFromJsonAsync<List<Veiculo>>("api/veiculos");
        }

        public async Task<Locacao> CriarLocacaoAsync(Locacao locacao)
        {
            var client = _httpClientFactory.CreateClient("DriveNowAPI");

          

            var response = await client.PostAsJsonAsync("api/locacoes", locacao);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new ApplicationException(error);
            }

            return await response.Content.ReadFromJsonAsync<Locacao>();
        }
    }
}