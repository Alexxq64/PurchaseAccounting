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
    }
}