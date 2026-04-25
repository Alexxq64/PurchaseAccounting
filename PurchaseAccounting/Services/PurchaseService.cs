using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PurchaseAccounting.Data;
using PurchaseAccounting.Models;

namespace PurchaseAccounting.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly AppDbContext _context;

        public PurchaseService()
        {
            _context = new AppDbContext();
        }

        public List<Purchase> GetAll()
        {
            return _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .Include(p => p.Status)
                .Include(p => p.Responsible)
                .OrderByDescending(p => p.Date)
                .ToList();
        }

        public Purchase? GetById(int id)
        {
            return _context.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .Include(p => p.Status)
                .Include(p => p.Responsible)
                .FirstOrDefault(p => p.Id == id);
        }

        public void Add(Purchase purchase)
        {
            try
            {
                purchase.Sum = purchase.Quantity * purchase.Price;
                _context.Purchases.Add(purchase);
                _context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message;
                throw new Exception($"Ошибка сохранения: {inner}", ex);
            }
        }

        public void Update(Purchase purchase)
        {
            _context.Attach(purchase);
            _context.Entry(purchase).State = EntityState.Modified;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var purchase = _context.Purchases.Find(id);
            if (purchase != null)
            {
                _context.Purchases.Remove(purchase);
                _context.SaveChanges();
            }
        }

        public List<PurchaseViewModel> GetAllViewModels()
        {
            return _context.Purchases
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