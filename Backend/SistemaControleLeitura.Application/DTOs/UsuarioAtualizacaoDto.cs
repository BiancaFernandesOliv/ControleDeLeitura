using System.ComponentModel.DataAnnotations;

namespace SistemaControleLeitura.Application.DTOs {
    public class UsuarioAtualizacaoDto {

        [MinLength(1, ErrorMessage = "O nome não pode ser vazio.")]
        public string? Nome { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string? Email { get; set; } = string.Empty;

        [MinLength(8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
        public string? Senha { get; set; } = string.Empty;
    }
}
