using Microsoft.AspNetCore.Mvc;
using EstacionamentoBaratao.Models;
using EstacionamentoBaratao.Repositories;
using EstacionamentoBaratao.Services;
using EstacionamentoBaratao.ViewModels;

namespace EstacionamentoBaratao.Controllers
{
    public class EstacionamentoController : Controller
    {
        private readonly IRegistroVeiculoRepository _registroRepository;
        private readonly ITabelaPrecoRepository _tabelaRepository;
        private readonly ICalculadoraDePreco _calculadora;

        public EstacionamentoController(
            IRegistroVeiculoRepository registroRepository,
            ITabelaPrecoRepository tabelaRepository,
            ICalculadoraDePreco calculadora)
        {
            _registroRepository = registroRepository;
            _tabelaRepository = tabelaRepository;
            _calculadora = calculadora;
        }

        public IActionResult Index()
        {
            var hoje = DateTime.Today;
            var registrosHoje = _registroRepository.ListarTodos()
                .Where(r => r.HorarioEntrada.Date == hoje)
                .ToList();

            var viewModel = new PatioDashboardViewModel
            {
                VeiculosNoPatio = _registroRepository.ListarVeiculosNoPatio(),
                TotalVeiculosNoPatio = _registroRepository.ListarVeiculosNoPatio().Count,
                TotalAtendimentosHoje = registrosHoje.Count,
                FaturamentoDia = registrosHoje
                    .Where(r => r.ValorPago.HasValue)
                    .Sum(r => r.ValorPago!.Value)
            };

            return View(viewModel);
        }

        public IActionResult Historico(string placa)
        {
            var registros = _registroRepository.ListarTodos();

            if (!string.IsNullOrEmpty(placa))
                registros = registros
                    .Where(r => r.Placa.Contains(placa.ToUpper()))
                    .ToList();

            ViewBag.PlacaBuscada = placa;
            return View(registros);
        }

        [HttpGet]
        public IActionResult Entrada()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Entrada(string placa)
        {
            if (string.IsNullOrEmpty(placa))
            {
                ModelState.AddModelError("", "Informe a placa do veículo.");
                return View();
            }

            placa = placa.ToUpper().Trim();

            var formatoValido = System.Text.RegularExpressions.Regex.IsMatch(
                placa, @"^[A-Z]{3}-(\d{4}|\d[A-Z]\d{2})$");

            if (!formatoValido)
            {
                ModelState.AddModelError("", "Placa inválida. Use o formato AAA-1111 ou AAA-1A11.");
                return View();
            }

            // Verifica se existe tabela vigente antes de registrar a entrada
            var tabelaVigente = _tabelaRepository.BuscarVigentePorData(DateTime.Now);
            if (tabelaVigente == null)
            {
                ModelState.AddModelError("", "Não há tabela de preços vigente para a data atual. Cadastre uma antes de registrar entradas.");
                return View();
            }

            var veiculoNoPatio = _registroRepository.BuscarVeiculoAbertoPorPlaca(placa);
            if (veiculoNoPatio != null)
            {
                ModelState.AddModelError("", "Este veículo já se encontra no pátio.");
                return View();
            }

            var registro = new RegistroVeiculo
            {
                Placa = placa,
                HorarioEntrada = DateTime.Now,
                TabelaPrecoId = tabelaVigente.Id  // vincula a tabela vigente no momento da entrada
            };

            _registroRepository.Adicionar(registro);
            TempData["Sucesso"] = $"Entrada do veículo {placa} registrada com sucesso.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult BuscarParaSaida(string placa)
        {
            if (string.IsNullOrEmpty(placa))
            {
                TempData["Erro"] = "Informe a placa do veículo.";
                return RedirectToAction("Index");
            }
            placa = placa.ToUpper().Trim();
            var registro = _registroRepository.BuscarVeiculoAbertoPorPlaca(placa);
            if (registro == null)
            {
                TempData["Erro"] = $"Veículo com a placa {placa} não foi encontrado no pátio.";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Saida", new { id = registro.Id });
        }

        [HttpGet]
        public IActionResult Saida(int id)
        {
            var registro = _registroRepository.BuscarPorId(id);
            if (registro == null)
                return NotFound();

            var agora = DateTime.Now;
            var tabela = _tabelaRepository.BuscarVigentePorData(registro.HorarioEntrada);

            if (tabela == null)
            {
                TempData["Erro"] = "Nenhuma tabela de preços vigente para a data de entrada do veículo.";
                return RedirectToAction("Index");
            }

            ViewBag.ValorCalculado = _calculadora.Calcular(registro.HorarioEntrada, agora, tabela);
            ViewBag.HorarioSaida = agora;
            ViewBag.Duracao = agora - registro.HorarioEntrada;

            return View(registro);
        }

        [HttpPost]
        public IActionResult ConfirmarSaida(int id)
        {
            var registro = _registroRepository.BuscarPorId(id);
            if (registro == null)
                return NotFound();

            var agora = DateTime.Now;
            var tabela = _tabelaRepository.BuscarVigentePorData(registro.HorarioEntrada);

            if (tabela == null)
            {
                TempData["Erro"] = "Nenhuma tabela de preços vigente para a data de entrada do veículo.";
                return RedirectToAction("Index");
            }

            registro.HorarioSaida = agora;
            registro.ValorPago = _calculadora.Calcular(registro.HorarioEntrada, agora, tabela);

            _registroRepository.Atualizar(registro);
            TempData["Sucesso"] = $"Saída do veículo {registro.Placa} registrada. Valor cobrado: R$ {registro.ValorPago:F2}";
            return RedirectToAction("Index");
        }
    }
}
