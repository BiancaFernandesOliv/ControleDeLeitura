using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.API.Controllers {

    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacaoController : ControllerBase {

        private readonly IAutenticacaoService _service;

        public AutenticacaoController(IAutenticacaoService service) {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AutenticarUsuarioAsync([FromBody] LoginDto loginDto) {

            try {

                var login = await _service.LoginAsync(loginDto);

                var resposta = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Login realizado com sucesso.",
                    Dados = login
                };

                return Ok(resposta);
            }
            catch (UnauthorizedAccessException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message,
                    Dados = null
                };

                return Unauthorized(resposta);
            }
        }
    }
}
