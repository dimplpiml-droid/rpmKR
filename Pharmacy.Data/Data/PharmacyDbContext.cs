using Microsoft.EntityFrameworkCore;
using Pharmacy.Data.Models;

namespace Pharmacy.Data.Data;

public class PharmacyDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supply> Supplies { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleItem> SaleItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=PharmacyDb;Username=postgres;Password=1234");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Medicine>()
            .HasOne(m => m.Category)
            .WithMany(c => c.Medicines)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supply>()
            .HasOne(s => s.Supplier)
            .WithMany(sup => sup.Supplies)
            .HasForeignKey(s => s.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supply>()
            .HasOne(s => s.Medicine)
            .WithMany(m => m.Supplies)
            .HasForeignKey(s => s.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Prescriptions)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Medicine)
            .WithMany(m => m.Prescriptions)
            .HasForeignKey(p => p.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Customer)
            .WithMany(c => c.Sales)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Sale)
            .WithMany(s => s.Items)
            .HasForeignKey(si => si.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Medicine)
            .WithMany(m => m.SaleItems)
            .HasForeignKey(si => si.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);


        var cat1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var cat2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var cat3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = cat1Id, Name = "Обезболивающие", Description = "Анальгетики и противовоспалительные средства" },
            new Category { Id = cat2Id, Name = "Антибиотики", Description = "Антибактериальные препараты системного действия" },
            new Category { Id = cat3Id, Name = "Витамины и БАДы", Description = "Витаминно-минеральные комплексы для иммунитета" }
        );

        modelBuilder.Entity<Medicine>().HasData(
            new Medicine { Id = Guid.Parse("44444444-4444-4444-4444-444444444441"), CategoryId = cat1Id, Name = "Нурофен 200мг", Veshchestvo = "Ибупрофен", Price = 350, Ostatok = 25, PoReceptu = false },
            new Medicine { Id = Guid.Parse("44444444-4444-4444-4444-444444444442"), CategoryId = cat1Id, Name = "Кеторол Экспресс", Veshchestvo = "Кеторолак", Price = 290, Ostatok = 15, PoReceptu = true },
            new Medicine { Id = Guid.Parse("44444444-4444-4444-4444-444444444443"), CategoryId = cat2Id, Name = "Амоксиклав 875+125мг", Veshchestvo = "Амоксициллин + Клавулановая кислота", Price = 680, Ostatok = 10, PoReceptu = true },
            new Medicine { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), CategoryId = cat2Id, Name = "Азитромицин 500мг", Veshchestvo = "Азитромицин", Price = 420, Ostatok = 8, PoReceptu = true },
            new Medicine { Id = Guid.Parse("44444444-4444-4444-4444-444444444445"), CategoryId = cat3Id, Name = "Компливит", Veshchestvo = "Поливитамины", Price = 310, Ostatok = 30, PoReceptu = false }
        );

        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = Guid.Parse("55555555-5555-5555-5555-555555555551"), Name = "ООО «ФармКомплект»", Inn = "7701234567", Phone = "+74951112233", Email = "orders@pharmkomplekt.ru" },
            new Supplier { Id = Guid.Parse("55555555-5555-5555-5555-555555555552"), Name = "АО «МедСнабПлюс»", Inn = "7809876543", Phone = "+78124445566", Email = "sales@medsnab.ru" }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = Guid.Parse("66666666-6666-6666-6666-666666666661"), FullName = "Иванов Сергей Петрович", Phone = "+79161234567", Email = "ivanov@example.com", HasDiscountCard = true },
            new Customer { Id = Guid.Parse("66666666-6666-6666-6666-666666666662"), FullName = "Соколова Мария Андреевна", Phone = "+79267654321", Email = "sokolova@example.com", HasDiscountCard = false }
        );
    }
}
