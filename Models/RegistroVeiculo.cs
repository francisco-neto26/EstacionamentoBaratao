using System.ComponentModel.DataAnnotations;

namespace EstacionamentoBaratao.Models
{
    public class RegistroVeiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a placa do veículo.")]
        [Display(Name = "Placa")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "A placa deve ter 8 caracteres no formato AAA-1111 ou AAA-1A11.")]
        [RegularExpression(@"^[A-Z]{3}-(\d{4}|\d[A-Z]\d{2})$",
            ErrorMessage = "Placa inválida. Use o formato AAA-1111 ou AAA-1A11.")]
        public string Placa { get; set; } = "";

        [Display(Name = "Horário de Entrada")]
        public DateTime HorarioEntrada { get; set; }

        [Display(Name = "Horário de Saída")]
        public DateTime? HorarioSaida { get; set; }

        [Display(Name = "Valor Pago")]
        [DataType(DataType.Currency)]
        public decimal? ValorPago { get; set; }

        // Tabela de preços vigente no momento da entrada
        public int? TabelaPrecoId { get; set; }
        public TabelaPreco? TabelaPreco { get; set; }
    }
}
