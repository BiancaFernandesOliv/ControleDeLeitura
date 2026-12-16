namespace SistemaControleLeitura.Domain.Entities {
    public class Livro {

        public Guid IdLivro { get; private set; } = Guid.NewGuid();
        public Guid IdUsuario { get; private set; }
        public Usuario Usuario { get; private set; } = null!;
        public string Titulo { get; private set; } = string.Empty;
        public string Autor { get; private set; } = string.Empty;
        public int NumeroPaginas { get; private set; }

        private Livro() { }

        public Livro(Usuario usuario, string titulo, string autor, int numeroPaginas) {

            ValidarUsuario(usuario);
            ValidarTitulo(titulo);
            ValidarAutor(autor);
            ValidarNumeroPaginas(numeroPaginas);

            IdUsuario = usuario.IdUsuario;
            Usuario = usuario;
            Titulo = titulo.Trim();
            Autor = autor.Trim();
            NumeroPaginas = numeroPaginas;
        }

        public void AlterarTitulo(string novoTitulo) {

            if (string.IsNullOrWhiteSpace(novoTitulo)) throw new ArgumentException("Título informado é inválido.");

            novoTitulo = novoTitulo.Trim();

            ValidarTitulo(novoTitulo);
            Titulo = novoTitulo;
        }

        public void AlterarAutor(string novoAutor) {

            if (string.IsNullOrWhiteSpace(novoAutor)) throw new ArgumentException("Autor informado é inválido.");

            novoAutor = novoAutor.Trim();

            ValidarAutor(novoAutor);
            Autor = novoAutor;
        }

        public void AlterarNumeroPaginas(int novoNumeroPaginas) {

            ValidarNumeroPaginas(novoNumeroPaginas);
            NumeroPaginas = novoNumeroPaginas;
        }

        private static void ValidarUsuario(Usuario usuario) {
            if (usuario is null) throw new ArgumentNullException(nameof(usuario), "Usuário informado é inválido.");

            if (usuario.IdUsuario == Guid.Empty) throw new ArgumentException("O identificador do usuário é inválido.");
        }

        private static void ValidarTitulo(string titulo) {
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Título informado é inválido.");

            if (titulo.Trim().Length < 2 || titulo.Trim().Length > 120) throw new ArgumentException("O título deve ter entre 2 e 120 caracteres.");
        }

        private static void ValidarAutor(string autor) {
            if (string.IsNullOrWhiteSpace(autor)) throw new ArgumentException("Autor informado é inválido.");

            if (autor.Trim().Length < 2) throw new ArgumentException("O nome do autor deve ter pelo menos 2 caracteres.");

            if (!autor.Any(char.IsLetter)) throw new ArgumentException("O nome do autor deve conter pelo menos uma letra.");

            if (autor.Any(c => !char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')) throw new ArgumentException("O nome do autor contém caracteres inválidos.");
        }

        private static void ValidarNumeroPaginas(int numeroPaginas) {
            if (numeroPaginas <= 0) throw new ArgumentException("O número de páginas deve ser maior que zero.");
        }
    }
}
