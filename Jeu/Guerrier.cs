public class Guerrier(string nom): Personnage(nom)
{
    public override string Attaquer()
    {
        return $"{Nom} a donné un coup d'épée";
    }
}
