List<Personnage> perso = new List<Personnage>{new Guerrier("Epeiste"),
    new Mage("Sage"),
    new Guerrier("Bersecker"),
    new Mage("Elementaliste")
    };

foreach (Personnage p in perso)
{
    Console.WriteLine(p.Attaquer());
}

foreach (ISoigneur p in perso.OfType<ISoigneur>())
{
    Console.WriteLine(p.Soigner());
}