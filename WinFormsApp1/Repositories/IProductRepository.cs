using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface IProductRepository
    {
        void Add(Product product);
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Update(Product product);
        void Delete(int id);
    }
}