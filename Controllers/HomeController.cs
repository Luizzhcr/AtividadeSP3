using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {

        Cliente cliente1 = new Cliente(1, "Luiz", "111.111.111/60", "luiz1@email.com", "Lord1");
        Cliente cliente2 = new Cliente(2, "Luyz", "222.111.111/60", "luiz2@email.com", "Lord2");
        Cliente cliente3 = new Cliente(3, "Lwiz", "333.111.11/60", "luiz@3email.com", "Lord3");
         Cliente cliente4 = new Cliente(4, "Lwyz", "444.111.11/60", "luiz@4email.com", "Lord4");


        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
         listaClientes.Add(cliente4);

        ViewBag.listaClientes = listaClientes;


        Fornecedor fornecedor1 = new Fornecedor(1,"SENAI PET","111.111.1111/0001-01","senaipet@email.com");
        Fornecedor fornecedor2 = new Fornecedor(2,"SENAI PET2","222.111.1111/0001-01","senaipet2@email.com");
        

        List<Fornecedor> listaFornecedor = new List<Fornecedor>();
        listaFornecedor.Add(fornecedor1);
        listaFornecedor.Add(fornecedor2);

        ViewBag.listaFornecedor = listaFornecedor;

        
        return View(); 
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() 
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
     
    