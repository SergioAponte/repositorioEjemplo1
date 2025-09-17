using System;
namespace CsBase.fundamentals;

public class Product : IProduct
{
    public int id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public bool IsAvaible { get; set; }

    public DateTime CreateAt { get; set; }
    public Guid UniqueCode { get; set; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
        CreateAt = DateTime.Now;
        UniqueCode = Guid.NewGuid();
    }

    public void ApplyDisscount(decimal porcentaje)
    {
        var discounnt = Price * (porcentaje / 100);
        Price -= discounnt;
    }

    public virtual string GetDescription()
    {
        return $"{Name} - {Price:C}";
    }
}
class ServiceProduct : Product
{
    public int DurationInDays { get; set; }
    public ServiceProduct(string name, decimal price, int duration) : base(name, price)
    {
        DurationInDays = duration;
    }
    public override string GetDescription()
    {
        return $"{base.GetDescription()}- Duracion: {DurationInDays} Dias";
    }
}