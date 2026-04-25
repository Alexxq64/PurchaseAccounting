using System.Collections.Generic;
using PurchaseAccounting.Models;

namespace PurchaseAccounting.Services
{
    public interface IPurchaseService
    {
        List<Purchase> GetAll();
        Purchase? GetById(int id);
        void Add(Purchase purchase);
        void Update(Purchase purchase);
        void Delete(int id);
        List<PurchaseViewModel> GetAllViewModels();
    }
}