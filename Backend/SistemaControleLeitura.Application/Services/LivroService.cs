using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.Services {
    public class LivroService : ILivroService {

        private readonly ILivroRepository _livroRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public LivroService(ILivroRepository livroRepository, IUsuarioRepository usuarioRepository) {
            _livroRepository = livroRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Livro> CadastrarLivroAsync(Guid idUsuario, LivroCadastroDto livroDto) {

            var usuario = await _usuarioRepository.ObterUsuarioPorIdAsync(idUsuario);

            if (usuario == null) throw new ArgumentException("Usuário não encontrado.");

            var livro = new Livro(
                usuario,
                livroDto.Titulo,
                livroDto.Autor,
                livroDto.NumeroPaginas
                );

            await _livroRepository.CadastrarLivroAsync(livro);

            return livro;
        }

        public async Task<Livro> AtualizarLivroAsync(Guid idLivro, Guid idUsuario, LivroAtualizacaoDto livroDto) {

            if (string.IsNullOrWhiteSpace(livroDto.Titulo) &&
                string.IsNullOrWhiteSpace(livroDto.Autor) &&
                livroDto.NumeroPaginas == null) { 
                
                throw new ArgumentException("Informe pelo menos um campo para atualizar.");
            }

            var livro = await _livroRepository.ObterLivroPorIdAsync(idLivro, idUsuario);

            if (livro == null) throw new ArgumentException("Livro não encontrado.");

            if (livroDto.Titulo != null) {

                livro.AlterarTitulo(livroDto.Titulo);
            }

            if (livroDto.Autor != null) {

                livro.AlterarAutor(livroDto.Autor);
            }

            if (livroDto.NumeroPaginas is int numeroPaginas) {

                livro.AlterarNumeroPaginas(numeroPaginas);
            }

            await _livroRepository.AtualizarLivroAsync(livro);

            return livro;
        }

        public async Task ExcluirLivroAsync(Guid idLivro, Guid idUsuario) {

            var livro = await _livroRepository.ObterLivroPorIdAsync(idLivro, idUsuario);

            if (livro == null) throw new ArgumentException("Livro não encontrado.");

            await _livroRepository.ExcluirLivroAsync(livro);
        }

        public async Task<Livro?> ObterLivroPorIdAsync(Guid idLivro, Guid idUsuario) {

            return await _livroRepository.ObterLivroPorIdAsync(idLivro,idUsuario);
        }

        public async Task<IEnumerable<Livro>> ObterLivrosAsync(Guid idUsuario) {

            return await _livroRepository.ObterLivrosAsync(idUsuario);
        }
    }
}
