namespace SistemaControleLeitura.Application.Configuracoes {
    public class ConfiguracaoToken {

        public string ChaveSecreta { get; set; } = string.Empty;
        public string Emissor { get; set; } = string.Empty;
        public string Audiencia { get; set; } = string.Empty;
        public int ExpiracaoEmMinutos { get; set; }
    }
}
