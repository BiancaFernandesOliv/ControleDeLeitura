using System.Text.Json.Serialization;

namespace SistemaControleLeitura.Application.DTOs.GoogleBooks {
    public class GoogleBooksImageLinksDto {

        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; set; }
    }
}
