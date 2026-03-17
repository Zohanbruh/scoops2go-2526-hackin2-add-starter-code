using api.Dtos;
using api.Services.Provided;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public ActionResult<List<ProductDTO>> GetAllProducts()
    {
        return Ok(_productService.GetProducts());
    }

    [HttpGet("{id}")]
    public ActionResult<ProductDTO> GetProductById(long id)
    {
        var product = _productService.GetProductById(id);
        return Ok(product);
    }
}
