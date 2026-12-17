using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Infrastructure.Data;
using SistemaControleLeitura.Infrastructure.Repositories;

namespace SistemaControleLeitura.Tests.Infrastructure {
    public class LivroRepositoryTests : IDisposable {

        private readonly SqliteConnection _connection;
        private readonly AppDbContext _context;
        private readonly LivroRepository _repository;

        public LivroRepositoryTests() {

            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _repository = new LivroRepository(_context);
        }

        public void Dispose() {
            _context.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task CadastrarLivroAsync_QuandoLivroValido_DevePersistirLivro() {

            var livro = await CadastrarLivroValidoAsync();

            var livroSalvo = await _context.Livros
                .FirstOrDefaultAsync(l => l.IdLivro == livro.IdLivro);

            Assert.NotNull(livroSalvo);
            Assert.Equal(livro.IdUsuario, livroSalvo.IdUsuario);
            Assert.Equal(livro.Titulo, livroSalvo.Titulo);
            Assert.Equal(livro.Autor, livroSalvo.Autor);
            Assert.Equal(livro.NumeroPaginas, livroSalvo.NumeroPaginas);
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoLivroExiste_DeveAtualizarLivro() {

            var livro = await CadastrarLivroValidoAsync();

            livro.AlterarTitulo("Água Viva");

            await _repository.AtualizarLivroAsync(livro);

            _context.ChangeTracker.Clear();

            var resultado = await _repository
                .ObterLivroPorIdAsync(livro.IdLivro, livro.IdUsuario);

            Assert.NotNull(resultado);
            Assert.Equal("Água Viva", resultado.Titulo);
        }

        [Fact]
        public async Task ExcluirLivroAsync_QuandoLivroExiste_DeveExcluirLivro() {

            var livro = await CadastrarLivroValidoAsync();

            await _repository.ExcluirLivroAsync(livro);

            var quantidadeLivros = await _context.Livros.CountAsync();

            Assert.Equal(0, quantidadeLivros);
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoLivroExiste_DeveRetornarLivro() {

            var livro = await CadastrarLivroValidoAsync();

            var resultado = await _repository
                .ObterLivroPorIdAsync(livro.IdLivro, livro.IdUsuario);

            Assert.NotNull(resultado);
            Assert.Equal(livro.IdUsuario, resultado.IdUsuario);
            Assert.Equal(livro.Titulo, resultado.Titulo);
            Assert.Equal(livro.Autor, resultado.Autor);
            Assert.Equal(livro.NumeroPaginas, resultado.NumeroPaginas);
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoLivroNaoExiste_DeveRetornarNull() {

            var idLivroInexistente = Guid.NewGuid();
            var idUsuario = Guid.NewGuid();

            var resultado = await _repository.ObterLivroPorIdAsync(idLivroInexistente, idUsuario);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoUsuarioNaoForDonoDoLivro_DeveRetornarNull() {

            var idUsuario = Guid.NewGuid();

            var livro = await CadastrarLivroValidoAsync();

            var resultado = await _repository
                .ObterLivroPorIdAsync(livro.IdLivro, idUsuario);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObterLivrosAsync_QuandoUsuarioPossuiLivros_DeveRetornarSomenteSeusLivros() {

            var usuario1 = CriarUsuarioValido();

            var usuario2 = new Usuario(
                "Ana",
                "ana@gmail.com",
                "senhaOriginal123"
            );

            var livro1 = new Livro(usuario1, "A Hora da Estrela", "Clarice Lispector", 88);
            var livro2 = new Livro(usuario1, "Água Viva", "Clarice Lispector", 96);
            var livro3 = new Livro(usuario2, "Dom Casmurro", "Machado de Assis", 256);

            await _repository.CadastrarLivroAsync(livro1);
            await _repository.CadastrarLivroAsync(livro2);
            await _repository.CadastrarLivroAsync(livro3);

            var resultado = await _repository.ObterLivrosAsync(usuario1.IdUsuario);

            Assert.Equal(2, resultado.Count());
            Assert.All(resultado, livro => Assert.Equal(usuario1.IdUsuario, livro.IdUsuario));
            Assert.Contains(resultado, livro => livro.IdLivro == livro1.IdLivro);
            Assert.Contains(resultado, livro => livro.IdLivro == livro2.IdLivro);
            Assert.DoesNotContain(resultado, livro => livro.IdLivro == livro3.IdLivro);
        }

        [Fact]
        public async Task ObterLivrosAsync_QuandoUsuarioNaoPossuiLivros_DeveRetornarListaVazia() {

            var usuario = CriarUsuarioValido();

            var resultado = await _repository
                .ObterLivrosAsync(usuario.IdUsuario);

            Assert.Empty(resultado);
        }


        private Usuario CriarUsuarioValido() {

            return new Usuario(
                "Maria",
                "maria@gmail.com",
                "senhaOriginal123"
            );
        }

        private async Task<Livro> CadastrarLivroValidoAsync() {

            var usuario = CriarUsuarioValido();

            var livro = new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                88
                );

            await _repository.CadastrarLivroAsync(livro);

            return livro;
        }
    }
}
