using Microsoft.AspNetCore.Mvc;
using ValidacaoCadastroVeiculo.Models;

namespace ValidacaoCadastroVeiculo.Controllers;

public class VeiculoController : Controller
{
    // Mock inicial (placas já usadas no atributo PlacaUnica)
    private static List<VeiculoViewModel> Veiculos = new List<VeiculoViewModel>();

    
    [HttpGet]
    public IActionResult Index()
    {
        return View(Veiculos);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View(new VeiculoViewModel());
    }

    [HttpPost]
    public IActionResult Create(VeiculoViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Salvar no mock
        Veiculos.Add(model);

        ViewBag.Sucesso = "Veículo cadastrado com sucesso!";
        return View(new VeiculoViewModel());
    }
}