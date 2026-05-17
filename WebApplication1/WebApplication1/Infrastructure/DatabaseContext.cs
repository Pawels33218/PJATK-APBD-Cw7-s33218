using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<PCs> PCs { get; set; }
    public DbSet<Components> Components { get; set; }
    public DbSet<PCComponents> PcComponents { get; set; }
    public DbSet<ComponentTypes> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturers> ComponentManufacturers { get; set; }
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
        
        modelBuilder.Entity<Components>(opt =>
        {
            opt.HasKey(x => x.Code);
            opt.ToTable("Components");
            opt.Property(x => x.Code).HasColumnType("char(10)");
            opt.Property(x => x.Name).IsRequired().HasMaxLength(300);
            opt.Property(x => x.Description).HasColumnType("nvarchar(max)");
            opt.HasOne(x => x.ComponentManufacturers)
                .WithMany(x => x.Component)
                .HasForeignKey(x => x.ComponentManufacturersId);
            opt.HasOne(x => x.ComponentTypes)
                .WithMany(x => x.Component)
                .HasForeignKey(x => x.ComponentTypesId);
        });

        modelBuilder.Entity<PCComponents>(opt =>
        {
            opt.HasKey(x => new { x.PCId, x.ComponentCode });
            opt.ToTable("PCComponents");
            opt.Property(x => x.ComponentCode).HasColumnType("char(10)");
            
            opt.HasOne(x=>x.PCs)
                .WithMany(x=>x.PCComponent)
                .HasForeignKey(x=>x.PCId);
            
            opt.HasOne(x => x.Components)
                .WithMany(x => x.PCComponent)
                .HasForeignKey(x => x.ComponentCode);

        });

        modelBuilder.Entity<ComponentTypes>().HasData(
            new ComponentTypes { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
            new ComponentTypes { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
            new ComponentTypes { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
        );
        modelBuilder.Entity<ComponentManufacturers>().HasData(
            new ComponentManufacturers { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturers { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = new DateTime(1993, 4, 5) },
            new ComponentManufacturers { Id = 3, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) }
        );
        modelBuilder.Entity<Components>().HasData(
            new Components { Code = "COMP000001", Name = "Ryzen 5 5600X", Description = "6-core, 12-thread CPU", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Components { Code = "COMP000002", Name = "RTX 3060", Description = "12GB GDDR6 GPU", ComponentManufacturersId = 2, ComponentTypesId = 2 },
            new Components { Code = "COMP000003", Name = "Core i5-12400F", Description = "6-core processor", ComponentManufacturersId = 3, ComponentTypesId = 1 }
        );
        modelBuilder.Entity<PCs>().HasData(
            new PCs { Id = 1, Name = "Gaming Beast X", Weight = 12.5, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new PCs { Id = 2, Name = "Office Mini Pro", Weight = 4.2, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new PCs { Id = 3, Name = "Home Multimedia", Weight = 8.0, Warranty = 24, CreatedAt = new DateTime(2026, 5, 10, 10, 0, 0), Stock = 3 }
        );
        modelBuilder.Entity<PCComponents>().HasData(
            new PCComponents { PCId = 1, ComponentCode = "COMP000001", Amount = 1 },
            new PCComponents { PCId = 1, ComponentCode = "COMP000002", Amount = 1 },
            new PCComponents { PCId = 2, ComponentCode = "COMP000003", Amount = 1 }
        );
    }
    
}