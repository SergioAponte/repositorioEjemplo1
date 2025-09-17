using CsBase.fundamentals;

public class LabelService : ILabelService
{
    public string GenerateLabel(Product product)
    {
        return $"(Nombre: {product.Name} - Precio: {product.Price} - Codigo: {product.GetType().Name}- {product.GetHashCode()})";
    }
}