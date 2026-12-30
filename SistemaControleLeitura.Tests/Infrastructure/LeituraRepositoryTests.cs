using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Infrastructure.Data;
using SistemaControleLeitura.Infrastructure.Repositories;

namespace SistemaControleLeitura.Tests.Infrastructure {
    public class LeituraRepositoryTests : IDisposable {

        private readonly SqliteConnection _connection;
        private readonly AppDbContext _context;
        private readonly LeituraRepository _repository;

        public LeituraRepositoryTests() {

            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _repository = new LeituraRepository(_context);
        }

        public void Dispose() {
            _context.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task CadastrarLeituraAsync_QuandoLeituraValida_DevePersistirLeitura() {

            var leitura = await CriarLeituraAsync();

            var leituraSalva = await _context.Leituras
                .FirstOrDefaultAsync(l => l.IdLeitura == leitura.IdLeitura);

            Assert.NotNull(leituraSalva);
            Assert.Equal(leitura.IdLeitura, leituraSalva.IdLeitura);
            Assert.Equal(leitura.IdUsuario, leituraSalva.IdUsuario);
            Assert.Equal(leitura.IdLivro, leituraSalva.IdLivro);
        }

        [Fact]
        public async Task AtualizarLeituraAsync_QuandoLeituraExiste_DeveAtualizarLeitura() {

            var leitura = await CriarLeituraAsync();

            var dataInicio = DateTime.Today.AddDays(-2);
            leitura.RegistrarComoLendo(dataInicio);

            await _repository.AtualizarLeituraAsync(leitura);

            _context.ChangeTracker.Clear();

            var leituraAtualizada = await _context.Leituras
                .FirstOrDefaultAsync(l => l.IdLeitura == leitura.IdLeitura);

            Assert.NotNull(leituraAtualizada);
            Assert.Equal(leitura.StatusLeitura, leituraAtualizada.StatusLeitura);
            Assert.Equal(dataInicio, leituraAtualizada.DataInicio);
        }

        [Fact]
        public async Task ExcluirLeituraAsync_QuandoLeituraExiste_DeveExcluirLeitura() {

            var leitura = await CriarLeituraAsync();

            await _repository.ExcluirLeituraAsync(leitura);

            var leituraExcluida = await _context.Leituras
                .FirstOrDefaultAsync(l => l.IdLeitura == leitura.IdLeitura);

            Assert.Null(leituraExcluida);
        }

        [Fact]
        public async Task ObterLeituraPorIdAsync_QuandoLeituraExiste_DeveRetornarLeitura() {

            var leitura = await CriarLeituraAsync();

            var resultado = await _repository.ObterLeituraPorIdAsync(
                leitura.IdLeitura,
                leitura.IdUsuario);

            Assert.NotNull(resultado);
            Assert.Equal(leitura.IdLeitura, resultado.IdLeitura);
            Assert.Equal(leitura.IdUsuario, resultado.IdUsuario);
        }

        [Fact]
        public async Task ObterLeituraPorIdAsync_QuandoLeituraNaoExiste_DeveRetornarNull() {

            var idLeitura = Guid.NewGuid();
            var usuario = CriarUsuario();

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var resultado = await _repository.ObterLeituraPorIdAsync(
                idLeitura,
                usuario.IdUsuario);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObterLeituraPorIdAsync_QuandoLeituraPertenceAOutroUsuario_DeveRetornarNull() {

            var leitura = await CriarLeituraAsync();
            var outroUsuario = CriarUsuario();

            _context.Usuarios.Add(outroUsuario);
            await _context.SaveChangesAsync();

            var resultado = await _repository.ObterLeituraPorIdAsync(
                leitura.IdLeitura,
                outroUsuario.IdUsuario);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObterLeiturasAsync_QuandoUsuarioPossuiLeituras_DeveRetornarSomenteSuasLeituras() {

            var primeiraLeitura = await CriarLeituraAsync();
            var segundaLeitura = await CriarLeituraAsync(
                CriarUsuario());

            var resultado = await _repository.ObterLeiturasAsync(
                primeiraLeitura.IdUsuario);

            Assert.Single(resultado);
            Assert.Contains(resultado, l =>
                l.IdLeitura == primeiraLeitura.IdLeitura);
            Assert.DoesNotContain(resultado, l =>
                l.IdLeitura == segundaLeitura.IdLeitura);
        }

        [Fact]
        public async Task ObterLeiturasAsync_QuandoUsuarioNaoPossuiLeituras_DeveRetornarListaVazia() {

            var usuario = CriarUsuario();

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var resultado = await _repository.ObterLeiturasAsync(
                usuario.IdUsuario);

            Assert.Empty(resultado);
        }

        private async Task<Leitura> CriarLeituraAsync(Usuario? usuario = null) {

            usuario ??= CriarUsuario();

            if (!_context.Usuarios.Local.Any(u =>
                u.IdUsuario == usuario.IdUsuario)) {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }

            var livro = new Livro(
                usuario,
                "O Pequeno Príncipe",
                "Antoine de Saint-Exupéry",
                96);

            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();

            var leitura = new Leitura(usuario, livro);

            await _repository.CadastrarLeituraAsync(leitura);

            return leitura;
        }

        private static Usuario CriarUsuario() {

            return new Usuario(
                "Maria Silva",
                $"maria{Guid.NewGuid():N}@email.com",
                "hashSenha123"
            );
        }
    }
}
