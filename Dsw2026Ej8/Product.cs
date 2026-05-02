using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Product
    {
        public string Description;

        public void ModificarDescripcion(string nuevaDescripcion)
        {
            this.Description = nuevaDescripcion;
        }
    }
}
