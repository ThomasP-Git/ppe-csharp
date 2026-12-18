using System.ComponentModel.DataAnnotations;

namespace BudgetApi.Models;

public class DepenseInput
{
    [Required, StringLength(100)]
    public string Libelle { get; set; } = "";

    [Range(0.01, 10000)]
    public decimal Montant { get; set; }
}