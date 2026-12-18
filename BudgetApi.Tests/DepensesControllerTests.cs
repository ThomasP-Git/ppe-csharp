using BudgetApi.Controllers;
using BudgetApi.Data;
using BudgetApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BudgetApi.Tests;

public class DepenseControllerTests
{
    static BudgetContext CreerBase()
    {
        var connexion = new SqliteConnection("Data Source=:memory:");
        connexion.Open();
        var options = new DbContextOptionsBuilder<BudgetContext>().UseSqlite(connexion).Options;
        var db = new BudgetContext(options);
        db.Database.EnsureCreated();
        return db;    
    }

    [Fact]
    public void Create_enregistre_la_depense()
    {
        var db = CreerBase();
        var controleur = new DepensesController(db);

        controleur.Create(new DepenseInput { Libelle = "Resto", Montant = 20 });

        Assert.Equal(1, db.Depenses.Count());
    }

    [Fact]
    public void Delete_id_inconnu_renvoie_404()
    {
        var db = CreerBase();
        var controleur = new DepensesController(db);

        var reponse = controleur.Delete(1);

        Assert.IsType<NotFoundResult>(reponse.Result);
    }

    [Fact]
    public void Update_modifie_la_depense()
    {
        var db = CreerBase();
        var controleur = new DepensesController(db);
        controleur.Create(new DepenseInput { Libelle = "resot", Montant = 20});

        controleur.Update(1, new DepenseInput { Libelle = "cinema", Montant = 52});

        db.ChangeTracker.Clear();
        var depense = db.Depenses.First();
        Assert.Equal("cinema", depense.Libelle);
        Assert.Equal(52, depense.Montant);

    }
}

