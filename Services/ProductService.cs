// Services/ProductService.cs
using ProductGraphQLAPI.Models;

namespace ProductGraphQLAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products;
        private int _nextId = 4;

        public ProductService()
        {
            // Dados iniciais
            _products = new List<Product>
            {
                new Product { Id = 1, Nome = "Notebook", Preco = 2500.00m, Descricao = "Notebook Gamer" },
                new Product { Id = 2, Nome = "Mouse", Preco = 50.00m, Descricao = "Mouse Óptico" },
                new Product { Id = 3, Nome = "Teclado", Preco = 120.00m, Descricao = "Teclado Mecânico" }
            };
        }

        public Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return Task.FromResult(_products.AsEnumerable());
        }

        public Task<Product?> GetProductByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<Product> CreateProductAsync(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return Task.FromResult(product);
        }

        public Task<Product?> UpdateProductAsync(int id, Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
                return Task.FromResult<Product?>(null);

            existingProduct.Nome = product.Nome;
            existingProduct.Preco = product.Preco;
            existingProduct.Descricao = product.Descricao;

            return Task.FromResult<Product?>(existingProduct);
        }

        public Task<bool> DeleteProductAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Task.FromResult(false);

            _products.Remove(product);
            return Task.FromResult(true);
        }
    }
}