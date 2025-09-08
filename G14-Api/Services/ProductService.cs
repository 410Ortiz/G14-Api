using G14_Api.Models;
using G14_Api.Repositories;

namespace G14_Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<ProductModel> _productRepository;

        public ProductService(IRepository<ProductModel> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductModel>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<ProductModel?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<ProductModel> CreateProductAsync(ProductModel product)
        {
            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();
            return product;
        }

        public async Task<bool> UpdateProductAsync(int id, ProductModel product)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
                return false;
            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
                return false;
            _productRepository.Delete(existingProduct);
            await _productRepository.SaveChangesAsync();
            return true;
        }
    }
}
