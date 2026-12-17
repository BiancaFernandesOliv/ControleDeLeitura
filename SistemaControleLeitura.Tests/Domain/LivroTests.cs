using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Tests.Domain {
    public class LivroTests {

        [Fact]
        public void Construtor_QuandoDadosValidos_DeveCriarLivro() {

            var usuario = CriarUsuarioValido();

            var titulo = "A Hora da Estrela";
            var autor = "Clarice Lispector";
            var numeroPaginas = 88;

            var livro = new Livro(usuario, titulo, autor, numeroPaginas);

            Assert.NotEqual(Guid.Empty, livro.IdLivro);
            Assert.Equal(usuario.IdUsuario, livro.IdUsuario);
            Assert.Equal(titulo, livro.Titulo);
            Assert.Equal(autor, livro.Autor);
            Assert.Equal(numeroPaginas, livro.NumeroPaginas);
        }

        [Fact]
        public void Construtor_QuandoUsuarioNulo_DeveLancarArgumentNullException() {

            var titulo = "A Hora da Estrela";
            var autor = "Clarice Lispector";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentNullException>(
                () => new Livro(null!, titulo, autor, numeroPaginas)
            );

            Assert.Contains("Usuário informado é inválido.", excecao.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Construtor_QuandoTituloVazioOuNulo_DeveLancarArgumentException(string? titulo) {

            var usuario = CriarUsuarioValido();

            var autor = "Clarice Lispector";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo!, autor, numeroPaginas)
                );

            Assert.Equal("Título informado é inválido.", excecao.Message);
        }

        [Fact]
        public void Construtor_QuandoTituloMenorQueDoisCaracteres_DeveLancarArgumentException() {

            var usuario = CriarUsuarioValido();

            var titulo = "A";
            var autor = "Clarice Lispector";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor, numeroPaginas)
                );

            Assert.Equal("O título deve ter entre 2 e 120 caracteres.", excecao.Message);
        }

        [Fact]
        public void Construtor_QuandoTituloMaiorQue120Caracteres_DeveLancarArgumentException() {

            var usuario = CriarUsuarioValido();

            var titulo = new string('A', 121);
            var autor = "Clarice Lispector";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor, numeroPaginas)
                );

            Assert.Equal("O título deve ter entre 2 e 120 caracteres.", excecao.Message);
        }

        [Fact]
        public void Construtor_QuandoTituloPossuiEspacosNasExtremidades_DeveRemoverEspacos() {

            var usuario = CriarUsuarioValido();

            var titulo = " A Hora da Estrela ";
            var autor = "Clarice Lispector";
            var numeroPaginas = 88;

            var livro = new Livro(usuario, titulo, autor, numeroPaginas);

            Assert.Equal("A Hora da Estrela", livro.Titulo);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Construtor_QuandoAutorVazioOuNulo_DeveLancarArgumentException(string? autor) {

            var usuario = CriarUsuarioValido();

            var titulo = "A Hora da Estrela";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor!, numeroPaginas)
                );

            Assert.Equal("Autor informado é inválido.", excecao.Message);
        }

        [Fact]
        public void Construtor_QuandoAutorPossuiMenosDeDoisCaracteres_DeveLancarArgumentException() {

            var usuario = CriarUsuarioValido();

            var titulo = "A Hora da Estrela";
            var autor = "A";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor, numeroPaginas)
                );

            Assert.Equal("O nome do autor deve ter pelo menos 2 caracteres.", excecao.Message);
        }


        [Fact]
        public void Construtor_QuandoAutorNaoPossuiLetras_DeveLancarArgumentException() {

            var usuario = CriarUsuarioValido();

            var titulo = "A Hora da Estrela";
            var autor = "12345";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor, numeroPaginas)
                );

            Assert.Equal("O nome do autor deve conter pelo menos uma letra.", excecao.Message);
        }

        [Fact]
        public void Construtor_QuandoAutorPossuiCaracteresInvalidos_DeveLancarArgumentException() {

            var usuario = CriarUsuarioValido();

            var titulo = "A Hora da Estrela";
            var autor = "Clarice@Lispector";
            var numeroPaginas = 88;

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor, numeroPaginas)
                );

            Assert.Equal("O nome do autor contém caracteres inválidos.", excecao.Message);
        }

        [Theory]
        [InlineData("Jean-Paul Sartre")]
        [InlineData("O'Connor")]
        public void Construtor_QuandoAutorPossuiCaracteresPermitidos_DeveCriarLivro(string autor) {

            var usuario = CriarUsuarioValido();

            var titulo = "Livro de teste";
            var numeroPaginas = 188;

            var livro = new Livro(usuario, titulo, autor, numeroPaginas);

            Assert.Equal(autor, livro.Autor);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Construtor_QuandoNumeroPaginasInvalido_DeveLancarArgumentException(int numeroPaginas) {

            var usuario = CriarUsuarioValido();

            var titulo = "A Hora da Estrela";
            var autor = "Clarice Lispector";

            var excecao = Assert.Throws<ArgumentException>(
                () => new Livro(usuario, titulo, autor, numeroPaginas)
                );

            Assert.Equal("O número de páginas deve ser maior que zero.", excecao.Message);
        }

        [Fact]
        public void AlterarTitulo_QuandoNovoTituloValido_DeveAtualizarTitulo() {

            var livro = CriarLivroValido();

            var novoTitulo = "Água Viva";

            livro.AlterarTitulo(novoTitulo);

            Assert.Equal(novoTitulo, livro.Titulo);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void AlterarTitulo_QuandoNovoTituloInvalido_DeveLancarArgumentException(string? novoTitulo) {

            var livro = CriarLivroValido();

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarTitulo(novoTitulo!)
                );

            Assert.Equal("Título informado é inválido.", excecao.Message);
        }

        [Fact]
        public void AlterarTitulo_QuandoNovoTituloPossuiMenosDeDoisCaracteres_DeveLancarArgumentException() {

            var livro = CriarLivroValido();

            var novoTitulo = "A";

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarTitulo(novoTitulo)
                );

            Assert.Equal("O título deve ter entre 2 e 120 caracteres.", excecao.Message);
        }

        [Fact]
        public void AlterarTitulo_QuandoNovoTituloPossuiMaisDe120Caracteres_DeveLancarArgumentException() {

            var livro = CriarLivroValido();

            var novoTitulo = new string('A', 121);

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarTitulo(novoTitulo)
                );

            Assert.Equal("O título deve ter entre 2 e 120 caracteres.", excecao.Message);
        }

        [Fact]
        public void AlterarTitulo_QuandoNovoTituloPossuiEspacosNasExtremidades_DeveRemoverEspacos() {

            var livro = CriarLivroValido();

            var novoTitulo = " Água Viva ";

            livro.AlterarTitulo(novoTitulo);

            Assert.Equal("Água Viva", livro.Titulo);
        }

        [Fact]
        public void AlterarAutor_QuandoNovoAutorValido_DeveAtualizarAutor() {

            var livro = CriarLivroValido();

            var novoAutor = "Clarisse Lispector";

            livro.AlterarAutor(novoAutor);

            Assert.Equal(novoAutor, livro.Autor);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void AlterarAutor_QuandoNovoAutorInvalido_DeveLancarArgumentException(string? novoAutor) {

            var livro = CriarLivroValido();

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarAutor(novoAutor!)
                );

            Assert.Equal("Autor informado é inválido.", excecao.Message);
        }

        [Fact]
        public void AlterarAutor_QuandoNovoAutorPossuiMenosDeDoisCaracteres_DeveLancarArgumentException() {

            var livro = CriarLivroValido();

            var novoAutor = "A";

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarAutor(novoAutor)
                );

            Assert.Equal("O nome do autor deve ter pelo menos 2 caracteres.", excecao.Message);
        }

        [Fact]
        public void AlterarAutor_QuandoNovoAutorNaoPossuiLetras_DeveLancarArgumentException() {

            var livro = CriarLivroValido();

            var novoAutor = "12345";

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarAutor(novoAutor)
                );

            Assert.Equal("O nome do autor deve conter pelo menos uma letra.", excecao.Message);
        }

        [Fact]
        public void AlterarAutor_QuandoNovoAutorPossuiCaracteresInvalidos_DeveLancarArgumentException() {

            var livro = CriarLivroValido();

            var novoAutor = "Clarice@Lispector";

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarAutor(novoAutor)
                );

            Assert.Equal("O nome do autor contém caracteres inválidos.", excecao.Message);
        }

        [Fact]
        public void AlterarAutor_QuandoNovoAutorPossuiEspacosNasExtremidades_DeveRemoverEspacos() {

            var livro = CriarLivroValido();

            var novoAutor = " Clarisse Lispector ";

            livro.AlterarAutor(novoAutor);

            Assert.Equal("Clarisse Lispector", livro.Autor);
        }

        [Fact]
        public void AlterarNumeroPaginas_QuandoNovoNumeroValido_DeveAtualizarNumeroPaginas() {

            var livro = CriarLivroValido();

            var novoNumeroPaginas = 98;

            livro.AlterarNumeroPaginas(novoNumeroPaginas);

            Assert.Equal(novoNumeroPaginas, livro.NumeroPaginas);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void AlterarNumeroPaginas_QuandoNovoNumeroInvalido_DeveLancarArgumentException(int novoNumeroPaginas) {

            var livro = CriarLivroValido();

            var excecao = Assert.Throws<ArgumentException>(
                () => livro.AlterarNumeroPaginas(novoNumeroPaginas)
                );

            Assert.Equal("O número de páginas deve ser maior que zero.", excecao.Message);
        }

        private Usuario CriarUsuarioValido() {

            return new Usuario(
                "Maria",
                "maria@gmail.com",
                "senhaOriginal123"
            );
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
    }
}
