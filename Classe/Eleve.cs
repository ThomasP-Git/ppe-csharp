class Eleve
{
    public string Nom {get; set;} = "";
    public int Note {get; set; } = 5;
    public string Groupe {get; set; }= "";


    public Eleve(string nom, int note,string groupe)
    {
        Nom = nom;
        Note = note;
        Groupe = groupe;
    }


}