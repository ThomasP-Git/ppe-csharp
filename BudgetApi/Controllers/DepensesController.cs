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

    public ActionResult<Depense> Create(Depense nouvelle)
    {
        nouvelle.Id = Depenses.Max(d => d.Id) + 1;
        Depenses.Add(nouvelle);
        return CreatedAtAction(nameof(GetById), new { id = nouvelle.Id }, nouvelle);
    }
    

    [HttpDelete("{supprimé}")]
    public ActionResult<Depense> Delete(int supprimé)
    {
        var id = Depenses.FirstOrDefault(d => d.Id == supprimé);
        if (id == null) return NotFound();
        else
        {
            Depenses.Remove(id);
        }
        return NoContent();
    }

    [HttpPut("{id}")]
    public ActionResult<Depense> Update(int id, Depense modifie)
    {
        var update = Depenses.FirstOrDefault(d => d.Id == id);
        if (update == null) return NotFound();
        else
        {
            update.Libelle = modifie.Libelle;
            update.Montant = modifie.Montant;
        }
        return NoContent();
    }
}