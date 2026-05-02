using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int valorCopia = originalValue;
            valorCopia++;

            Product copiaProducto = product;

            copiaProducto.ModificarDescripcion("Copia modificada");

            return $"{originalValue}-{valorCopia}-{product.Description}";
        }
    }
}
