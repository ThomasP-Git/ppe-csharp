using BudgetApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApi.Controllers;

[ApiController]
[Route("/api/[controller]")]

public class DepensesController : ControllerBase
{
    static List<Depense> Depenses = new List<Depense>()
    {
        new Depense {Id = 1, Libelle = "course", Montant = 45.5m},
        new Depense {Id = 2, Libelle = "claude", Montant = 74.0m},
        new Depense {Id = 3, Libelle = "play", Montant = 12.9m}
    };

    [HttpGet(Name = "GetDepenses")]

    public IEnumerable<Depense> Get()
    {
       return Depenses;
    }

    [HttpGet("{id}")]

    public ActionResult<Depense> GetById(int id)
    {
        var depense = Depenses.FirstOrDefault(d => d.Id == id);

        if(depense == null)
        {
            return NotFound();
        }
        return Ok(depense);
    }

    [HttpPost]

    public ActionResult Create( nouvelle)
    {
        nouvelle.Id = Depenses.Max(d => d.Id) + 1;
    }
    

}