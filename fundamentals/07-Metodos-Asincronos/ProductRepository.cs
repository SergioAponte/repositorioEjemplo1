using CsBase.fundamentals;

public class ProductRepository
{
    public Product GetProducto(int id)
    {
        return new Product("Simulado", 300);
    }
}