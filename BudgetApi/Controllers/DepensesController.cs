using BudgetApi.Data;
using BudgetApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApi.Controllers;

[ApiController]
[Route("/api/[controller]")]

public class DepensesController : ControllerBase
{
    private readonly BudgetContext _db;

    public DepensesController(BudgetContext db)
    {
        _db = db;
    }

    [HttpGet(Name = "GetDepenses")]

    public IEnumerable<Depense> Get()
    {
       return _db.Depenses;
    }

    [HttpGet("{id}")]

    public ActionResult<Depense> GetById(int id)
    {
        var depense = _db.Depenses.FirstOrDefault(d => d.Id == id);

        if(depense == null)
        {
            return NotFound();
        }
        return Ok(depense);
    }

    [HttpPost]

    public ActionResult<Depense> Create(DepenseInput input)
    {
        var nouvelle = new Depense { Libelle = input.Libelle, Montant = input.Montant};
        _db.Depenses.Add(nouvelle);
        _db.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = nouvelle.Id }, nouvelle);
    }
    

    [HttpDelete("{supprimé}")]
    public ActionResult<Depense> Delete(int supprimé)
    {
        var id = _db.Depenses.FirstOrDefault(d => d.Id == supprimé);
        if (id == null) return NotFound();
        else
        {
            _db.Depenses.Remove(id);
            _db.SaveChanges();
        }
        return NoContent();
    }

    [HttpPut("{id}")]
    public ActionResult<Depense> Update(int id, DepenseInput modifie)
    {
        var update = _db.Depenses.FirstOrDefault(d => d.Id == id);
        if (update == null) return NotFound();
        else
        {
            update.Libelle = modifie.Libelle;
            update.Montant = modifie.Montant;
            _db.SaveChanges();
        }
        return NoContent();
    }
}