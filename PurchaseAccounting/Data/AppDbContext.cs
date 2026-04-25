using Microsoft.EntityFrameworkCore;
using System.IO;
using PurchaseAccounting.Models;

namespace PurchaseAccounting.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Purchase> Purchases { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // База данных создаётся в папке с программой
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "purchases.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Уникальность номера закупки
            modelBuilder.Entity<Purchase>()
                .HasIndex(p => p.PurchaseNumber)
                .IsUnique();

            // Настройка RowVersion для оптимистической блокировки
            modelBuilder.Entity<Purchase>()
                .Property(p => p.RowVersion)
                .IsConcurrencyToken();

            // Настройка внешних ключей с защитой от каскадного удаления
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Product)
                .WithMany(pr => pr.Purchases)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Status)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Responsible)
                .WithMany(e => e.Purchases)
                .HasForeignKey(p => p.ResponsibleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Начальные данные: статусы
            modelBuilder.Entity<Status>().HasData(
                new Status { Id = 1, Name = "Оформлена" },
                new Status { Id = 2, Name = "Принята" },
                new Status { Id = 3, Name = "Отменена" }
            );

            // Начальные данные: тестовый поставщик
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, Name = "ООО Тестовый поставщик", INN = "1234567890" }
            );

            // Начальные данные: тестовый товар
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Тестовый товар", Unit = "шт" }
            );

            // Начальные данные: тестовый сотрудник
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FullName = "Иванов Иван Иванович", Position = "Кладовщик" }
            );

            // Начальные данные: администратор (пароль: admin123)
            // Хеш пароля admin123 = SHA256
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    FullName = "Администратор",
                    Role = "Admin",
                    IsActive = true
                }
            );
        }
    }
}