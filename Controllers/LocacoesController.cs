using Microsoft.AspNetCore.Mvc;

namespace DriveNow.MVC.Controllers
{
    using DriveNow.MVC.Models;
    using DriveNow.MVC.Services;
    using Microsoft.AspNetCore.Mvc;

    public class LocacoesController : Controller
    {
        private readonly DriveNowApiService _apiService;

        public LocacoesController(DriveNowApiService apiService)
        {
            _apiService = apiService;
        }

        // GET: Nova Locação
        public async Task<IActionResult> Create()
        {
            ViewBag.Clientes = await _apiService.GetClientesAsync();
            ViewBag.Veiculos = await _apiService.GetVeiculosAsync();
            return View();
        }

        // POST: Criar Locação
        [HttpPost]
        public async Task<IActionResult> Create(Locacao locacao)
        {
            try
            {
                await _apiService.CriarLocacaoAsync(locacao);
                TempData["Success"] = "Locação criada com sucesso!";
                return RedirectToAction("Create");
            }
            catch (ApplicationException ex)
            {
                TempData["Error"] = ex.Message; // alerta do API, ex: veículo indisponível
                ViewBag.Clientes = await _apiService.GetClientesAsync();
                ViewBag.Veiculos = await _apiService.GetVeiculosAsync();
                return View(locacao);
            }
        }
    }
}
