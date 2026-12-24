
using Microsoft.AspNetCore.Mvc;
using ProductsMVCApi.Models;
using ProductMVCApi.Services;
namespace ProductMVCApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        List<Product> products=_productService.GetAllProducts();
        return Ok(products);
    }
}