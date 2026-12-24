using ProductsMVCApi.Models;


namespace ProductMVCApi.Services;

public interface IProductService
{
 
    List<Product> GetAllProducts();
    Product GetById(int id);
    bool Create(Product product);
    bool Update(int id, Product product);
    bool Delete(int id);
}
