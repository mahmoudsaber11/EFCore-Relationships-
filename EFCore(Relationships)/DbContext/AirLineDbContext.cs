namespace EFCore_Relationships_.DbContext;

using EFCore_Relationships_.Entity;
using Microsoft.EntityFrameworkCore;

public class AirLineDbContext : DbContext
{
    public AirLineDbContext() : base()
    {
    }

    protected override  void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(connectionString: "Server = DESKTOP-88L0206\\SQLEXPRESS02; DataBase = AirLineDb ; Trusted_Connection = True; TrustServerCertificate= True");
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AirCraft>()
            .HasOne(a => a.AirLine)
            .WithMany(a => a.AirCrafts)
            .HasForeignKey(a => a.AirLineId);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.AirLine)
            .WithMany(e => e.EmployeessWorks)
            .HasForeignKey(e => e.AirLineId);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.AirLine)
            .WithMany(t => t.Transactions)
            .HasForeignKey(t => t.AirLineId);
    
        modelBuilder.Entity<AirCraft>().OwnsOne(a => a.Crew);
        modelBuilder.Entity<Employee>().OwnsOne(e => e.BirthDay);
    }
    public DbSet<AirCraft> AirCrafts { get; set; } 
    public DbSet<AirLine> AirLines { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public  DbSet<Employee> Employees { get; set; }
    public DbSet<Crew> crews { get; set; }
    public DbSet<Route> routes { get; set; }
    public DbSet<Assigned> assigneds { get; set; }

}
