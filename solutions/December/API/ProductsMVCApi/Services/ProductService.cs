using ProductsMVCApi.Models;
namespace ProductMVCApi.Services;
public class ProductService:IProductService
{

    public ProductService()
    {
        
    }
    public List<Product> GetAllProducts()
    {
        List<Product> products=new List<Product>();
        products.Add(new Product(12,"Rose",114,4));
        products.Add(new Product(13,"Lotus",324,10));
        products.Add(new Product(14,"Lily",34,5));
        products.Add(new Product(15,"Jasmine",374,1));
        products.Add(new Product(16,"Gerbera",634,24));
        return products;
        
    }
   public  Product GetById(int id)
    {
        return new Product(12,"Rose",34,4);
    }
   public  bool Create(Product product)
    {
        return false;
        
    }

   public bool Update(int id, Product product)
    {
        return false;
    }
   public bool Delete(int id)
    {
        return false;
    }

}
