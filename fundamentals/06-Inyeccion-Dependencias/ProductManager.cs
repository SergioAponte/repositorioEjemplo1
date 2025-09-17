using CsBase.fundamentals;

public class ProductManager
{
    private readonly ILabelService _labelservice;
    public ProductManager(ILabelService labelService)
    {
        _labelservice = labelService;
    }

    public void PrintLabel(Product product)
    {
        var label = _labelservice.GenerateLabel(product);
        WriteLine(label);
    }
}