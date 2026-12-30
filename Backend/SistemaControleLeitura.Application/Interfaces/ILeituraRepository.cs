
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.Interfaces {
    public interface ILeituraRepository {

        Task CadastrarLeituraAsync(Leitura leitura, CancellationToken cancellationToken = default);
        Task AtualizarLeituraAsync(Leitura leitura, CancellationToken cancellationToken = default);
        Task ExcluirLeituraAsync(Leitura leitura, CancellationToken cancellationToken = default);
        Task<Leitura?> ObterLeituraPorIdAsync(Guid idLeitura, Guid idUsuario, CancellationToken cancellationToken = default);
        Task<IEnumerable<Leitura>> ObterLeiturasAsync(Guid idUsuario, CancellationToken cancellationToken = default);
    }
}
