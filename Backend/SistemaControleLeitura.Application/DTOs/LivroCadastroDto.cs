using System.ComponentModel.DataAnnotations;

namespace SistemaControleLeitura.Application.DTOs {
    public class LivroCadastroDto {

        [Required(ErrorMessage = "O título é obrigatório.")]
        [MinLength(2,ErrorMessage = "O título deve ter pelo menos 2 caracteres.")]
        [MaxLength(120, ErrorMessage = "O título deve ter até 120 caracteres.")]
        public string Titulo { get; private set; } = string.Empty;

        [Required(ErrorMessage = "O autor é obrigatório.")]
        [MinLength(2, ErrorMessage = "O nome do autor deve ter pelo menos 2 caracteres.")]
        public string Autor { get; private set; } = string.Empty;

        [Required(ErrorMessage = "O número de páginas é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "O número de páginas deve ser maior que zero.")]
        public int NumeroPaginas { get; private set; }
    }
}
