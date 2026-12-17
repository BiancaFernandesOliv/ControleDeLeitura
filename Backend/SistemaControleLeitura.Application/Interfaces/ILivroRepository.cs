using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.Interfaces {
    public interface ILivroRepository {

        Task CadastrarLivroAsync(Livro livro, CancellationToken cancellationToken = default);
        Task AtualizarLivroAsync(Livro livro, CancellationToken cancellationToken = default);
        Task ExcluirLivroAsync(Livro livro, CancellationToken cancellationToken = default);
        Task<Livro?> ObterLivroPorIdAsync(Guid idLivro, Guid idUsuario, CancellationToken cancellationToken = default);
        Task<IEnumerable<Livro>> ObterLivrosAsync(Guid idUsuario, CancellationToken cancellationToken = default);
    }
}
