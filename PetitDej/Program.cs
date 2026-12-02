using System.Diagnostics;

var chrono = Stopwatch.StartNew();

Console.WriteLine(await FaireCafeAsync());
Console.WriteLine(await FairePainAsync());
Console.WriteLine(await FaireOeufAsync());

Console.WriteLine($"Temps : {chrono.Elapsed.TotalSeconds:F1} s");

chrono.Restart();

Task<string> tachecafe = FaireCafeAsync();
Task<string> tachepain = FairePainAsync();
Task<string> tacheoeuf = FaireOeufAsync();

await Task.WhenAll(tachecafe, tachepain, tacheoeuf);

Console.WriteLine(tachecafe.Result);
Console.WriteLine(tachepain.Result);
Console.WriteLine(tacheoeuf.Result);

Console.WriteLine($"Temps : {chrono.Elapsed.TotalSeconds:F1} s");


static async Task<string> FaireCafeAsync()
{
    await Task.Delay(2000);
    return "Café prêt";
}

static async Task<string> FairePainAsync()
{
    await Task.Delay(3000);
    return "Pain prêt";
}

static async Task<string> FaireOeufAsync()
{
    await Task.Delay(4500);
    return "Oeuf prêt";
}

