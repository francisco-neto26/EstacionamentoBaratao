using EstacionamentoBaratao.Data;
using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Repositories
{
    // Acessa o banco de dados para operações de RegistroVeiculo
    public class RegistroVeiculoRepository : IRegistroVeiculoRepository
    {
        private readonly EstacionamentoContext _contexto;

        public RegistroVeiculoRepository(EstacionamentoContext contexto)
        {
            _contexto = contexto;
        }

        public List<RegistroVeiculo> ListarTodos()
        {
            return _contexto.Registros
                .OrderByDescending(r => r.HorarioEntrada)
                .ToList();
        }

        // Lista apenas os veículos que ainda estão no pátio (sem horário de saída)
        public List<RegistroVeiculo> ListarVeiculosNoPatio()
        {
            return _contexto.Registros
                .Where(r => r.HorarioSaida == null)
                .OrderBy(r => r.HorarioEntrada)
                .ToList();
        }

        public RegistroVeiculo? BuscarPorId(int id)
        {
            return _contexto.Registros.Find(id);
        }

        // Busca um veículo pela placa que ainda não saiu
        public RegistroVeiculo? BuscarVeiculoAbertoPorPlaca(string placa)
        {
            return _contexto.Registros
                .FirstOrDefault(r => r.Placa == placa.ToUpper() 
                                  && r.HorarioSaida == null);
        }

        public void Adicionar(RegistroVeiculo registro)
        {
            _contexto.Registros.Add(registro);
            _contexto.SaveChanges();
        }

        public void Atualizar(RegistroVeiculo registro)
        {
            _contexto.Registros.Update(registro);
            _contexto.SaveChanges();
        }
    }
}
