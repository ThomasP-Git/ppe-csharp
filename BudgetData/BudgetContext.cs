using Microsoft.EntityFrameworkCore;

public class BudgetContext : DbContext
{
    public DbSet<Categorie> Categories{get; set;}
    public DbSet<Depense> Depenses{get; set;}

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=budget.db");
    }

}