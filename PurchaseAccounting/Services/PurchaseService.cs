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
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .Include(p => p.Status)
                .Include(p => p.Responsible)
                .FirstOrDefault(p => p.Id == id);
        }

        public void Add(Purchase purchase)
        {
            purchase.Sum = purchase.Quantity * purchase.Price;
            _context.Purchases.Add(purchase);
            _context.SaveChanges();
        }

        public void Update(Purchase purchase)
        {
            purchase.Sum = purchase.Quantity * purchase.Price;
            _context.Entry(purchase).State = EntityState.Modified;

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new Exception("Запись была изменена другим пользователем. Обновите данные и повторите попытку.");
            }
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
    }
}