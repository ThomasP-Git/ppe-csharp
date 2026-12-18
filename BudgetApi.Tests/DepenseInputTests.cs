using System.ComponentModel.DataAnnotations;
using BudgetApi.Models;

namespace BudgetApi.Tests;

public class DepenseInputTests
{
    static bool EstValide(DepenseInput input)
    {
        return Validator.TryValidateObject(input, new ValidationContext(input), null, true);
    }

    [Fact]
    public void Montant_negatif_est_refuse()
    {
        var input = new DepenseInput { Libelle = "Resto", Montant = -10};

        bool resultat = EstValide(input);

        Assert.False(resultat);
    }

    [Fact]
    public void Montant_trop()
    {
        var input = new DepenseInput { Libelle = "Course", Montant = 2000000};

        bool resultat = EstValide(input);

        Assert.False(resultat);
    }

    [Fact]
    public void Montant_accepte()
    {
        var input = new DepenseInput { Libelle = "voiture", Montant = 1000};

        bool resultat = EstValide(input);

        Assert.True(resultat);
    }

    [Fact]
    public void Montant_refuse()
    {
        var input = new DepenseInput { Libelle = "", Montant = 10};

        bool resultat = EstValide(input);

        Assert.False(resultat);
    }
}