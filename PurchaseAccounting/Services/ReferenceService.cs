using Microsoft.EntityFrameworkCore;
using PurchaseAccounting.Data;
using PurchaseAccounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace PurchaseAccounting.Services
{
    public class ReferenceService : IReferenceService
    {
        private readonly AppDbContext _context;

        public ReferenceService()
        {
            _context = new AppDbContext();
        }

        // Suppliers
        public List<Supplier> GetSuppliers()
        {
            return _context.Suppliers.OrderBy(s => s.Name).ToList();
        }

        public Supplier GetSupplierById(int id)
        {
            return _context.Suppliers.Find(id);
        }

        public void AddSupplier(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
        }

        public void UpdateSupplier(Supplier supplier)
        {
            _context.Entry(supplier).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteSupplier(int id)
        {
            var supplier = _context.Suppliers.Find(id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                _context.SaveChanges();
            }
        }

        // Products
        public List<Product> GetProducts()
        {
            return _context.Products.OrderBy(p => p.Name).ToList();
        }

        public Product GetProductById(int id)
        {
            return _context.Products.Find(id);
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            _context.Entry(product).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public List<string> GetUnits()
        {
            return new List<string> { "шт", "кг", "м", "л", "час" };
        }

        // Employees
        public List<Employee> GetEmployees()
        {
            return _context.Employees.OrderBy(e => e.FullName).ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            return _context.Employees.Find(id);
        }

        public void AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }

        // Statuses
        public List<Status> GetStatuses()
        {
            return _context.Statuses.OrderBy(s => s.Id).ToList();
        }

        public Status GetStatusById(int id)
        {
            return _context.Statuses.Find(id);
        }

        public void AddStatus(Status status)
        {
            _context.Statuses.Add(status);
            _context.SaveChanges();
        }

        public void UpdateStatus(Status status)
        {
            _context.Entry(status).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteStatus(int id)
        {
            var status = _context.Statuses.Find(id);
            if (status != null)
            {
                _context.Statuses.Remove(status);
                _context.SaveChanges();
            }
        }

        // Users
        public List<User> GetUsers()
        {
            return _context.Users.ToList();
        }

        public User GetUserById(int id)
        {
            return _context.Users.Find(id);
        }

        public User GetCurrentUser()
        {
            return _context.Users.FirstOrDefault(u => u.Role == "Admin");
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateUser(User user)
        {
            _context.Entry(user).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}