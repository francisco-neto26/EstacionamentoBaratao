using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Repositories
{
    public interface ITabelaPrecoRepository
    {
        List<TabelaPreco> ListarTodas();
        TabelaPreco? BuscarPorId(int id);
        TabelaPreco? BuscarVigentePorData(DateTime data);
        bool PossuiRegistrosVinculados(int id);
        void Adicionar(TabelaPreco tabela);
        void Atualizar(TabelaPreco tabela);
        void Remover(int id);

        // Histórico
        void AdicionarHistorico(HistoricoTabelaPreco historico);
        List<HistoricoTabelaPreco> ListarHistorico(int tabelaPrecoId);
    }
}
