using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PCs>(opt =>
        {
            opt.HasKey(x => x.Id);
            opt.ToTable("PCs");
            opt.Property(x => x.Name).IsRequired().HasMaxLength(50);

        });
        
        modelBuilder.Entity<ComponentTypes>(opt =>
        {
            opt.HasKey(x => x.Id);
            opt.ToTable("ComponentTypes");
            opt.Property(x => x.Abbreviation).IsRequired().HasMaxLength(30);
            opt.Property(x => x.Name).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<ComponentManufacturers>(opt =>
        {
            opt.HasKey(x => x.Id);
            opt.ToTable("ComponentManufacturers");
            opt.Property(x => x.Abbreviation).IsRequired().HasMaxLength(30);
            opt.Property(x=>x.FullName).IsRequired().HasMaxLength(300);
            opt.Property(x => x.FoundationDate).HasColumnType("date");
        });
    }
    
}