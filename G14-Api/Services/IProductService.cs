using G14_Api.Models;

namespace G14_Api.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductModel>> GetAllProductsAsync();
        Task<ProductModel?> GetProductByIdAsync(int id);
        Task<ProductModel> CreateProductAsync(ProductModel product);
        Task<bool> UpdateProductAsync(int id, ProductModel product);
        Task<bool> DeleteProductAsync(int id);
    }
}
