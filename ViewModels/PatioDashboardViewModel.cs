using EstacionamentoBaratao.Models;

namespace EstacionamentoBaratao.ViewModels
{
    // ViewModel que agrupa os dados necessários para a tela principal
    public class PatioDashboardViewModel
    {
        public List<RegistroVeiculo> VeiculosNoPatio { get; set; } = new();
        public int TotalVeiculosNoPatio { get; set; }
        public int TotalAtendimentosHoje { get; set; }
        public decimal FaturamentoDia { get; set; }
    }
}
