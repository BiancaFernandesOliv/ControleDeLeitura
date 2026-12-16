using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using SistemaControleLeitura.Application.Configuracoes;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Tests.Application {
    public class AutenticacaoServiceTests {

        private readonly Mock<IUsuarioRepository> _repositoryMock;
        private readonly AutenticacaoService _autenticacaoService;
        private readonly ConfiguracaoToken _configuracaoToken;

        public AutenticacaoServiceTests() {

            _configuracaoToken = new ConfiguracaoToken {
                ChaveSecreta = "chave-teste-com-32-caracteres-ou-mais",
                Emissor = "ControleDeLeitura.API",
                Audiencia = "ControleDeLeitura.API",
                ExpiracaoEmMinutos = 60
            };

            _repositoryMock = new Mock<IUsuarioRepository>();
            _autenticacaoService = new AutenticacaoService(_repositoryMock.Object, _configuracaoToken);
        }

        [Fact]
        public async Task LoginAsync_QuandoUsuarioNaoExiste_DeveLancarUnauthorizedAccessException() {

            var dto = new LoginDto {
                Email = "maria@gmail.com",
                Senha = "senha12345"
            };

            _repositoryMock
                .Setup(u => u.ObterUsuarioPorEmailAsync(
                    dto.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Usuario?)null);

            var excecao = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _autenticacaoService.LoginAsync(dto)
                );

            Assert.Equal("E-mail ou senha inválidos.", excecao.Message);

            _repositoryMock.Verify(r => r.ObterUsuarioPorEmailAsync(
                dto.Email,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task LoginAsync_QuandoSenhaIncorreta_DeveLancarUnauthorizedAccessException() {

            var usuario = CriarUsuarioComSenhaValida();

            var dto = new LoginDto {
                Email = "maria@gmail.com",
                Senha = "senha12345"
            };

            _repositoryMock
                .Setup(u => u.ObterUsuarioPorEmailAsync(
                    dto.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(usuario);

            var excecao = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _autenticacaoService.LoginAsync(dto)
                );

            Assert.Equal("E-mail ou senha inválidos.", excecao.Message);

            _repositoryMock.Verify(r => r.ObterUsuarioPorEmailAsync(
                dto.Email,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task LoginAsync_QuandoCredenciaisValidas_DeveRetornarToken() {

            var usuario = CriarUsuarioComSenhaValida();

            var dto = new LoginDto {
                Email = "maria@gmail.com",
                Senha = "senhaOriginal123"
            };

            _repositoryMock
                .Setup(u => u.ObterUsuarioPorEmailAsync(
                    dto.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(usuario);

            var resultado = await _autenticacaoService.LoginAsync(dto);

            Assert.NotNull(resultado);
            Assert.NotEmpty(resultado.Token);

            _repositoryMock.Verify(r => r.ObterUsuarioPorEmailAsync(
                dto.Email,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task LoginAsync_QuandoEmailContemEspacosEMaiusculas_DeveRetornarToken() {

            var usuario = CriarUsuarioComSenhaValida();

            var dto = new LoginDto {
                Email = " MARIA@gmail.com ",
                Senha = "senhaOriginal123"
            };

            _repositoryMock
                .Setup(u => u.ObterUsuarioPorEmailAsync(
                    "maria@gmail.com",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(usuario);

            var resultado = await _autenticacaoService.LoginAsync(dto);

            Assert.NotNull(resultado);
            Assert.NotEmpty(resultado.Token);

            _repositoryMock.Verify(r => r.ObterUsuarioPorEmailAsync(
                "maria@gmail.com",
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        [Fact]
        public async Task LoginAsync_QuandoSenhaPrecisaRehash_DeveRetornarToken() {

            Usuario usuarioAuxiliar = new Usuario(
                "Maria",
                "maria@gmail.com",
                "senhaOriginal123"
                );

            var opcoes = new PasswordHasherOptions {
                CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2
            };

            var passwordHasher = new PasswordHasher<Usuario>(
                Options.Create(opcoes)
                );

            var senhaHash = passwordHasher.HashPassword(usuarioAuxiliar, "senhaOriginal123");

            Usuario usuario = new Usuario(
                "Maria",
                "maria@gmail.com",
                senhaHash
                );

            var dto = new LoginDto {
                Email = "maria@gmail.com",
                Senha = "senhaOriginal123"
            };

            _repositoryMock
                .Setup(u => u.ObterUsuarioPorEmailAsync(
                    dto.Email,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(usuario);

            var resultado = await _autenticacaoService.LoginAsync(dto);

            var resultadoVerificacao = new PasswordHasher<Usuario>()
                .VerifyHashedPassword(usuario, senhaHash, "senhaOriginal123");

            Assert.NotNull(resultado);
            Assert.NotEmpty(resultado.Token);
            Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, resultadoVerificacao
);

            _repositoryMock.Verify(r => r.ObterUsuarioPorEmailAsync(
                dto.Email,
                It.IsAny<CancellationToken>()),
                Times.Once
                );
        }

        private Usuario CriarUsuarioComSenhaValida() {

            Usuario usuarioAuxiliar = new Usuario(
                "Maria",
                "maria@gmail.com",
                "senhaOriginal123"
                );

            var passwordHasher = new PasswordHasher<Usuario>();

            var senhaHash = passwordHasher.HashPassword(usuarioAuxiliar, "senhaOriginal123");

            Usuario usuario = new Usuario(
                "Maria",
                "maria@gmail.com",
                senhaHash
                );

            return usuario;
        }
    }
}
