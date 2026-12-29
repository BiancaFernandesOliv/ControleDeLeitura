using SistemaControleLeitura.Application.DTOs.GoogleBooks;

namespace SistemaControleLeitura.Application.Interfaces {
    public interface IGoogleBooksService {

        Task<GoogleBooksRespostaDto> BuscarLivrosAsync(string titulo);
    }
}
