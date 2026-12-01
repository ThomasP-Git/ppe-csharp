public class Mage(string nom) : Personnage(nom), ISoigneur
{
    public string Soigner()
    {
        return $"{Nom} a heal";
    }

    public override string Attaquer()
    {
        return $"{Nom} a lancé un sort";
    }
}