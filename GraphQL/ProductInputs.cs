// GraphQL/ProductInputs.cs
namespace ProductGraphQLAPI.GraphQL
{
    public record CreateProductInput(
        string Nome,
        decimal Preco,
        string? Descricao
    );

    public record UpdateProductInput(
        string Nome,
        decimal Preco,
        string? Descricao
    );
}