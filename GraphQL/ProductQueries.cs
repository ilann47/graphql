// GraphQL/ProductQueries.cs
using ProductGraphQLAPI.Models;
using ProductGraphQLAPI.Services;

namespace ProductGraphQLAPI.GraphQL
{
    public class ProductQueries
    {
        /// <summary>
        /// Buscar todos os produtos
        /// </summary>
        public async Task<IEnumerable<Product>> GetProducts([Service] IProductService productService)
        {
            return await productService.GetAllProductsAsync();
        }

        /// <summary>
        /// Buscar produto por ID
        /// </summary>
        public async Task<Product?> GetProduct(int id, [Service] IProductService productService)
        {
            return await productService.GetProductByIdAsync(id);
        }

        /// <summary>
        /// Buscar produtos por faixa de preço
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsByPriceRange(
            decimal minPrice, 
            decimal maxPrice, 
            [Service] IProductService productService)
        {
            var products = await productService.GetAllProductsAsync();
            return products.Where(p => p.Preco >= minPrice && p.Preco <= maxPrice);
        }

        /// <summary>
        /// Buscar produtos por nome (contém)
        /// </summary>
        public async Task<IEnumerable<Product>> SearchProducts(
            string searchTerm, 
            [Service] IProductService productService)
        {
            var products = await productService.GetAllProductsAsync();
            return products.Where(p => 
                p.Nome.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Descricao.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }
    }
}