
using System.Text.Json.Serialization;

namespace SistemaControleLeitura.Application.DTOs.GoogleBooks {
    public class GoogleBooksItemDto {

        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("volumeInfo")]
        public GoogleBooksVolumeInfoDto? Detalhes { get; set; } 
    }
}
