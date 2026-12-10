using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.API.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Tests.API {
    public class UsuarioControllerTests {

        private readonly Mock<IUsuarioService> _serviceMock;
        private readonly UsuarioController _controller;

        public UsuarioControllerTests() {
            _serviceMock = new Mock<IUsuarioService>();
            _controller = new UsuarioController(_serviceMock.Object);
        }

        [Fact]
        public async Task CadastrarUsuarioAsync_QuandoDadosValidos_DeveRetornarCreated() {

            var dto = new UsuarioCadastroDto {
                Nome = "Maria",
                Email = "maria@email.com",
                Senha = "senha123"
            };

            var usuarioCriado = new Usuario(
                dto.Nome,
                dto.Email,
                "hash123"
                );

            _serviceMock
                .Setup(s => s.CadastrarUsuarioAsync(dto))
                .ReturnsAsync(usuarioCriado);

            var resultado = await _controller.CadastrarUsuarioAsync(dto);

            var createdResult = Assert.IsType<ObjectResult>(resultado);
            Assert.Equal(201, createdResult.StatusCode);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                createdResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Usuário cadastrado com sucesso.", resposta.Mensagem);
            Assert.NotNull(resposta.Dados);

            var dadosUsuario = Assert.IsType<UsuarioRespostaDto>(resposta.Dados);

            Assert.Equal(usuarioCriado.IdUsuario, dadosUsuario.Id);
            Assert.Equal(usuarioCriado.Nome, dadosUsuario.Nome);
            Assert.Equal(usuarioCriado.Email, dadosUsuario.Email);

            _serviceMock.Verify(
                s => s.CadastrarUsuarioAsync(dto),
                Times.Once
            );
        }

        [Fact]
        public async Task CadastrarUsuarioAsync_QuandoEmailJaCadastrado_DeveRetornarConflict() {

            var dto = new UsuarioCadastroDto {
                Nome = "Maria",
                Email = "maria@email.com",
                Senha = "senha123"
            };

            _serviceMock
                .Setup(s => s.CadastrarUsuarioAsync(dto))
                .ThrowsAsync(new ArgumentException("E-mail já cadastrado."));

            var resultado = await _controller.CadastrarUsuarioAsync(dto);

            var conflictResult = Assert.IsType<ConflictObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(conflictResult.Value);

            Assert.False(resposta.Sucesso);

            Assert.Equal("E-mail já cadastrado.", resposta.Mensagem);

            _serviceMock.Verify(s => s.CadastrarUsuarioAsync(dto),
                Times.Once
                );
        }

        [Fact]
        public async Task CadastrarUsuarioAsync_QuandoDadosInvalidos_DeveRetornarBadRequest() {

            var dto = new UsuarioCadastroDto {
                Nome = "",
                Email = "maria@email.com",
                Senha = "senha123"
            };

            _serviceMock
                .Setup(s => s.CadastrarUsuarioAsync(dto))
                .ThrowsAsync(new ArgumentException("Nome informado é inválido."));

            var resultado = await _controller.CadastrarUsuarioAsync(dto);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(badRequestResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Nome informado é inválido.", resposta.Mensagem);

            _serviceMock.Verify(s => s.CadastrarUsuarioAsync(dto),
                Times.Once
                );
        }

        [Fact]
        public async Task AtualizarUsuarioAsync_QuandoDadosValidos_DeveRetornarOk() {

            var usuario = new Usuario(
                "Maria",
                "maria@email.com",
                "senha123"
                );

            var atualizacaoDto = new UsuarioAtualizacaoDto {
                Nome = "Maria Silva",
            };

            usuario.AlterarNome(atualizacaoDto.Nome!);

            _serviceMock
                .Setup(s => s.AtualizarUsuarioAsync(usuario.IdUsuario, atualizacaoDto))
                .ReturnsAsync(usuario);

            var resultado = await _controller.AtualizarUsuarioAsync(usuario.IdUsuario, atualizacaoDto);

            var okResult = Assert.IsType<OkObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                okResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Usuário atualizado com sucesso.", resposta.Mensagem);
            Assert.NotNull(resposta.Dados);

            var dadosUsuario = Assert.IsType<UsuarioRespostaDto>(resposta.Dados);

            Assert.Equal(usuario.IdUsuario, dadosUsuario.Id);
            Assert.Equal(usuario.Nome, dadosUsuario.Nome);
            Assert.Equal(usuario.Email, dadosUsuario.Email);

            _serviceMock.Verify(
                s => s.AtualizarUsuarioAsync(usuario.IdUsuario, atualizacaoDto),
                Times.Once
            );
        }

        [Fact]
        public async Task AtualizarUsuarioAsync_QuandoUsuarioNaoExiste_DeveRetornarNotFound() {

            var atualizacaoDto = new UsuarioAtualizacaoDto {
                Nome = "Maria Silva",
            };

            var idUsuario = Guid.NewGuid();

            _serviceMock
                .Setup(s => s.AtualizarUsuarioAsync(idUsuario, atualizacaoDto))
                .ThrowsAsync(new ArgumentException("Usuário não encontrado."));

            var resultado = await _controller.AtualizarUsuarioAsync(idUsuario, atualizacaoDto);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(notFoundResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Usuário não encontrado.", resposta.Mensagem);

            _serviceMock.Verify(s => s.AtualizarUsuarioAsync(idUsuario, atualizacaoDto),
                Times.Once
                );
        }

        [Fact]
        public async Task AtualizarUsuarioAsync_QuandoEmailJaCadastrado_DeveRetornarConflict() {

            var usuario1 = new Usuario(
                "Maria",
                "maria@email.com",
                "hash1234"
                );

            var usuario2 = new Usuario(
                "Maria Silva",
                "maria.silva@email.com",
                "hash1234"
                );

            var atualizacaoDto = new UsuarioAtualizacaoDto {
                Email = "maria@email.com",
            };

            _serviceMock
                .Setup(s => s.AtualizarUsuarioAsync(usuario2.IdUsuario, atualizacaoDto))
                .ThrowsAsync(new ArgumentException("E-mail já cadastrado."));

            var resultado = await _controller.AtualizarUsuarioAsync(usuario2.IdUsuario, atualizacaoDto);

            var conflictResult = Assert.IsType<ConflictObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(conflictResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("E-mail já cadastrado.", resposta.Mensagem);

            _serviceMock.Verify(s => s.AtualizarUsuarioAsync(usuario2.IdUsuario, atualizacaoDto),
                Times.Once
                );
        }

        [Fact]
        public async Task AtualizarUsuarioAsync_QuandoNenhumCampoInformado_DeveRetornarBadRequest() {

            var idUsuario = Guid.NewGuid();

            var atualizacaoDto = new UsuarioAtualizacaoDto {

            };

            _serviceMock
                .Setup(s => s.AtualizarUsuarioAsync(idUsuario, atualizacaoDto))
                .ThrowsAsync(new ArgumentException("Informe pelo menos um campo para atualizar."));

            var resultado = await _controller.AtualizarUsuarioAsync(idUsuario, atualizacaoDto);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(badRequestResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Informe pelo menos um campo para atualizar.", resposta.Mensagem);

            _serviceMock.Verify(s => s.AtualizarUsuarioAsync(idUsuario, atualizacaoDto),
                Times.Once
                );
        }

        [Fact]
        public async Task ExcluirUsuarioAsync_QuandoUsuarioExiste_DeveRetornarOk() {

            var usuario = new Usuario(
                "Maria",
                "maria@email.com",
                "hash1234"
                );

            _serviceMock
                .Setup(s => s.ExcluirUsuarioAsync(usuario.IdUsuario))
                .Returns(Task.CompletedTask);

            var resultado = await _controller.ExcluirUsuarioAsync(usuario.IdUsuario);

            var okResult = Assert.IsType<OkObjectResult>(resultado);
            Assert.Equal(200, okResult.StatusCode);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                okResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Usuário excluído com sucesso.", resposta.Mensagem);
            Assert.Null(resposta.Dados);

            _serviceMock.Verify(
                s => s.ExcluirUsuarioAsync(usuario.IdUsuario),
                Times.Once
            );
        }

        [Fact]
        public async Task ExcluirUsuarioAsync_QuandoUsuarioNaoExiste_DeveRetornarNotFound() {

            var idUsuarioInexistente = Guid.NewGuid();

            _serviceMock
                .Setup(s => s.ExcluirUsuarioAsync(idUsuarioInexistente))
                .ThrowsAsync(new ArgumentException("Usuário não encontrado."));

            var resultado = await _controller.ExcluirUsuarioAsync(idUsuarioInexistente);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(notFoundResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Usuário não encontrado.", resposta.Mensagem);

            _serviceMock.Verify(s => s.ExcluirUsuarioAsync(idUsuarioInexistente),
                Times.Once
                );
        }

        [Fact]
        public async Task ExcluirUsuarioAsync_QuandoOcorreErroDeValidacao_DeveRetornarBadRequest() {

            var idUsuario = Guid.NewGuid();

            _serviceMock
                .Setup(s => s.ExcluirUsuarioAsync(idUsuario))
                .ThrowsAsync(new ArgumentException("Não foi possível excluir o usuário."));

            var resultado = await _controller.ExcluirUsuarioAsync(idUsuario);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(badRequestResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Não foi possível excluir o usuário.", resposta.Mensagem);

            _serviceMock.Verify(s => s.ExcluirUsuarioAsync(idUsuario),
                Times.Once
                );
        }

        [Fact]
        public async Task ObterUsuarioPorIdAsync_QuandoUsuarioExiste_DeveRetornarOk() {

            var usuario = new Usuario(
                "Maria",
                "maria@email.com",
                "hash1234"
                );

            _serviceMock
                .Setup(s => s.ObterUsuarioPorIdAsync(usuario.IdUsuario))
                .ReturnsAsync(usuario);

            var resultado = await _controller.ObterUsuarioPorIdAsync(usuario.IdUsuario);

            var okResult = Assert.IsType<OkObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                okResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Usuário encontrado.", resposta.Mensagem);
            Assert.NotNull(resposta.Dados);

            var dadosUsuario = Assert.IsType<UsuarioRespostaDto>(resposta.Dados);

            Assert.Equal(usuario.IdUsuario, dadosUsuario.Id);
            Assert.Equal(usuario.Nome, dadosUsuario.Nome);
            Assert.Equal(usuario.Email, dadosUsuario.Email);

            _serviceMock.Verify(
                s => s.ObterUsuarioPorIdAsync(usuario.IdUsuario),
                Times.Once
            );
        }

        [Fact]
        public async Task ObterUsuarioPorIdAsync_QuandoUsuarioNaoExiste_DeveRetornarNotFound() {

            var idUsuarioInexistente = Guid.NewGuid();

            _serviceMock
                .Setup(s => s.ObterUsuarioPorIdAsync(idUsuarioInexistente))
                .ReturnsAsync((Usuario?)null);

            var resultado = await _controller.ObterUsuarioPorIdAsync(idUsuarioInexistente);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(notFoundResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Usuário não encontrado.", resposta.Mensagem);

            _serviceMock.Verify(s => s.ObterUsuarioPorIdAsync(idUsuarioInexistente),
                Times.Once
                );
        }

        [Fact]
        public async Task ObterUsuarioPorEmailAsync_QuandoUsuarioExiste_DeveRetornarOk() {

            var usuario = new Usuario(
                "Maria",
                "maria@email.com",
                "hash1234"
                );

            _serviceMock
                .Setup(s => s.ObterUsuarioPorEmailAsync(usuario.Email))
                .ReturnsAsync(usuario);

            var resultado = await _controller.ObterUsuarioPorEmailAsync(usuario.Email);

            var okResult = Assert.IsType<OkObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                okResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Usuário encontrado.", resposta.Mensagem);
            Assert.NotNull(resposta.Dados);

            var dadosUsuario = Assert.IsType<UsuarioRespostaDto>(resposta.Dados);

            Assert.Equal(usuario.IdUsuario, dadosUsuario.Id);
            Assert.Equal(usuario.Nome, dadosUsuario.Nome);
            Assert.Equal(usuario.Email, dadosUsuario.Email);

            _serviceMock.Verify(
                s => s.ObterUsuarioPorEmailAsync(usuario.Email),
                Times.Once
            );
        }

        [Fact]
        public async Task ObterUsuarioPorEmailAsync_QuandoUsuarioNaoExiste_DeveRetornarNotFound() {

            var emailUsuarioInexistente = "maria@email.com";

            _serviceMock
                .Setup(s => s.ObterUsuarioPorEmailAsync(emailUsuarioInexistente))
                .ReturnsAsync((Usuario?)null);

            var resultado = await _controller.ObterUsuarioPorEmailAsync(emailUsuarioInexistente);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(notFoundResult.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Usuário não encontrado.", resposta.Mensagem);

            _serviceMock.Verify(s => s.ObterUsuarioPorEmailAsync(emailUsuarioInexistente),
                Times.Once
                );
        }

        [Fact]
        public async Task ObterUsuariosAsync_QuandoExistemUsuarios_DeveRetornarOk() {

            var usuarios = new List<Usuario> {
                new Usuario("Maria", "maria@gmail.com", "hashSenha123"),
                new Usuario("João", "joao@gmail.com", "hashSenha456")
            };

            _serviceMock
                .Setup(s => s.ObterUsuariosAsync())
                .ReturnsAsync(usuarios);

            var resultado = await _controller.ObterUsuariosAsync();

            var okResult = Assert.IsType<OkObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                okResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Usuários encontrados.", resposta.Mensagem);

            Assert.NotNull(resposta.Dados);

            var dadosUsuarios = Assert.IsAssignableFrom<IEnumerable<UsuarioRespostaDto>>(resposta.Dados);
            var listaUsuarios = dadosUsuarios.ToList();

            Assert.Equal(2, listaUsuarios.Count);

            Assert.Equal(usuarios[0].IdUsuario, listaUsuarios[0].Id);
            Assert.Equal(usuarios[0].Nome, listaUsuarios[0].Nome);
            Assert.Equal(usuarios[0].Email, listaUsuarios[0].Email);

            Assert.Equal(usuarios[1].IdUsuario, listaUsuarios[1].Id);
            Assert.Equal(usuarios[1].Nome, listaUsuarios[1].Nome);
            Assert.Equal(usuarios[1].Email, listaUsuarios[1].Email);

            _serviceMock.Verify(
                s => s.ObterUsuariosAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task ObterUsuariosAsync_QuandoNaoExistemUsuarios_DeveRetornarOkComListaVazia() {

            var usuarios = new List<Usuario>();

            _serviceMock
                .Setup(s => s.ObterUsuariosAsync())
                .ReturnsAsync(usuarios);

            var resultado = await _controller.ObterUsuariosAsync();

            var okResult = Assert.IsType<OkObjectResult>(resultado);

            var resposta = Assert.IsType<RespostaPadraoDto>(
                okResult.Value
            );

            Assert.True(resposta.Sucesso);
            Assert.Equal("Nenhum usuário cadastrado.", resposta.Mensagem);

            Assert.NotNull(resposta.Dados);

            var dadosUsuarios = Assert.IsAssignableFrom<IEnumerable<UsuarioRespostaDto>>(resposta.Dados);

            Assert.Empty(dadosUsuarios);

            _serviceMock.Verify(
                s => s.ObterUsuariosAsync(),
                Times.Once
            );
        }
    }
}
