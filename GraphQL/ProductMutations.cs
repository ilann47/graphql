// GraphQL/ProductMutations.cs
using ProductGraphQLAPI.Models;
using ProductGraphQLAPI.Services;

namespace ProductGraphQLAPI.GraphQL
{
    public class ProductMutations
    {
        /// <summary>
        /// Criar novo produto
        /// </summary>
        public async Task<Product> CreateProduct(
            CreateProductInput input, 
            [Service] IProductService productService)
        {
            // Validação
            if (string.IsNullOrWhiteSpace(input.Nome))
                throw new GraphQLException("Nome é obrigatório");
            
            if (input.Preco <= 0)
                throw new GraphQLException("Preço deve ser maior que zero");

            var product = new Product
            {
                Nome = input.Nome,
                Preco = input.Preco,
                Descricao = input.Descricao ?? string.Empty
            };

            return await productService.CreateProductAsync(product);
        }

        /// <summary>
        /// Atualizar produto existente
        /// </summary>
        public async Task<Product> UpdateProduct(
            int id, 
            UpdateProductInput input, 
            [Service] IProductService productService)
        {
            // Validação
            if (string.IsNullOrWhiteSpace(input.Nome))
                throw new GraphQLException("Nome é obrigatório");
            
            if (input.Preco <= 0)
                throw new GraphQLException("Preço deve ser maior que zero");

            var product = new Product
            {
                Nome = input.Nome,
                Preco = input.Preco,
                Descricao = input.Descricao ?? string.Empty
            };

            var updatedProduct = await productService.UpdateProductAsync(id, product);
            
            if (updatedProduct == null)
                throw new GraphQLException($"Produto com ID {id} não encontrado");

            return updatedProduct;
        }

        /// <summary>
        /// Deletar produto
        /// </summary>
        public async Task<bool> DeleteProduct(
            int id, 
            [Service] IProductService productService)
        {
            var deleted = await productService.DeleteProductAsync(id);
            
            if (!deleted)
                throw new GraphQLException($"Produto com ID {id} não encontrado");

            return deleted;
        }
    }
}