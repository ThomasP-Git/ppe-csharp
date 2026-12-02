Pile<int> piles = new Pile<int>();

piles.Empiler(1);
Console.WriteLine($"Nombre : " + piles.Nombre);
piles.Empiler(2);
Console.WriteLine($"Nombre : " + piles.Nombre);
piles.Empiler(3);
Console.WriteLine(piles.Afficher());

Console.WriteLine($"Nombre : " + piles.Nombre);
Console.WriteLine(piles.Depiler());
Console.WriteLine(piles.Depiler());
Console.WriteLine($"Nombre : " + piles.Nombre);
Pile<string> piless = new Pile<string>();

piless.Empiler("pm");
piless.Empiler("zpmd");
piless.Empiler("zpmdsr");
Console.WriteLine(piless.Sommet());
Console.WriteLine(piless.Nombre);
Console.WriteLine(piless.Afficher());


Pile<int> pilevide = new Pile<int>();
try
{
    pilevide.Depiler();
}
catch(InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

