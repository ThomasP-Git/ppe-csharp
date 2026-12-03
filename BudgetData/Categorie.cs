public class Categorie
{
    public int Id{get; set; }
    public string Nom{get; set; } = "";
    public List<Depense> Depenses{get; set; } = new List<Depense>(); 
}