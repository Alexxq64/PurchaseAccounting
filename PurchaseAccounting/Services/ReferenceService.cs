using System.Collections.Generic;
using System.Linq;
using PurchaseAccounting.Data;
using PurchaseAccounting.Models;

namespace PurchaseAccounting.Services
{
    public class ReferenceService : IReferenceService
    {
        private readonly AppDbContext _context;

        public ReferenceService()
        {
            _context = new AppDbContext();
        }

        public List<Supplier> GetSuppliers()
        {
            return _context.Suppliers.OrderBy(s => s.Name).ToList();
        }

        public List<Product> GetProducts()
        {
            return _context.Products.OrderBy(p => p.Name).ToList();
        }

        public List<Status> GetStatuses()
        {
            return _context.Statuses.OrderBy(s => s.Id).ToList();
        }

        public List<Employee> GetEmployees()
        {
            return _context.Employees.OrderBy(e => e.FullName).ToList();
        }
    }
}