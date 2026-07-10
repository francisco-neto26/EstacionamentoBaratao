using Microsoft.AspNetCore.Mvc;
using EstacionamentoBaratao.Models;
using EstacionamentoBaratao.Repositories;
using EstacionamentoBaratao.ViewModels;

namespace EstacionamentoBaratao.Controllers
{
    public class TabelaPrecoController : Controller
    {
        private readonly ITabelaPrecoRepository _repository;

        public TabelaPrecoController(ITabelaPrecoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View(_repository.ListarTodas());
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(TabelaPreco tabela)
        {
            if (!ModelState.IsValid)
                return View(tabela);

            _repository.Adicionar(tabela);

            // Registra histórico de criação
            _repository.AdicionarHistorico(new HistoricoTabelaPreco
            {
                TabelaPrecoId      = tabela.Id,
                DataAlteracao      = DateTime.Now,
                TipoAlteracao      = "Criação",
                DataInicio         = tabela.DataInicio,
                DataFim            = tabela.DataFim,
                ValorHoraInicial   = tabela.ValorHoraInicial,
                ValorHoraAdicional = tabela.ValorHoraAdicional
            });

            TempData["Sucesso"] = "Tabela de preços criada com sucesso.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var tabela = _repository.BuscarPorId(id);
            if (tabela == null)
                return NotFound();

            return View(tabela);
        }

        [HttpPost]
        public IActionResult Editar(TabelaPreco tabela)
        {
            if (!ModelState.IsValid)
                return View(tabela);

            _repository.Atualizar(tabela);

            // Registra histórico de alteração com os novos valores
            _repository.AdicionarHistorico(new HistoricoTabelaPreco
            {
                TabelaPrecoId      = tabela.Id,
                DataAlteracao      = DateTime.Now,
                TipoAlteracao      = "Alteração",
                DataInicio         = tabela.DataInicio,
                DataFim            = tabela.DataFim,
                ValorHoraInicial   = tabela.ValorHoraInicial,
                ValorHoraAdicional = tabela.ValorHoraAdicional
            });

            TempData["Sucesso"] = "Tabela de preços atualizada com sucesso.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remover(int id)
        {
            // Impede exclusão se houver registros de veículos vinculados
            if (_repository.PossuiRegistrosVinculados(id))
            {
                TempData["Erro"] = "Não é possível remover esta tabela pois existem registros de veículos vinculados a ela.";
                return RedirectToAction("Index");
            }

            _repository.Remover(id);
            TempData["Sucesso"] = "Tabela de preços removida com sucesso.";
            return RedirectToAction("Index");
        }

        // Exibe o histórico de alterações de uma tabela específica
        public IActionResult Historico(int id)
        {
            var tabela = _repository.BuscarPorId(id);
            if (tabela == null)
                return NotFound();

            var viewModel = new HistoricoTabelaPrecoViewModel
            {
                Tabela    = tabela,
                Historico = _repository.ListarHistorico(id)
            };

            return View(viewModel);
        }
    }
}
