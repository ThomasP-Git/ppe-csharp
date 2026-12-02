public class Compte
{
    public string Titulaire{get; set;} ="";
    public decimal Solde{get; set;} = 0;
    public List<Transaction> Historique{get; set;} = new List<Transaction>();   

    public Compte(string titulaire)
    {
            Titulaire = titulaire;
    }

    public void Deposer(decimal montant)
    {
        if (montant <= 0)
        {
            throw new ArgumentException("Montant invalide");
        }
        Solde = Solde + montant;
        Historique.Add(new Transaction("Depot", montant, DateTime.Now));
    }

    public void Retirer(decimal montant)
    {
        if (montant <= 0)
        {   
            throw new ArgumentException("Montant invalide");
        }
        if (montant > Solde)
        {
            throw new SoldeInsuffisantException("Solde insuffisant");
        }
        Solde = Solde - montant;
        Historique.Add(new Transaction("Retrait", montant, DateTime.Now));
    }
}