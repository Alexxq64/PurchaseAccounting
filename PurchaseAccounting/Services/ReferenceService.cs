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

        public void AddSupplier(string name, string inn, string contactPerson, string phone)
        {
            var supplier = new Supplier
            {
                Name = name,
                INN = inn ?? "",
                ContactPerson = contactPerson ?? "",
                Phone = phone ?? ""
            };
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
        }

        public List<string> GetUnits()
        {
            return new List<string> { "шт", "кг", "м", "л", "час" };
        }

        public void AddProduct(string name, string unit)
        {
            var product = new Product
            {
                Name = name,
                Unit = unit
            };
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void AddEmployee(string fullName, string position)
        {
            var employee = new Employee
            {
                FullName = fullName,
                Position = position ?? ""
            };
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void AddStatus(string name)
        {
            var status = new Status
            {
                Name = name
            };
            _context.Statuses.Add(status);
            _context.SaveChanges();
        }

    }
}