using System.Collections.Generic;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class ProductRepositoryStub : IProductRepository
    {
        public void Add(Product product) { }
        public void Delete(int id) { }
        public IEnumerable<Product> GetAll() => System.Array.Empty<Product>();
        public Product GetById(int id) => Product.CreateEntity(0, string.Empty, string.Empty);
        public void Update(Product product) { }
    }
}
