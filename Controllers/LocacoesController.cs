using Microsoft.AspNetCore.Mvc;
using DriveNow.MVC.Models;
using DriveNow.MVC.Services;

namespace DriveNow.MVC.Controllers
{
    public class LocacoesController : Controller
    {
        private readonly DriveNowApiService _apiService;

        public LocacoesController(DriveNowApiService apiService)
        {
            _apiService = apiService;
        }

        // GET: Locação (Create)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var clientes = await _apiService.GetClientesAsync();
            var veiculos = await _apiService.GetVeiculosAsync();

            ViewBag.Clientes = clientes;
            ViewBag.Veiculos = veiculos;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Locacao locacao, IFormFile FotoCliente, IFormFile FotoVeiculo)
        {
            try
            {
                // 📸 Salvar foto do cliente
                if (FotoCliente != null && FotoCliente.Length > 0)
                {
                    var nomeArquivo = Guid.NewGuid() + Path.GetExtension(FotoCliente.FileName);
                    var caminhoFisico = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagens", nomeArquivo);

                    Directory.CreateDirectory(Path.GetDirectoryName(caminhoFisico));

                    using (var stream = new FileStream(caminhoFisico, FileMode.Create))
                    {
                        await FotoCliente.CopyToAsync(stream);
                    }

                    locacao.FotoClienteCaminho = "/imagens/" + nomeArquivo;
                }

                // 📸 Salvar foto do veículo
                if (FotoVeiculo != null && FotoVeiculo.Length > 0)
                {
                    var nomeArquivo = Guid.NewGuid() + Path.GetExtension(FotoVeiculo.FileName);
                    var caminhoFisico = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagens", nomeArquivo);

                    Directory.CreateDirectory(Path.GetDirectoryName(caminhoFisico));

                    using (var stream = new FileStream(caminhoFisico, FileMode.Create))
                    {
                        await FotoVeiculo.CopyToAsync(stream);
                    }

                    locacao.FotoVeiculoCaminho = "/imagens/" + nomeArquivo;
                }

                // 🚀 Enviar para API
                await _apiService.CriarLocacaoAsync(locacao);

                TempData["Success"] = "Locação criada com sucesso!";
                return RedirectToAction(nameof(Create));
            }
            catch (ApplicationException ex)
            {
                TempData["Error"] = ex.Message;
                ViewBag.Clientes = await _apiService.GetClientesAsync();
                ViewBag.Veiculos = await _apiService.GetVeiculosAsync();
                return View(locacao);
            }
        }
    }
}