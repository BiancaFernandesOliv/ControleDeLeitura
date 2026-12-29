using System.Text.Json.Serialization;

namespace SistemaControleLeitura.Application.DTOs.GoogleBooks {
    public class GoogleBooksVolumeInfoDto {

        [JsonPropertyName("title")]
        public string Titulo { get; set; } = string.Empty;

        [JsonPropertyName("authors")]
        public List<string>? Autores { get; set; }

        [JsonPropertyName("publisher")]
        public string? Editora { get; set; }

        [JsonPropertyName("publishedDate")]
        public string? DataPublicacao { get; set; }

        [JsonPropertyName("pageCount")]
        public int? NumeroPaginas { get; set; }

        [JsonPropertyName("imageLinks")]
        public GoogleBooksImageLinksDto? Capa { get; set; }
    }
}
