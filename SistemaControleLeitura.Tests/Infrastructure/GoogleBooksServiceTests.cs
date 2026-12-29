using Microsoft.Extensions.Configuration;
using SistemaControleLeitura.Infrastructure.Services;
using System.Net;
using System.Text;

namespace SistemaControleLeitura.Tests.Infrastructure {
    public class HttpMessageHandlerFake : HttpMessageHandler {
        private readonly HttpResponseMessage _resposta;
        public HttpRequestMessage? UltimaRequisicao { get; private set; }
        public HttpMessageHandlerFake(HttpResponseMessage resposta) {
            _resposta = resposta;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) {
            UltimaRequisicao = request;

            return Task.FromResult(_resposta);
        }
    }

    public class GoogleBooksServiceTests {

        [Fact]
        public async Task BuscarLivrosAsync_QuandoExistemResultados_DeveRetornarLivros() {

            var json = """
            {
                "totalItems": 1,
                "items": [
                    {
                        "id": "livro123",
                        "volumeInfo": {
                            "title": "A Hora da Estrela",
                            "authors": ["Clarice Lispector"],
                            "publisher": "Rocco",
                            "publishedDate": "1998",
                            "pageCount": 88,
                            "imageLinks": {
                                "thumbnail": "https://exemplo.com/capa.jpg"
                            }
                        }
                    }
                ]
            }
            """;

            var respostaHttp = CriarResposta(HttpStatusCode.OK, json);
            var service = CriarServico(respostaHttp);

            var resultado = await service.BuscarLivrosAsync("A Hora da Estrela");

            Assert.Equal(1, resultado.TotalItens);
            Assert.NotNull(resultado.Itens);
            Assert.Single(resultado.Itens);

            var livro = resultado.Itens[0];

            Assert.Equal("livro123", livro.Id);
            Assert.NotNull(livro.Detalhes);
            Assert.Equal("A Hora da Estrela", livro.Detalhes.Titulo);
            Assert.Equal("Clarice Lispector", livro.Detalhes.Autores![0]);
            Assert.Equal("Rocco", livro.Detalhes.Editora);
            Assert.Equal("1998", livro.Detalhes.DataPublicacao);
            Assert.Equal(88, livro.Detalhes.NumeroPaginas);
            Assert.Equal(
                "https://exemplo.com/capa.jpg",
                livro.Detalhes.Capa!.Thumbnail);
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoNaoExistemResultados_DeveRetornarListaVazia() {

            var json = """
            {
                "totalItems": 0,
                "items": []
            }
            """;

            var respostaHttp = CriarResposta(HttpStatusCode.OK, json);
            var service = CriarServico(respostaHttp);

            var resultado = await service.BuscarLivrosAsync("Livro inexistente");

            Assert.Equal(0, resultado.TotalItens);
            Assert.NotNull(resultado.Itens);
            Assert.Empty(resultado.Itens);
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoRespostaHttpFalha_DeveLancarExcecao() {

            var respostaHttp = CriarResposta(
                HttpStatusCode.InternalServerError,
                "{}");

            var service = CriarServico(respostaHttp);

            await Assert.ThrowsAsync<HttpRequestException>(
                () => service.BuscarLivrosAsync("A Hora da Estrela"));
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoRespostaJsonInvalida_DeveLancarExcecao() {

            var respostaHttp = CriarResposta(
                HttpStatusCode.OK,
                "JSON inválido");

            var service = CriarServico(respostaHttp);

            await Assert.ThrowsAsync<System.Text.Json.JsonException>(
                () => service.BuscarLivrosAsync("A Hora da Estrela"));
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoRespostaJsonNula_DeveLancarExcecao() {
            
            var respostaHttp = CriarResposta(
                HttpStatusCode.OK,
                "null");

            var service = CriarServico(respostaHttp);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.BuscarLivrosAsync("A Hora da Estrela"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task BuscarLivrosAsync_QuandoTituloVazio_DeveLancarExcecao(string titulo) {
            var respostaHttp = CriarResposta(HttpStatusCode.OK, "{}");
            var service = CriarServico(respostaHttp);

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.BuscarLivrosAsync(titulo));
        }

        [Fact]
        public async Task BuscarLivrosAsync_QuandoTituloPossuiEspacos_DeveCodificarUrlCorretamente() {
            var respostaHttp = CriarResposta(HttpStatusCode.OK, "{}");
            var handler = new HttpMessageHandlerFake(respostaHttp);
            var httpClient = new HttpClient(handler);

            var configuracao = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
            { "GoogleBooks:ApiKey", "chave-ficticia-para-testes" }
                })
                .Build();

            var service = new GoogleBooksService(httpClient, configuracao);

            await service.BuscarLivrosAsync("A Hora da Estrela");

            Assert.NotNull(handler.UltimaRequisicao);
            Assert.NotNull(handler.UltimaRequisicao.RequestUri);

            var url = handler.UltimaRequisicao.RequestUri.AbsoluteUri;

            Assert.Contains("q=A%20Hora%20da%20Estrela", url);
            Assert.Contains("key=chave-ficticia-para-testes", url);
        }

        private static GoogleBooksService CriarServico(
            HttpResponseMessage resposta) {
            var handler = new HttpMessageHandlerFake(resposta);
            var httpClient = new HttpClient(handler);

            var configuracao = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "GoogleBooks:ApiKey", "chave-ficticia-para-testes" }
                })
                .Build();

            return new GoogleBooksService(httpClient, configuracao);
        }

        private static HttpResponseMessage CriarResposta(
            HttpStatusCode statusCode,
            string conteudo) {
            return new HttpResponseMessage(statusCode) {
                Content = new StringContent(
                    conteudo,
                    Encoding.UTF8,
                    "application/json")
            };
        }
    }
}