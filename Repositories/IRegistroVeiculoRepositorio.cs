using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Repositories
{
    // Define as operações disponíveis para RegistroVeiculo
    public interface IRegistroVeiculoRepository
    {
        List<RegistroVeiculo> ListarTodos();
        List<RegistroVeiculo> ListarVeiculosNoPatio();
        RegistroVeiculo? BuscarPorId(int id);
        RegistroVeiculo? BuscarVeiculoAbertoPorPlaca(string placa);
        void Adicionar(RegistroVeiculo registro);
        void Atualizar(RegistroVeiculo registro);
    }
}
