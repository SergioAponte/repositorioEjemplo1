// See https://aka.ms/new-console-template for more information

using CsBase.fundamentals;

class Program
{
    static void Main()
    {
        var laptop = new Product("Laptop", 1200);
        WriteLine(laptop.GetDescription());
        var soporte = new ServiceProduct("Soporte Técnico", 300, 30);
        WriteLine(soporte.GetDescription());
        var producto = new Product("Mouse Gamer", 300);
        var productDto = ProductAdapter.ToDTO(producto);
        //WriteLine($"Producto: {productDto.name} - Precio: {productDto.price:C} - Code: {productDto.code}");

        //INYECCION DE DEPENDENCIAS

        ILabelService labelService = new LabelService();
        var manager = new ProductManager(labelService);
        var monitor = new Product("monitor", 300);
        var instalacion = new ServiceProduct("instalacion", 150, 20);
        manager.PrintLabel(monitor);
        manager.PrintLabel(instalacion);
    }
}
