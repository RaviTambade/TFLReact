namespace ProductsMVCApi.Models;

public  class Product{
    public int Id{get;set;}
    public string Name{get;set;}
    public int Quantity{get;set;}
    public  decimal Price{get;set;}

    public Product(int id,string name,int quantity,decimal price)
    {
        this.Id=id;
        this.Name=name;
        this.Price=price;
        this.Quantity=quantity;
    }
}

public sealed class ProductInput
{
    public string Name{get;set;}
    public int Quantity{get;set;}
    public decimal Price{get;set;}
}
