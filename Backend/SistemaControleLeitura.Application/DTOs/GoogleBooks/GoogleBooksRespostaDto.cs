using System.Text.Json.Serialization;

namespace SistemaControleLeitura.Application.DTOs.GoogleBooks {
    public class GoogleBooksRespostaDto {

        [JsonPropertyName("totalItems")]
        public int TotalItens { get; set; }

        [JsonPropertyName("items")]
        public List<GoogleBooksItemDto>? Itens {  get; set; }
    }
}
