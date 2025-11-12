using Dotnet_Assignment_20_MicroServices.Models;

namespace Dotnet_Assignment_20_MicroServices.Repository
{
    public interface IProductRepo
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        Product Create(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
