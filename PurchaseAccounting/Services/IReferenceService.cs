using System.Collections.Generic;
using PurchaseAccounting.Models;

namespace PurchaseAccounting.Services
{
    public interface IReferenceService
    {
        List<Supplier> GetSuppliers();
        List<Product> GetProducts();
        List<Status> GetStatuses();
        List<Employee> GetEmployees();
        void AddSupplier(string name, string inn, string contactPerson, string phone);
        List<string> GetUnits();
        void AddProduct(string name, string unit);
        void AddEmployee(string fullName, string position);
        void AddStatus(string name);
    }
}