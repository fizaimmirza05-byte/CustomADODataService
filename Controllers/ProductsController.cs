
using CustomADODataService.Models;
using CustomADODataService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomADODataService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound("Product not found.");

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            int id = await _productService.AddProductAsync(product);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id },
                product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id, Product product)
        {
            bool updated = await _productService.UpdateProductAsync(
                id, product);

            if (!updated)
                return NotFound("Product not found.");

            return Ok("Product updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            bool deleted = await _productService.DeleteProductAsync(id);

            if (!deleted)
                return NotFound("Product not found.");

            return Ok("Product deleted successfully.");
        }
    }
}
