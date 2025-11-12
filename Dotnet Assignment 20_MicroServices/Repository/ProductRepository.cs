using Dotnet_Assignment_20_MicroServices.Models;
using static Dotnet_Assignment_20_MicroServices.Repository.ProductRepository;

namespace Dotnet_Assignment_20_MicroServices.Repository
{
    public class ProductRepository:IProductRepo
    {
        private static readonly List<Product> Products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price = 1200 },
        new Product { Id = 2, Name = "Phone", Price = 800 },
        new Product{Id=3,Name="Chocolate",Price=90}
    };

        public IEnumerable<Product> GetAll()
        {
            return Products;
        }
            public Product? GetById(int id) {
            return Products.FirstOrDefault(p => p.Id == id);
        }

            public Product Create(Product product)
            {
                
                Products.Add(product);
                return product;
            }

            public void Update(Product product)
            {
                var existing = Products.FirstOrDefault(p => p.Id == product.Id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Price = product.Price;
                }
            }

            public void Delete(int id)
            {
                var product = Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                    Products.Remove(product);
            }
        }

    }
