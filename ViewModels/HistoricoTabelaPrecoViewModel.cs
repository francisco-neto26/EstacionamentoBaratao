using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.ViewModels
{
    public class HistoricoTabelaPrecoViewModel
    {
        public TabelaPreco Tabela { get; set; } = null!;
        public List<HistoricoTabelaPreco> Historico { get; set; } = new();
    }
}
