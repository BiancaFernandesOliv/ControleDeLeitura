using Moq;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Tests.Application {
    public class LivroServiceTests {

        private readonly Mock<ILivroRepository> _livroRepositoryMock;
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
        private readonly LivroService _livroService;

        public LivroServiceTests() {
            _livroRepositoryMock = new Mock<ILivroRepository>();
            _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            _livroService = new LivroService(_livroRepositoryMock.Object, _usuarioRepositoryMock.Object);
        }

        [Fact]
        public async Task CadastrarLivroAsync_QuandoLivroValido_DeveCadastrarLivro() {

            var usuario = CriarUsuarioValido();

            _usuarioRepositoryMock
                .Setup(u => u.ObterUsuarioPorIdAsync(usuario.IdUsuario))
                .ReturnsAsync(usuario);

            var dto = new LivroCadastroDto {
                Titulo = "A Hora da Estrela",
                Autor = "Clarice Lispector",
                NumeroPaginas = 88
            };

            var resultado = await _livroService.CadastrarLivroAsync(usuario.IdUsuario, dto);

            Assert.NotNull(resultado);
            Assert.Equal(usuario.IdUsuario, resultado.IdUsuario);
            Assert.Equal(dto.Titulo, resultado.Titulo);
            Assert.Equal(dto.Autor, resultado.Autor);
            Assert.Equal(dto.NumeroPaginas, resultado.NumeroPaginas);

            _usuarioRepositoryMock.Verify(r => r.ObterUsuarioPorIdAsync(
                usuario.IdUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );

            _livroRepositoryMock.Verify(r => r.CadastrarLivroAsync(
                    It.IsAny<Livro>()),
                Times.Once
                );
        }

        [Fact]
        public async Task CadastrarLivroAsync_QuandoUsuarioNaoExiste_DeveLancarExcecao() {

            var idUsuarioInexistente = Guid.NewGuid();

            var dto = new LivroCadastroDto {
                Titulo = "A Hora da Estrela",
                Autor = "Clarice Lispector",
                NumeroPaginas = 88
            };

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _livroService.CadastrarLivroAsync(idUsuarioInexistente, dto)
                );

            Assert.Equal("Usuário não encontrado.", excecao.Message);

            _livroRepositoryMock.Verify(
                r => r.CadastrarLivroAsync(It.IsAny<Livro>()),
                Times.Never
                );
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoLivroValido_DeveAtualizarLivro() {

            var usuario = CriarUsuarioValido();

            var idUsuario = usuario.IdUsuario;

            var livro = new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                 88
            );

            var idLivro = livro.IdLivro;

            _livroRepositoryMock
               .Setup(r => r.ObterLivroPorIdAsync(idLivro, idUsuario))
               .ReturnsAsync(livro);

            var dto = new LivroAtualizacaoDto {
                Titulo = "Água Viva",
                Autor = "Clarice L",
                NumeroPaginas = 96,
            };

            var resultado = await _livroService.AtualizarLivroAsync(idLivro, idUsuario, dto);

            Assert.NotNull(resultado);
            Assert.Equal(dto.Titulo, resultado.Titulo);
            Assert.Equal(dto.Autor, resultado.Autor);
            Assert.Equal(dto.NumeroPaginas, resultado.NumeroPaginas);

            _livroRepositoryMock.Verify(r => r.ObterLivroPorIdAsync(
                idLivro,
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );

            _livroRepositoryMock.Verify(r => r.AtualizarLivroAsync(
                livro,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoLivroNaoExiste_DeveLancarExcecao() {

            var idUsuario = Guid.NewGuid();

            var idLivroInexistente = Guid.NewGuid();

            var dto = new LivroAtualizacaoDto {
                Titulo = "A Hora da Estrela",
                Autor = "Clarice Lispector",
                NumeroPaginas = 88
            };

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _livroService.AtualizarLivroAsync(idLivroInexistente, idUsuario, dto)
                );

            Assert.Equal("Livro não encontrado.", excecao.Message);

            _livroRepositoryMock.Verify(r => r.AtualizarLivroAsync(
                It.IsAny<Livro>(),
                It.IsAny<CancellationToken>()),
                Times.Never
                );
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoNenhumCampoInformado_DeveLancarExcecao() {

            var dto = new LivroAtualizacaoDto {

            };

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _livroService.AtualizarLivroAsync(Guid.NewGuid(), Guid.NewGuid(), dto)
                );

            Assert.Equal("Informe pelo menos um campo para atualizar.", excecao.Message);

            _livroRepositoryMock.Verify(r => r.AtualizarLivroAsync(
                It.IsAny<Livro>(),
                It.IsAny<CancellationToken>()),
                Times.Never
                );
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoApenasUmCampoInformado_DeveAtualizarSomenteEsseCampo() {

            var usuario = CriarUsuarioValido();

            var idUsuario = usuario.IdUsuario;

            var livro = new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                 88
            );

            var idLivro = livro.IdLivro;

            _livroRepositoryMock
               .Setup(r => r.ObterLivroPorIdAsync(idLivro, idUsuario))
               .ReturnsAsync(livro);

            var dto = new LivroAtualizacaoDto {
                Titulo = "Água Viva",
            };

            var resultado = await _livroService.AtualizarLivroAsync(idLivro, idUsuario, dto);

            Assert.NotNull(resultado);
            Assert.Equal(dto.Titulo, resultado.Titulo);
            Assert.Equal("Clarice Lispector", livro.Autor);
            Assert.Equal(88, livro.NumeroPaginas);
            Assert.Equal(idLivro, resultado.IdLivro);
            Assert.Equal(idUsuario, resultado.IdUsuario);

            _livroRepositoryMock.Verify(r => r.ObterLivroPorIdAsync(
                idLivro,
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );

            _livroRepositoryMock.Verify(r => r.AtualizarLivroAsync(
                livro,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ExcluirLivroAsync_QuandoLivroExiste_DeveExcluirLivro() {

            var usuario = CriarUsuarioValido();

            var idUsuario = usuario.IdUsuario;

            var livro = new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                 88
            );

            var idLivro = livro.IdLivro;

            _livroRepositoryMock
               .Setup(r => r.ObterLivroPorIdAsync(idLivro, idUsuario))
               .ReturnsAsync(livro);

            await _livroService.ExcluirLivroAsync(idLivro, idUsuario);

            _livroRepositoryMock.Verify(r => r.ExcluirLivroAsync(
                livro,
                It.IsAny<CancellationToken>()),
                Times.Once
                );

            _livroRepositoryMock.Verify(r => r.ObterLivroPorIdAsync(
                idLivro,
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ExcluirLivroAsync_QuandoLivroNaoExiste_DeveLancarExcecao() {

            var idUsuario = Guid.NewGuid();

            var idLivroInexistente = Guid.NewGuid();

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _livroService.ExcluirLivroAsync(idLivroInexistente, idUsuario)
                );

            Assert.Equal("Livro não encontrado.", excecao.Message);

            _livroRepositoryMock.Verify(r => r.ExcluirLivroAsync(
                It.IsAny<Livro>(),
                It.IsAny<CancellationToken>()),
                Times.Never
                );
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoLivroExiste_DeveRetornarLivro() {

            var usuario = CriarUsuarioValido();

            var idUsuario = usuario.IdUsuario;

            var livro = new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                 88
            );

            var idLivro = livro.IdLivro;

            _livroRepositoryMock.Setup(r => r.ObterLivroPorIdAsync(idLivro, idUsuario))
                .ReturnsAsync(livro);

            var resultado = await _livroService.ObterLivroPorIdAsync(idLivro, idUsuario);

            Assert.NotNull(resultado);
            Assert.Equal(livro.Titulo, resultado.Titulo);
            Assert.Equal(livro.Autor, resultado.Autor);
            Assert.Equal(livro.NumeroPaginas, resultado.NumeroPaginas);
            Assert.Equal(idLivro, resultado.IdLivro);
            Assert.Equal(idUsuario, resultado.IdUsuario);

            _livroRepositoryMock.Verify(r => r.ObterLivroPorIdAsync(
                idLivro,
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoLivroNaoExiste_DeveRetornarNull() {

            var idUsuario = Guid.NewGuid();

            var idLivroInexistente = Guid.NewGuid();

            var resultado = await _livroService.ObterLivroPorIdAsync(idLivroInexistente, idUsuario);

            Assert.Null(resultado);

            _livroRepositoryMock.Verify(r => r.ObterLivroPorIdAsync(
                idLivroInexistente,
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ObterLivrosAsync_QuandoExistemLivros_DeveRetornarListaDeLivros() {

            var usuario = CriarUsuarioValido();

            var idUsuario = usuario.IdUsuario;

            var livro1 = new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                88
            );

            var livro2 = new Livro(
                usuario,
                "Água Viva",
                "Clarice Lispector",
                96
            );

            _livroRepositoryMock.Setup(r => r.ObterLivrosAsync(idUsuario))
                .ReturnsAsync(new List<Livro> {
                    livro1,
                    livro2
                });

            var resultado = await _livroService.ObterLivrosAsync(idUsuario);

            Assert.Equal(2, resultado.Count());
            Assert.Contains(livro1, resultado);
            Assert.Contains(livro2, resultado);

            _livroRepositoryMock.Verify(r => r.ObterLivrosAsync(
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task ObterLivrosAsync_QuandoUsuarioNaoPossuiLivros_DeveRetornarListaVazia() {

            var usuario = CriarUsuarioValido();

            var idUsuario = usuario.IdUsuario;

            _livroRepositoryMock.Setup(r => r.ObterLivrosAsync(idUsuario))
                .ReturnsAsync(new List<Livro>());

            var resultado = await _livroService.ObterLivrosAsync(idUsuario);

            Assert.Empty(resultado);

            _livroRepositoryMock.Verify(r => r.ObterLivrosAsync(
                idUsuario,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }


        private Usuario CriarUsuarioValido() {

            return new Usuario(
                "Maria",
                "maria@email.com",
                "Senha123!"
            );
        }
    }
}
