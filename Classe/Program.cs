
List<Eleve> listeE = new List<Eleve>{new Eleve ("Jean", 15, "EB"),
    new Eleve ("Louis", 17, "EB"), 
    new Eleve ("Jule", 7, "EA"), 
    new Eleve ("Claude", 12, "EB"), 
    new Eleve ("Pierre", 2, "EA"),
    new Eleve ("Maxo", 20, "EA")
    };
    
List<string> moyennesGroupes = listeE.GroupBy(e => e.Groupe)
    .Select(g => $"{g.Key} : {g.Average(e => e.Note)}")
    .ToList();


List<string> moyenne = listeE.Where(e => e.Note >= 10).Select(e => e.Nom).ToList();

List<string> eleves = listeE.Select(e => $"{e.Nom} {e.Note} {e.Groupe}").ToList();

Eleve meilleur = listeE.OrderByDescending(e => e.Note).First();

Console.WriteLine(string.Join(", ", eleves));
Console.WriteLine(string.Join(", ", moyenne));
Console.WriteLine($"Meilleur : {meilleur.Nom} : {meilleur.Note}/20");
Console.WriteLine(string.Join("\n", moyennesGroupes));


