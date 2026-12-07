using System.Transactions;
using Microsoft.EntityFrameworkCore;

using var db = new BudgetContext();

Categorie courses = new Categorie {Nom = "Courses"};
db.Categories.Add(courses);
db.SaveChanges();
Categorie transport = new Categorie {Nom = "Transport"};
db.Categories.Add(transport);
db.SaveChanges();

Depense migros = new Depense {
    Montant = 5,
    Notes = "crevettes",
    Date = DateTime.Now, 
    Categorie = courses
    };
db.Depenses.Add(migros);
db.SaveChanges();

Depense tpg = new Depense {
    Montant = 50,
    Notes = "ticket",
    Date = DateTime.Now, 
    Categorie = transport
    };
db.Depenses.Add(tpg);
db.SaveChanges();

Depense micromania = new Depense {
    Montant = 500,
    Notes = "ps5",
    Date = DateTime.Now, 
    Categorie = courses
    };
db.Depenses.Add(micromania);
db.SaveChanges();

db.SaveChanges();

List<Depense> toutes = db.Depenses
        .Include(d => d.Categorie)
        .OrderBy(d => d.Montant)
        .ToList();


foreach (Depense d in toutes)
{
    Console.WriteLine($"{d.Notes} : {d.Montant} CHF {d.Categorie?.Nom}");
}


List<string> groupe = toutes.GroupBy(d => d.Categorie?.Nom)
        .Select(g => $"{g.Key} : {g.Sum(d => d.Montant)}")
        .ToList();

Console.WriteLine(string.Join("\n", groupe));
