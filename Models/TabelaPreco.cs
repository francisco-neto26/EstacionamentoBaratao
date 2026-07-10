using System.ComponentModel.DataAnnotations;

namespace EstacionamentoBaratao.Models
{
    public class TabelaPreco
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a data de início da vigência.")]
        [Display(Name = "Início da Vigência")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; }

        [Required(ErrorMessage = "Informe a data de fim da vigência.")]
        [Display(Name = "Fim da Vigência")]
        [DataType(DataType.Date)]
        public DateTime DataFim { get; set; }

        [Required(ErrorMessage = "Informe o valor da hora inicial.")]
        [Display(Name = "Valor Hora Inicial (R$)")]
        [Range(0.01, 9999.99, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal ValorHoraInicial { get; set; }

        [Required(ErrorMessage = "Informe o valor da hora adicional.")]
        [Display(Name = "Valor Hora Adicional (R$)")]
        [Range(0.01, 9999.99, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal ValorHoraAdicional { get; set; }

        // Registros que utilizaram esta tabela
        public ICollection<RegistroVeiculo> Registros { get; set; } = new List<RegistroVeiculo>();

        // Histórico de alterações desta tabela
        public ICollection<HistoricoTabelaPreco> Historico { get; set; } = new List<HistoricoTabelaPreco>();
    }
}
