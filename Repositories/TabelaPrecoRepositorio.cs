using EstacionamentoBaratao.Data;
using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Repositories
{
    public class TabelaPrecoRepository : ITabelaPrecoRepository
    {
        private readonly EstacionamentoContext _contexto;

        public TabelaPrecoRepository(EstacionamentoContext contexto)
        {
            _contexto = contexto;
        }

        public List<TabelaPreco> ListarTodas()
        {
            return _contexto.TabelasPreco
                .OrderBy(t => t.DataInicio)
                .ToList();
        }

        public TabelaPreco? BuscarPorId(int id)
        {
            return _contexto.TabelasPreco.Find(id);
        }

        public TabelaPreco? BuscarVigentePorData(DateTime data)
        {
            return _contexto.TabelasPreco
                .FirstOrDefault(t => t.DataInicio <= data && t.DataFim >= data);
        }

        // Verifica se existem registros de veículos vinculados a esta tabela
        public bool PossuiRegistrosVinculados(int id)
        {
            return _contexto.Registros.Any(r => r.TabelaPrecoId == id);
        }

        public void Adicionar(TabelaPreco tabela)
        {
            _contexto.TabelasPreco.Add(tabela);
            _contexto.SaveChanges();
        }

        public void Atualizar(TabelaPreco tabela)
        {
            _contexto.TabelasPreco.Update(tabela);
            _contexto.SaveChanges();
        }

        public void Remover(int id)
        {
            var tabela = _contexto.TabelasPreco.Find(id);
            if (tabela != null)
            {
                _contexto.TabelasPreco.Remove(tabela);
                _contexto.SaveChanges();
            }
        }

        public void AdicionarHistorico(HistoricoTabelaPreco historico)
        {
            _contexto.HistoricoTabelasPreco.Add(historico);
            _contexto.SaveChanges();
        }

        public List<HistoricoTabelaPreco> ListarHistorico(int tabelaPrecoId)
        {
            return _contexto.HistoricoTabelasPreco
                .Where(h => h.TabelaPrecoId == tabelaPrecoId)
                .OrderByDescending(h => h.DataAlteracao)
                .ToList();
        }
    }
}
