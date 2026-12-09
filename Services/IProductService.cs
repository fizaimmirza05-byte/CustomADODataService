
using CustomADODataService.Models;

namespace CustomADODataService.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(int id);

        Task<int> AddProductAsync(Product product);

        Task<bool> UpdateProductAsync(int id, Product product);

        Task<bool> DeleteProductAsync(int id);
    }
}
