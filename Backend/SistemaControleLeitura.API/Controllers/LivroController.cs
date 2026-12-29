using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using System.Security.Claims;

namespace SistemaControleLeitura.API.Controllers {

    [ApiController]
    [Authorize]
    [Route("api/livros")]
    public class LivroController : ControllerBase {

        private readonly ILivroService _service;
        private readonly IGoogleBooksService _booksService;

        public LivroController(ILivroService service, IGoogleBooksService booksService) {
            _service = service;
            _booksService = booksService;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarLivroAsync([FromBody] LivroCadastroDto dto) {

            try {

                var idUsuario = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var livroCriado = await _service.CadastrarLivroAsync(idUsuario, dto);

                var resposta = LivroResposta(livroCriado);

                var respostaPadrao = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Livro cadastrado com sucesso.",
                    Dados = resposta
                };

                return StatusCode(201, respostaPadrao);
            }
            catch (ArgumentException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message,
                };

                return BadRequest(resposta);
            }
        }

        [HttpPatch("{idLivro:guid}")]
        public async Task<IActionResult> AtualizarLivroAsync(Guid idLivro, [FromBody] LivroAtualizacaoDto dto) {

            try {
                var idUsuario = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var livroAtualizado = await _service.AtualizarLivroAsync(idLivro, idUsuario, dto);

                var resposta = LivroResposta(livroAtualizado);

                var respostaPadrao = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Livro atualizado com sucesso.",
                    Dados = resposta
                };

                return Ok(respostaPadrao);

            }
            catch (ArgumentException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message
                };

                if (ex.Message == "Livro não encontrado.")
                    return NotFound(resposta);

                return BadRequest(resposta);
            }
        }

        [HttpDelete("{idLivro:guid}")]
        public async Task<IActionResult> ExcluirLivroAsync(Guid idLivro) {

            try {

                var idUsuario = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                await _service.ExcluirLivroAsync(idLivro, idUsuario);

                var respostaPadrao = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Livro excluído com sucesso.",
                };

                return Ok(respostaPadrao);
            }
            catch (ArgumentException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message
                };

                if (ex.Message == "Livro não encontrado.")
                    return NotFound(resposta);

                return BadRequest(resposta);
            }
        }

        [HttpGet("{idLivro:guid}")]
        public async Task<IActionResult> ObterLivroPorIdAsync(Guid idLivro) {

            try {

                var idUsuario = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var livro = await _service.ObterLivroPorIdAsync(idLivro, idUsuario);

                if (livro == null) {

                    var resposta = new RespostaPadraoDto {
                        Sucesso = false,
                        Mensagem = "Livro não encontrado."
                    };

                    return NotFound(resposta);
                }

                var respostaLivro = LivroResposta(livro);

                var respostaPadrao = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Livro encontrado.",
                    Dados = respostaLivro
                };

                return Ok(respostaPadrao);
            }
            catch (ArgumentException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message
                };
                return BadRequest(resposta);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterLivrosAsync() {

            try {

                var idUsuario = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var livros = (await _service.ObterLivrosAsync(idUsuario)).ToList();

                if (!livros.Any()) {
                    var respostaVazia = new RespostaPadraoDto {
                        Sucesso = true,
                        Mensagem = "Nenhum livro cadastrado.",
                        Dados = new List<LivroRespostaDto>()
                    };

                    return Ok(respostaVazia);
                }

                var livrosResposta = livros.Select(LivroResposta);

                var respostaPadrao = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Livros encontrados.",
                    Dados = livrosResposta
                };

                return Ok(respostaPadrao);
            }
            catch (ArgumentException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message
                };
                return BadRequest(resposta);
            }
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarLivrosAsync([FromQuery] string titulo) {

            try {

                var resultado = await _booksService.BuscarLivrosAsync(titulo);

                if (resultado.TotalItens == 0) {

                    var respostaVazia = new RespostaPadraoDto {
                        Sucesso = true,
                        Mensagem = "Nenhum livro encontrado.",
                        Dados = resultado
                    };

                    return Ok(respostaVazia);
                }

                var respostaPadrao = new RespostaPadraoDto {
                    Sucesso = true,
                    Mensagem = "Pesquisa realizada com sucesso.",
                    Dados = resultado
                };

                return Ok(respostaPadrao);
            }
            catch (ArgumentException ex) {

                var resposta = new RespostaPadraoDto {
                    Sucesso = false,
                    Mensagem = ex.Message
                };
                return BadRequest(resposta);
            }
        }

        private static LivroRespostaDto LivroResposta(Livro livro) {

            return new LivroRespostaDto {
                IdLivro = livro.IdLivro,
                Titulo = livro.Titulo,
                Autor = livro.Autor,
                NumeroPaginas = livro.NumeroPaginas
            };
        }
    }
}
