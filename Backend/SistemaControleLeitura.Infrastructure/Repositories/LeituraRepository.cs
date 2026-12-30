using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Infrastructure.Data;

namespace SistemaControleLeitura.Infrastructure.Repositories {
    public class LeituraRepository : ILeituraRepository {

        private readonly AppDbContext _context;

        public LeituraRepository(AppDbContext context) {
            _context = context;
        }

        public async Task CadastrarLeituraAsync(Leitura leitura, CancellationToken cancellationToken = default) {

            _context.Leituras.Add(leitura);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AtualizarLeituraAsync(Leitura leitura, CancellationToken cancellationToken = default) {

            _context.Leituras.Update(leitura);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ExcluirLeituraAsync(Leitura leitura, CancellationToken cancellationToken = default) {

            _context.Leituras.Remove(leitura);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Leitura?> ObterLeituraPorIdAsync(Guid idLeitura, Guid idUsuario, CancellationToken cancellationToken = default) {

            return await _context.Leituras.FirstOrDefaultAsync(
                leitura => leitura.IdLeitura == idLeitura && leitura.IdUsuario == idUsuario,
                cancellationToken);
        }

        public async Task<IEnumerable<Leitura>> ObterLeiturasAsync(Guid idUsuario, CancellationToken cancellationToken = default) {

            return await _context.Leituras
                .Where(leitura => leitura.IdUsuario == idUsuario)
                .ToListAsync(cancellationToken);
        }
    }
}
