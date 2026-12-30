
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.API.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.DTOs.GoogleBooks;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using System.Security.Claims;

namespace SistemaControleLeitura.Tests.API {
    public class LivroControllerTests {

        private readonly Mock<ILivroService> _serviceMock;
        private readonly Mock<IGoogleBooksService> _booksServiceMock;
        private readonly LivroController _controller;
        private readonly Guid _idUsuario;

        public LivroControllerTests() {
            _serviceMock = new Mock<ILivroService>();
            _booksServiceMock = new Mock<IGoogleBooksService>();
            _controller = new LivroController(
                _serviceMock.Object,
                _booksServiceMock.Object
                );

            _idUsuario = Guid.NewGuid();

            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, _idUsuario.ToString())
            };

            var identity = new ClaimsIdentity(claims, "Test");
            var user = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext {
                HttpContext = new DefaultHttpContext {
                    User = user
                }
            };
        }

        [Fact]
        public async Task CadastrarLivroAsync_QuandoLivroValido_DeveRetornarCreated() {

            var livro = CriarLivroValido();

            var dto = new LivroCadastroDto {
                Titulo = livro.Titulo,
                Autor = livro.Autor,
                NumeroPaginas = livro.NumeroPaginas
            };

            _serviceMock
                .Setup(s => s.CadastrarLivroAsync(_idUsuario, dto))
                .ReturnsAsync(livro);

            var resultado = await _controller.CadastrarLivroAsync(dto);

            var resposta = Assert.IsType<ObjectResult>(resultado);
            Assert.Equal(201, resposta.StatusCode);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.True(respostaPadrao.Sucesso);
            Assert.Equal("Livro cadastrado com sucesso.", respostaPadrao.Mensagem);

            var dados = Assert.IsType<LivroRespostaDto>(respostaPadrao.Dados);
            Assert.Equal(livro.IdLivro, dados.IdLivro);
            Assert.Equal(livro.Titulo, dados.Titulo);
            Assert.Equal(livro.Autor, dados.Autor);
            Assert.Equal(livro.NumeroPaginas, dados.NumeroPaginas);

            _serviceMock.Verify(
                s => s.CadastrarLivroAsync(_idUsuario, dto),
                Times.Once
            );
        }

        [Fact]
        public async Task CadastrarLivroAsync_QuandoOcorreArgumentException_DeveRetornarBadRequest() {

            var dto = new LivroCadastroDto {
                Titulo = "A Hora da Estrela",
                Autor = "Clarice Lispector",
                NumeroPaginas = 88
            };

            _serviceMock
                .Setup(s => s.CadastrarLivroAsync(_idUsuario, dto))
                .ThrowsAsync(new ArgumentException("Usuário não encontrado."));

            var resultado = await _controller.CadastrarLivroAsync(dto);

            var resposta = Assert.IsType<BadRequestObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.False(respostaPadrao.Sucesso);
            Assert.Equal("Usuário não encontrado.", respostaPadrao.Mensagem);
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoLivroValido_DeveRetornarOk() {

            var livro = CriarLivroValido();
            var idLivro = livro.IdLivro;

            var dto = new LivroAtualizacaoDto {
                Titulo = "Água Viva",
                Autor = "Clarice Lispector",
                NumeroPaginas = 96
            };

            _serviceMock
                .Setup(s => s.AtualizarLivroAsync(idLivro, _idUsuario, dto))
                .ReturnsAsync(livro);

            var resultado = await _controller.AtualizarLivroAsync(idLivro, dto);

            var resposta = Assert.IsType<OkObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.True(respostaPadrao.Sucesso);
            Assert.Equal("Livro atualizado com sucesso.", respostaPadrao.Mensagem);

            var dados = Assert.IsType<LivroRespostaDto>(respostaPadrao.Dados);
            Assert.Equal(livro.IdLivro, dados.IdLivro);

            _serviceMock.Verify(
                s => s.AtualizarLivroAsync(idLivro, _idUsuario, dto),
                Times.Once
            );
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoLivroNaoExiste_DeveRetornarNotFound() {

            var idLivroInexistente = Guid.NewGuid();

            var dto = new LivroAtualizacaoDto {
                Titulo = "Água Viva"
            };

            _serviceMock
                .Setup(s => s.AtualizarLivroAsync(idLivroInexistente, _idUsuario, dto))
                .ThrowsAsync(new ArgumentException("Livro não encontrado."));

            var resultado = await _controller.AtualizarLivroAsync(idLivroInexistente, dto);

            var resposta = Assert.IsType<NotFoundObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.False(respostaPadrao.Sucesso);
            Assert.Equal("Livro não encontrado.", respostaPadrao.Mensagem);
        }

        [Fact]
        public async Task AtualizarLivroAsync_QuandoNenhumCampoInformado_DeveRetornarBadRequest() {

            var idLivro = Guid.NewGuid();
            var dto = new LivroAtualizacaoDto();

            _serviceMock
                .Setup(s => s.AtualizarLivroAsync(idLivro, _idUsuario, dto))
                .ThrowsAsync(new ArgumentException("Informe pelo menos um campo para atualizar."));

            var resultado = await _controller.AtualizarLivroAsync(idLivro, dto);

            var resposta = Assert.IsType<BadRequestObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.False(respostaPadrao.Sucesso);
            Assert.Equal("Informe pelo menos um campo para atualizar.", respostaPadrao.Mensagem);
        }

        [Fact]
        public async Task ExcluirLivroAsync_QuandoLivroExiste_DeveRetornarOk() {

            var livro = CriarLivroValido();
            var idLivro = livro.IdLivro;

            _serviceMock
                .Setup(s => s.ExcluirLivroAsync(idLivro, _idUsuario))
                .Returns(Task.CompletedTask);

            var resultado = await _controller.ExcluirLivroAsync(idLivro);

            var resposta = Assert.IsType<OkObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.True(respostaPadrao.Sucesso);
            Assert.Equal("Livro excluído com sucesso.", respostaPadrao.Mensagem);

            _serviceMock.Verify(
                s => s.ExcluirLivroAsync(idLivro, _idUsuario),
                Times.Once
            );
        }

        [Fact]
        public async Task ExcluirLivroAsync_QuandoLivroNaoExiste_DeveRetornarNotFound() {

            var idLivroInexistente = Guid.NewGuid();

            _serviceMock
                .Setup(s => s.ExcluirLivroAsync(idLivroInexistente, _idUsuario))
                .ThrowsAsync(new ArgumentException("Livro não encontrado."));

            var resultado = await _controller.ExcluirLivroAsync(idLivroInexistente);

            var resposta = Assert.IsType<NotFoundObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.False(respostaPadrao.Sucesso);
            Assert.Equal("Livro não encontrado.", respostaPadrao.Mensagem);
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoLivroExiste_DeveRetornarOk() {

            var livro = CriarLivroValido();
            var idLivro = livro.IdLivro;

            _serviceMock
                .Setup(s => s.ObterLivroPorIdAsync(idLivro, _idUsuario))
                .ReturnsAsync(livro);

            var resultado = await _controller.ObterLivroPorIdAsync(idLivro);

            var resposta = Assert.IsType<OkObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.True(respostaPadrao.Sucesso);
            Assert.Equal("Livro encontrado.", respostaPadrao.Mensagem);

            var dados = Assert.IsType<LivroRespostaDto>(respostaPadrao.Dados);
            Assert.Equal(livro.IdLivro, dados.IdLivro);
            Assert.Equal(livro.Titulo, dados.Titulo);
            Assert.Equal(livro.Autor, dados.Autor);
            Assert.Equal(livro.NumeroPaginas, dados.NumeroPaginas);

            _serviceMock.Verify(
                s => s.ObterLivroPorIdAsync(idLivro, _idUsuario),
                Times.Once
            );
        }

        [Fact]
        public async Task ObterLivroPorIdAsync_QuandoLivroNaoExiste_DeveRetornarNotFound() {

            var idLivroInexistente = Guid.NewGuid();

            _serviceMock
                .Setup(s => s.ObterLivroPorIdAsync(idLivroInexistente, _idUsuario))
                .ReturnsAsync((Livro?)null);

            var resultado = await _controller.ObterLivroPorIdAsync(idLivroInexistente);

            var resposta = Assert.IsType<NotFoundObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.False(respostaPadrao.Sucesso);
            Assert.Equal("Livro não encontrado.", respostaPadrao.Mensagem);
        }

        [Fact]
        public async Task ObterLivrosAsync_QuandoExistemLivros_DeveRetornarListaDeLivros() {

            var livro1 = CriarLivroValido();

            var usuario = CriarUsuarioValido();

            var livro2 = new Livro(
                usuario,
                "Água Viva",
                "Clarice Lispector",
                96
            );

            var livros = new List<Livro> {
                livro1,
                livro2
            };

            _serviceMock
                .Setup(s => s.ObterLivrosAsync(_idUsuario))
                .ReturnsAsync(livros);

            var resultado = await _controller.ObterLivrosAsync();

            var resposta = Assert.IsType<OkObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.True(respostaPadrao.Sucesso);
            Assert.Equal("Livros encontrados.", respostaPadrao.Mensagem);

            var dados = Assert.IsAssignableFrom<IEnumerable<LivroRespostaDto>>(respostaPadrao.Dados);
            Assert.Equal(2, dados.Count());

            _serviceMock.Verify(
                s => s.ObterLivrosAsync(_idUsuario),
                Times.Once
            );
        }

        [Fact]
        public async Task ObterLivrosAsync_QuandoUsuarioNaoPossuiLivros_DeveRetornarListaVazia() {

            _serviceMock
                .Setup(s => s.ObterLivrosAsync(_idUsuario))
                .ReturnsAsync(new List<Livro>());

            var resultado = await _controller.ObterLivrosAsync();

            var resposta = Assert.IsType<OkObjectResult>(resultado);

            var respostaPadrao = Assert.IsType<RespostaPadraoDto>(resposta.Value);
            Assert.True(respostaPadrao.Sucesso);
            Assert.Equal("Nenhum livro cadastrado.", respostaPadrao.Mensagem);

            var dados = Assert.IsAssignableFrom<IEnumerable<LivroRespostaDto>>(respostaPadrao.Dados);
            Assert.Empty(dados);
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoExistemResultados_DeveRetornarLivros() {

            var resultado = new GoogleBooksRespostaDto {
                TotalItens = 1,
                Itens = new List<GoogleBooksItemDto>
                {
                new GoogleBooksItemDto {

                Id = "abc123",
                Detalhes = new GoogleBooksVolumeInfoDto {

                    Titulo = "A Hora da Estrela",
                    Autores = new List<string> { "Clarice Lispector" },
                    Editora = "Rocco",
                    DataPublicacao = "1998",
                    NumeroPaginas = 87,
                    Capa = new GoogleBooksImageLinksDto {

                        Thumbnail = "https://exemplo.com/capa.jpg"
                        }
                    }
                }
            }
        };

            _booksServiceMock
            .Setup(s => s.BuscarLivrosAsync("A Hora da Estrela"))
            .ReturnsAsync(resultado);

            var response = await _controller.BuscarLivrosAsync("A Hora da Estrela");


            var okResult = Assert.IsType<OkObjectResult>(response);
            var resposta = Assert.IsType<RespostaPadraoDto>(okResult.Value);

            Assert.True(resposta.Sucesso);
            Assert.Equal("Pesquisa realizada com sucesso.", resposta.Mensagem);

            var dados = Assert.IsType<GoogleBooksRespostaDto>(resposta.Dados);

            Assert.Equal(1, dados.TotalItens);
            Assert.Single(dados.Itens!);
            Assert.Equal("A Hora da Estrela", dados.Itens![0].Detalhes!.Titulo);

            _booksServiceMock.Verify(
            s => s.BuscarLivrosAsync("A Hora da Estrela"),
            Times.Once
            );
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoNaoExistemResultados_DeveRetornarListaVazia() {
            
            var resultado = new GoogleBooksRespostaDto {
                TotalItens = 0,
                Itens = new List<GoogleBooksItemDto>()
            };

            _booksServiceMock
                .Setup(s => s.BuscarLivrosAsync("Livro inexistente"))
                .ReturnsAsync(resultado);

            var response = await _controller.BuscarLivrosAsync("Livro inexistente");

            var okResult = Assert.IsType<OkObjectResult>(response);
            var resposta = Assert.IsType<RespostaPadraoDto>(okResult.Value);

            Assert.True(resposta.Sucesso);
            Assert.Equal("Nenhum livro encontrado.", resposta.Mensagem);

            var dados = Assert.IsType<GoogleBooksRespostaDto>(resposta.Dados);

            Assert.Equal(0, dados.TotalItens);
            Assert.Empty(dados.Itens!);
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoTituloVazio_DeveRetornarBadRequest() {

            _booksServiceMock
                .Setup(s => s.BuscarLivrosAsync(""))
                .ThrowsAsync(new ArgumentException("O título da pesquisa é obrigatório."));

            var response = await _controller.BuscarLivrosAsync("");

            var badRequest = Assert.IsType<BadRequestObjectResult>(response);
            var resposta = Assert.IsType<RespostaPadraoDto>(badRequest.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("O título da pesquisa é obrigatório.", resposta.Mensagem);
        }

        private Livro CriarLivroValido() {

            var usuario = CriarUsuarioValido();

            return new Livro(
                usuario,
                "A Hora da Estrela",
                "Clarice Lispector",
                88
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
