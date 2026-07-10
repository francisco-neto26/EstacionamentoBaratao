using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Services
{
    // Define como calcular o preço de uma permanência
    public interface ICalculadoraDePreco
    {
        decimal Calcular(DateTime entrada, DateTime saida, TabelaPreco tabela);
    }
}
