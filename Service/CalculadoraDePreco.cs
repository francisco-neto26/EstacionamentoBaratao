using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.Services
{
    // Aplica as regras de negócio para calcular o valor a pagar
    public class CalculadoraDePreco : ICalculadoraDePreco
    {
        public decimal Calcular(DateTime entrada, DateTime saida, TabelaPreco tabela)
        {
            int totalMinutos = (int)(saida - entrada).TotalMinutes;

            // Regra 1: até 30 minutos cobra metade da hora inicial
            if (totalMinutos < 31)
                return tabela.ValorHoraInicial / 2;

            // Regra 2: até 60 minutos cobra a hora inicial completa
            if (totalMinutos < 61)
                return tabela.ValorHoraInicial;

            // Regra 3: acima de 1 hora, calcula horas adicionais
            // com tolerância de 10 minutos por hora
            int minutosAposHoraInicial = totalMinutos - 60;

            int horasAdicionais;

            if (minutosAposHoraInicial < 10)
            {
                // Dentro da tolerância da primeira hora adicional
                horasAdicionais = 0;
            }
            else
            {
                // Cada hora adicional tem 10 minutos de tolerância
                horasAdicionais = (int)Math.Ceiling((minutosAposHoraInicial - 10) / 60.0);
            }

            return tabela.ValorHoraInicial + (horasAdicionais * tabela.ValorHoraAdicional);
        }
    }
}
