using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SistemaControleLeitura.Application.Configuracoes;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SistemaControleLeitura.Application.Services {
    public class AutenticacaoService : IAutenticacaoService {

        private readonly IUsuarioRepository _repository;
        private readonly PasswordHasher<Usuario> _passwordHasher;
        private readonly ConfiguracaoToken _configuracaoToken;

        public AutenticacaoService(IUsuarioRepository repository, ConfiguracaoToken configuracaoToken) {
            _repository = repository;
            _configuracaoToken = configuracaoToken;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        private string GerarToken(Usuario usuario) {

            var chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuracaoToken.ChaveSecreta)
                );

            var credenciais = new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
                );

            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuracaoToken.Emissor,
                audience: _configuracaoToken.Audiencia,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_configuracaoToken.ExpiracaoEmMinutos),
                signingCredentials: credenciais
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<LoginRespostaDto> LoginAsync(LoginDto loginDto) {

            var email = loginDto.Email.Trim().ToLower();

            var usuario = await _repository.ObterUsuarioPorEmailAsync(email);

            if (usuario == null) throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.SenhaHash,
                loginDto.Senha
                );

            if (resultado == PasswordVerificationResult.Failed) throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            return new LoginRespostaDto {
                Token = GerarToken(usuario)
            };
        }
    }
}
