# PPE — C# / .NET

Mes exercices de C# faits pendant les semaines de PPE (Bachelor informatique).
Chaque dossier est un petit programme console, codé de zéro pour apprendre une notion.

| Dossier | Ce que j'ai appris |
|---|---|
| `TriRecherche` | listes, méthodes, boucles, tri à bulles, recherche linéaire et dichotomique |
| `StatsNotes` | LINQ : trier, filtrer, transformer, moyenne, max, min |
| `Classe` | classes, objets, constructeur, LINQ sur des objets (`GroupBy`) |
| `Jeu` | héritage, classe abstraite, interface, polymorphisme |
| `Banque` | exceptions (`throw`, `try / catch`, exception personnalisée), `record` |
| `Generiques` | classe générique `Pile<T>`, encapsulation |
| `PetitDej` | `async / await`, `Task`, `Task.WhenAll` |
| `BudgetData` | base de données SQLite avec Entity Framework Core (entités, relation 1-N, migration, LINQ `Include`) + requêtes SQL (`requetes.sql` : `SELECT`, `WHERE`, `JOIN`, `GROUP BY`) |
| `MiniDeploy` | appli console .NET Framework 4.8 : `App.config`, dossiers et fichiers (`Directory`, `Path`, `File`) |
| `MiniDeployNet10` | migration de `MiniDeploy` vers .NET 10 : NuGet, `appsettings.json`, `ProcessStartInfo` |
| `BudgetApi` | API ASP.NET Core : CRUD, EF Core + SQLite, injection de dépendances, DTO et validation |
| `BudgetApi.Tests` | tests automatiques xUnit : validation, contrôleur, base SQLite en mémoire |

## Notes de séance (HackMD)
- https://hackmd.io/@ThomasP-Git/H15xAI2k7l (30/11, listes et tri à bulles)
- https://hackmd.io/@ThomasP-Git/B1KX0Inyml (01/12, recherche dichotomique, LINQ, classes et interfaces)
- https://hackmd.io/@ThomasP-Git/BJDleOa17l (02/12, polymorphisme, exceptions, génériques et async)
- https://hackmd.io/@ThomasP-Git/rJDKIbex7e (03-04/12, SQL et Entity Framework Core)
- https://hackmd.io/@ThomasP-Git/ByUwO3ClQl (15/12, migration .NET)
- https://hackmd.io/@ThomasP-Git/B11kkAJbml (16/12, documentation d'une action de Task)
- https://hackmd.io/@ThomasP-Git/HyX8knfZml (17-18/12, API ASP.NET Core BudgetApi)


## Lancer un exercice
```bash
cd TriRecherche
dotnet run
```
