using CsBase.fundamentals;

public class ProductAdapter
{
    public static ProductDto ToDTO(Product product)
    {
        return new ProductDto
        {
            name = product.Name ?? "sin nombre",
            price = product.Price,
            code = $"P-{product.id}-{product.UniqueCode.ToString().Substring(0, 8)}"
        };
    }
}