using Microsoft.Extensions.Configuration;
using SistemaControleLeitura.Application.DTOs.GoogleBooks;
using SistemaControleLeitura.Application.Interfaces;
using System.Net.Http.Json;

namespace SistemaControleLeitura.Infrastructure.Services {
    public class GoogleBooksService : IGoogleBooksService {

        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GoogleBooksService(HttpClient httpClient, IConfiguration configuration) {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleBooks:ApiKey"]
            ?? throw new InvalidOperationException("Chave da API do Google Books não configurada.");
        }

        public async Task<GoogleBooksRespostaDto> BuscarLivrosAsync(string titulo) {

            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O título da pesquisa é obrigatório.");

            var url = $"https://www.googleapis.com/books/v1/volumes?q={Uri.EscapeDataString(titulo)}&key={_apiKey}";

            var resultado = await _httpClient.GetAsync(url);

            resultado.EnsureSuccessStatusCode();

            var resposta = await resultado.Content.ReadFromJsonAsync<GoogleBooksRespostaDto>();

            if (resposta == null) 
                throw new InvalidOperationException("Não foi possível interpretar a resposta do Google Books.");

            return resposta;
        }
    }
}
