List<int> note = new List<int> {12, 20, 16, 5, 8, 7, 14, 18, 9, 10};


List<int> notesTrie = note.OrderBy(i => i).ToList();

double moyenne = note.Average();

int maximum = note.Max();

int minimum = note.Min();

List<int> reussites = note.Where(i => i >= 10).ToList();

int nbReussite = note.Count(i => i >= 10);

List<int> notesBonus = note.Select(i => Math.Min(i + 2, 20)).ToList();


Console.WriteLine(string.Join(", ", note));
Console.WriteLine(string.Join(", ", notesTrie));
Console.WriteLine($"Moyenne : {moyenne}");
Console.WriteLine(maximum);
Console.WriteLine(minimum);
Console.WriteLine(string.Join(", ", reussites));
Console.WriteLine(nbReussite);
Console.WriteLine(string.Join(", ", notesBonus));