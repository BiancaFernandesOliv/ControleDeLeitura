using SistemaControleLeitura.Application.DTOs;

namespace SistemaControleLeitura.Application.Interfaces {
    public interface IAutenticacaoService {

        Task<LoginRespostaDto> LoginAsync(LoginDto loginDto);
    }
}
