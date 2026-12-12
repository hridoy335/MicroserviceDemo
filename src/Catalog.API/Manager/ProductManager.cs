using Catalog.API.Interfaces.Manager;
using Catalog.API.Interfaces.Repository;
using Catalog.API.Models;
using Catalog.API.Repository;
using MongoRepo.Manager;

namespace Catalog.API.Manager
{
    public class ProductManager : CommonManager<Product>, IProductManager
    {

        public ProductManager(): base(new ProductRepository())
        {
        }

        public List<Product> GetProductsByCategory(string categoryName)
        {
            return GetAll().Where(x => x.Category == categoryName).ToList();
        }
    }
}
