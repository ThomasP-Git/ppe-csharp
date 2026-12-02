Compte moncompte = new Compte("Jean");

moncompte.Deposer(100m);

Console.WriteLine($"Solde : {moncompte.Solde}");

try
{
    moncompte.Retirer(20m);
    Console.WriteLine($"Solde : {moncompte.Solde}");
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}
catch (SoldeInsuffisantException e)
{
    Console.WriteLine(e.Message);
}

try
{
    moncompte.Retirer(1000);
    Console.WriteLine($"Solde : {moncompte.Solde}");
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);

}
catch (SoldeInsuffisantException e)
{
    Console.WriteLine(e.Message);
}

try
{
    moncompte.Deposer(-50m);
    Console.WriteLine($"Solde : {moncompte.Solde}");
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);

}
catch (SoldeInsuffisantException e)
{
    Console.WriteLine(e.Message);
}

Console.WriteLine($"Solde : {moncompte.Solde}");

foreach (Transaction t in moncompte.Historique)
{
    Console.WriteLine(t);
}