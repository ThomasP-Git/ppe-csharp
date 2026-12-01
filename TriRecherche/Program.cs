using System;
using System.Linq;


List<int> nombres = new List<int> {1, 5 ,6 ,84, 12, 74, 21, 16};

int cherche = 5;


Console.WriteLine(string.Join(", ", nombres));
TriManuel(nombres);
Console.WriteLine(string.Join(", ", nombres));
Console.WriteLine($"le nombre recherché est {cherche} ");
Console.WriteLine($"sa place est {RechercheNb(nombres, cherche)}");
Console.WriteLine($"Quel coté {ReRecherche(nombres, cherche)}");


static void TriManuel(List<int> nombres)
{
    for (int i = 0; i < nombres.Count ;i++)
    {
        for (int j = 0; j < nombres.Count - 1; j++)
        {
            if (nombres[j] > nombres[j+1])
            {
                int tempo = nombres[j];
                nombres[j] = nombres[j+1];
                nombres[j+1] = tempo;
            }
        }
    }
}

static int RechercheNb(List<int> nombres, int cherche)
{
    for (int i = 0; i < nombres.Count; i++)
    {
        if (nombres[i] == cherche)
        {
            return i;
        }
    }
    return -1;
}

static int ReRecherche(List<int> nombres, int cherche)
{
    int debut = 0;
    int fin = nombres.Count - 1;
    
    while(debut <= fin)
    {
        int milieu = (debut+fin)/2;
        
        if (nombres[milieu] == cherche) return milieu;
        else if (cherche < nombres[milieu])
        {
            fin = milieu - 1;
        } 
        else
        {
            debut = milieu + 1;
        }
    }
    return -1;
}