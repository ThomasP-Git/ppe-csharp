public abstract class Personnage
{
    public string Nom {get; set;}= "";
    public int PV {get; set;} = 100;

    public Personnage(string nom)
    {
        Nom = nom;
        PV = 100;
    }

    public abstract string Attaquer();
}