using System;

namespace CsBase.fundamentals;

public interface IProduct
{
    void ApplyDisscount(decimal porcentaje);
    string GetDescription();
}
