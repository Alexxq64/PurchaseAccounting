using PurchaseAccounting.Models;

public interface IReferenceService
{
    // Suppliers
    List<Supplier> GetSuppliers();
    Supplier GetSupplierById(int id);
    void AddSupplier(Supplier supplier);
    void UpdateSupplier(Supplier supplier);
    void DeleteSupplier(int id);

    // Products
    List<Product> GetProducts();
    Product GetProductById(int id);
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
    List<string> GetUnits();

    // Employees
    List<Employee> GetEmployees();
    Employee GetEmployeeById(int id);
    void AddEmployee(Employee employee);
    void UpdateEmployee(Employee employee);
    void DeleteEmployee(int id);

    // Statuses
    List<Status> GetStatuses();
    Status GetStatusById(int id);
    void AddStatus(Status status);
    void UpdateStatus(Status status);
    void DeleteStatus(int id);

    // Users
    List<User> GetUsers();
    User GetUserById(int id);
    User GetCurrentUser();
    void AddUser(User user);
    void UpdateUser(User user);
    void DeleteUser(int id);
}