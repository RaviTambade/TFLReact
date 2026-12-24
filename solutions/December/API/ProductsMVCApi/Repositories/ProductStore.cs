using ProductsMVCApi.Models;

namespace ProductsMVCApi.Repositories;

using System.Text.Json;

public sealed class ProductStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public ProductStore(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, @"Data\products.json");
    }

    public List<Product> GetAll()
    {
        var products = Read();
        return products;
}

    public  Product  GetById (int id)
    {   
        var products = Read();
        return products.Find(product => product.Id == id);    
    }

    public  Product CreateAsync(ProductInput input)
    {  
            var products =Read();
            var id = products.Count == 0 ? 1 : products.Max(product => product.Id) + 1;
            var product = new Product(id, input.Name.Trim(), input.Quantity, input.Price);
            products.Add(product);
            return product;
    }
  
 

    public  Product  Update (int id, ProductInput input)
    {
        var products =Read();
        var index = products.FindIndex(product => product.Id == id);
        if (index == -1)
        {
            return null;
        }

        var updatedProduct = new Product(id, input.Name.Trim(), input.Quantity, input.Price);
        products[index] = updatedProduct;
        Write(products);
        return updatedProduct;
    }
         
    
    public bool  Delete (int id)
    {
        var products =Read();
        var removed = products.RemoveAll(product => product.Id == id) > 0;
        if (removed)
        {
            Write(products);
        }
        return removed;
    }
        

    private  List<Product> Read()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }
        using var stream = File.OpenRead(_filePath);
        return JsonSerializer.Deserialize<List<Product>>(stream, JsonOptions) ?? [];
    }

    private bool Write(List<Product> products)
    {
        var json = JsonSerializer.Serialize(products, JsonOptions);
          File.WriteAllText(_filePath, json);
        return true;
    }
}