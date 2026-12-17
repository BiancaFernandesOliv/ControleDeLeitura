using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.Interfaces {
    public interface ILivroService {

        Task<Livro> CadastrarLivroAsync(Guid idUsuario, LivroCadastroDto livroDto);
        Task<Livro> AtualizarLivroAsync(Guid idLivro, Guid idUsuario, LivroAtualizacaoDto livroDto);
        Task ExcluirLivroAsync(Guid idLivro, Guid idUsuario);
        Task<Livro?> ObterLivroPorIdAsync(Guid idLivro, Guid idUsuario);
        Task<IEnumerable<Livro>> ObterLivrosAsync(Guid idUsuario);
    }
}
