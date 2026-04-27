using Microsoft.EntityFrameworkCore;
using PurchaseAccounting.Data;
using PurchaseAccounting.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace PurchaseAccounting.Services
{
    public class PurchaseService : IPurchaseService
    {
        // Удалено поле _context и конструктор - больше не нужны

        public List<Purchase> GetAll()
        {
            using var context = new AppDbContext();
            return context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .Include(p => p.Status)
                .Include(p => p.Responsible)
                .OrderByDescending(p => p.Date)
                .ToList();
        }

        public Purchase? GetById(int id)
        {
            using var context = new AppDbContext();
            var purchase = context.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .Include(p => p.Status)
                .Include(p => p.Responsible)
                .FirstOrDefault(p => p.Id == id);

            Debug.WriteLine($"[GetById] Id={id}, Загружен RowVersion={purchase?.RowVersion}");
            return purchase;
        }

        public void Add(Purchase purchase)
        {
            using var context = new AppDbContext();
            try
            {
                purchase.Sum = purchase.Quantity * purchase.Price;
                context.Purchases.Add(purchase);
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message;
                throw new Exception($"Ошибка сохранения: {inner}", ex);
            }
        }

        public void Update(Purchase purchase)
        {
            Debug.WriteLine($"[Update START] Передан Purchase.Id={purchase.Id}, Purchase.RowVersion={purchase.RowVersion}");

            using var context = new AppDbContext();
            var existing = context.Purchases.Find(purchase.Id);
            if (existing == null)
            {
                Debug.WriteLine($"[Update] existing == null, выход");
                return;
            }

            Debug.WriteLine($"[Update] Existing из БД: Id={existing.Id}, RowVersion={existing.RowVersion}");

            if (existing.RowVersion != purchase.RowVersion)
            {
                Debug.WriteLine($"[Update КОНФЛИКТ] existing.RowVersion={existing.RowVersion} != purchase.RowVersion={purchase.RowVersion}");
                throw new Exception("Запись была изменена другим пользователем.");
            }

            Debug.WriteLine($"[Update] Проверка пройдена, обновляем поля");

            existing.PurchaseNumber = purchase.PurchaseNumber;
            existing.Date = purchase.Date;
            existing.SupplierId = purchase.SupplierId;
            existing.ProductId = purchase.ProductId;
            existing.Quantity = purchase.Quantity;
            existing.Price = purchase.Price;
            existing.Sum = purchase.Quantity * purchase.Price;
            existing.StatusId = purchase.StatusId;
            existing.ResponsibleId = purchase.ResponsibleId;
            existing.Note = purchase.Note;

            existing.RowVersion++;
            Debug.WriteLine($"[Update] После инкремента existing.RowVersion={existing.RowVersion}");

            context.SaveChanges();
            Debug.WriteLine($"[Update] SaveChanges выполнен успешно");
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var purchase = context.Purchases.Find(id);
            if (purchase != null)
            {
                context.Purchases.Remove(purchase);
                context.SaveChanges();
            }
        }

        public List<PurchaseViewModel> GetAllViewModels()
        {
            using var context = new AppDbContext();
            return context.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .Include(p => p.Status)
                .Include(p => p.Responsible)
                .OrderByDescending(p => p.Date)
                .Select(p => new PurchaseViewModel
                {
                    Id = p.Id,
                    PurchaseNumber = p.PurchaseNumber,
                    Date = p.Date,
                    SupplierName = p.Supplier.Name,
                    ProductName = p.Product.Name,
                    Quantity = p.Quantity,
                    Price = p.Price,
                    Sum = p.Sum,
                    StatusName = p.Status.Name,
                    ResponsibleName = p.Responsible.FullName,
                    Note = p.Note ?? ""
                })
                .ToList();
        }
    }
}