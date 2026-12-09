using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Infrastructure.Data;
using SistemaControleLeitura.Infrastructure.Repositories;

namespace SistemaControleLeitura.Tests.Infrastructure
{
    public class UsuarioRepositoryTests : IDisposable
    {

        private readonly SqliteConnection _connection;
        private readonly AppDbContext _context;
        private readonly UsuarioRepository _repository;

        public UsuarioRepositoryTests() {

            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _repository = new UsuarioRepository(_context);
        }

        public void Dispose() {
            _context.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task CadastrarUsuarioAsync_QuandoUsuarioValido_DevePersistirUsuario() {

            var usuario = await CriarUsuarioValidoAsync();

            var usuarioSalvo = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == "maria@email.com");

            Assert.NotNull(usuarioSalvo);
            Assert.Equal(usuario.Nome, usuarioSalvo.Nome);
            Assert.Equal(usuario.Email, usuarioSalvo.Email);
        }

        [Fact]
        public async Task CadastrarUsuarioAsync_QuandoUsuarioJaExiste_DeveImpedirDuplicidade() {

            var usuario1 = await CriarUsuarioValidoAsync();

            var usuario2 = new Usuario(
                "Ana Maria Silva",
                "maria@email.com",
                "hash456"
                );

            var excecao = await Assert.ThrowsAsync<DbUpdateException>(
                () => _repository.CadastrarUsuarioAsync(usuario2)
                );

            var quantidadeUsuarios = await _context.Usuarios.CountAsync();

            Assert.Equal(1, quantidadeUsuarios);
        }

        [Fact]
        public async Task ObterUsuarioPorIdAsync_QuandoUsuarioExiste_DeveRetornarUsuario() {

            var usuario = await CriarUsuarioValidoAsync();

            var resultado = await _repository
                .ObterUsuarioPorIdAsync(usuario.IdUsuario);

            Assert.NotNull(resultado);
            Assert.Equal(usuario.Nome, resultado.Nome);
            Assert.Equal(usuario.Email, resultado.Email);
        }

        [Fact]
        public async Task ObterUsuarioPorIdAsync_QuandoUsuarioNaoExiste_DeveRetornarNull() {

            var idInexistente = Guid.NewGuid();

            var resultado = await _repository.ObterUsuarioPorIdAsync(idInexistente);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ObterUsuarioPorEmailAsync_QuandoUsuarioExiste_DeveRetornarUsuario() {

            var usuario = await CriarUsuarioValidoAsync();

            var resultado = await _repository
                .ObterUsuarioPorEmailAsync(usuario.Email);

            Assert.NotNull(resultado);
            Assert.Equal(usuario.Nome, resultado.Nome);
            Assert.Equal(usuario.Email, resultado.Email);
        }

        [Fact]
        public async Task ObterUsuarioPorEmailAsync_QuandoUsuarioNaoExiste_DeveRetornarNull() {

            var emailInexistente = "joao@email.com";

            var resultado = await _repository.ObterUsuarioPorEmailAsync(emailInexistente);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ExisteEmailAsync_QuandoEmailExiste_DeveRetornarTrue() {

            var usuario = await CriarUsuarioValidoAsync();

            var resultado = await _repository
                .ExisteEmailAsync(usuario.Email);

            Assert.True(resultado);
        }

        [Fact]
        public async Task ExisteEmailAsync_QuandoEmailNaoExiste_DeveRetornarFalse() {

            var emailInexistente = "joao@email.com";

            var resultado = await _repository
                .ExisteEmailAsync(emailInexistente);

            Assert.False(resultado);
        }

        [Fact]
        public async Task ObterUsuariosAsync_QuandoExistemUsuarios_DeveRetornarTodosUsuarios() {

            var usuario1 = new Usuario(
                "João Souza",
                "joao@email.com",
                "hash123"
                );

            await _repository.CadastrarUsuarioAsync(usuario1);

            var usuario2 = new Usuario(
                "Ana Maria Silva",
                "maria@email.com",
                "hash456"
                );

            await _repository.CadastrarUsuarioAsync(usuario2);

            var resultado = await _repository
                .ObterUsuariosAsync();

            var usuarios = resultado.ToList();

            Assert.Equal(2, usuarios.Count);
            Assert.Contains(usuarios, u => u.Email == "maria@email.com");
            Assert.Contains(usuarios, u => u.Email == "joao@email.com");
        }

        [Fact]
        public async Task ObterUsuariosAsync_QuandoNaoExistemUsuarios_DeveRetornarListaVazia() {

            var resultado = await _repository
                .ObterUsuariosAsync();


            Assert.Empty(resultado);
        }

        [Fact]
        public async Task AtualizarUsuarioAsync_QuandoUsuarioExiste_DeveAtualizarUsuario() {

            var usuario = await CriarUsuarioValidoAsync();

            usuario.AlterarNome("Maria Oliveira");

            await _repository.AtualizarUsuarioAsync(usuario);

            _context.ChangeTracker.Clear();

            var resultado = await _repository
                .ObterUsuarioPorIdAsync(usuario.IdUsuario);

            Assert.NotNull(resultado);
            Assert.Equal("Maria Oliveira", resultado.Nome);
        }

        [Fact]
        public async Task AtualizarUsuarioAsync_QuandoUsuarioNaoExiste_NaoDeveAlterarRegistros() {

            var usuarioInexistente = new Usuario(
                "Maria Silva",
                "maria@email.com",
                "hash123"
                );

            var excecao = await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => _repository.AtualizarUsuarioAsync(usuarioInexistente)
                );

            var quantidadeUsuarios = await _context.Usuarios.CountAsync();

            Assert.Equal(0, quantidadeUsuarios);
        }

        [Fact]
        public async Task ExcluirUsuarioAsync_QuandoUsuarioExiste_DeveExcluirUsuario() {

            var usuario = await CriarUsuarioValidoAsync();

            await _repository.ExcluirUsuarioAsync(usuario.IdUsuario);

            var quantidadeUsuarios = await _context.Usuarios.CountAsync();

            Assert.Equal(0, quantidadeUsuarios);
        }

        [Fact]
        public async Task ExcluirUsuarioAsync_QuandoUsuarioNaoExiste_NaoDeveLancarExcecao() {

            var usuarioInexistente = new Usuario(
                "Maria Silva",
                "maria@email.com",
                "hash123"
                );

            var excecao = await Record.ExceptionAsync(
                () => _repository.ExcluirUsuarioAsync(usuarioInexistente.IdUsuario)
                );

            var quantidadeUsuarios = await _context.Usuarios.CountAsync();

            Assert.Null(excecao);
            Assert.Equal(0, quantidadeUsuarios);
        }

        private async Task<Usuario> CriarUsuarioValidoAsync() {

            var usuario = new Usuario(
                "Maria Silva",
                "maria@email.com",
                "hash123"
                );

            await _repository.CadastrarUsuarioAsync(usuario);

            return usuario;
        }
    }
}
