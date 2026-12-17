using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Infrastructure.Data;

namespace SistemaControleLeitura.Infrastructure.Repositories {
    public class LivroRepository : ILivroRepository {

        private readonly AppDbContext _context;

        public LivroRepository(AppDbContext context) {
            _context = context;
        }

        public async Task CadastrarLivroAsync(Livro livro, CancellationToken cancellationToken = default) {

            _context.Livros.Add(livro);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task AtualizarLivroAsync(Livro livro, CancellationToken cancellationToken = default) {

            _context.Livros.Update(livro);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ExcluirLivroAsync(Livro livro, CancellationToken cancellationToken = default) {

            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Livro?> ObterLivroPorIdAsync(Guid idLivro, Guid idUsuario, CancellationToken cancellationToken = default) {

            return await _context.Livros.FirstOrDefaultAsync(
                livro => livro.IdLivro == idLivro && livro.IdUsuario == idUsuario,
                cancellationToken);
        }

        public async Task<IEnumerable<Livro>> ObterLivrosAsync(Guid idUsuario, CancellationToken cancellationToken = default) {

            return await _context.Livros
                .Where(livro => livro.IdUsuario == idUsuario)
                .ToListAsync(cancellationToken);
        }
    }
}
