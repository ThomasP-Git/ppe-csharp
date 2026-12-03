public class Depense
{
    public int Id{get; set; }
    public decimal Montant{get; set; }
    public string Notes{get; set; } = "";
    public DateTime Date{get; set; }
    public int CategorieId{get; set; }
    public Categorie? Categorie{get; set; }
}