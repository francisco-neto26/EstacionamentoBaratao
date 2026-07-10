using System.ComponentModel.DataAnnotations;

namespace EstacionamentoBaratao.Models
{
    // Registra cada alteração realizada em uma tabela de preços
    public class HistoricoTabelaPreco
    {
        public int Id { get; set; }

        public int TabelaPrecoId { get; set; }

        [Display(Name = "Data da Alteração")]
        public DateTime DataAlteracao { get; set; }

        // "Criação" ou "Alteração"
        [Display(Name = "Tipo")]
        public string TipoAlteracao { get; set; } = "";

        // Snapshot dos valores no momento da operação
        [Display(Name = "Início da Vigência")]
        public DateTime DataInicio { get; set; }

        [Display(Name = "Fim da Vigência")]
        public DateTime DataFim { get; set; }

        [Display(Name = "Hora Inicial (R$)")]
        public decimal ValorHoraInicial { get; set; }

        [Display(Name = "Hora Adicional (R$)")]
        public decimal ValorHoraAdicional { get; set; }

        // Navegação
        public TabelaPreco? TabelaPreco { get; set; }
    }
}
