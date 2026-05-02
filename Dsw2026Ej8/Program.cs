namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- PROBANDO PROBLEMA 1 ---");
            // Creamos el objeto de la clase parcial
            ProductHelper helper = new ProductHelper();
            // Llamamos al método y mostramos el resultado (la 'm' al final del número indica que es decimal)
            string resultado1 = helper.ObtenerEtiquetaProducto(101, "Teclado Mecánico", 25000.50m);
            Console.WriteLine(resultado1);
            Console.WriteLine();

            Console.WriteLine("--- PROBANDO PROBLEMA 2 ---");
            Problema2 p2 = new Problema2();
            string resultado2 = p2.CrearResumenVenta(202, "Mouse Inalámbrico", 3, 15000m);
            Console.WriteLine(resultado2);
            Console.WriteLine();

            Console.WriteLine("--- PROBANDO PROBLEMA 3 ---");
            // Primero creamos un producto de prueba y le damos una descripción inicial
            Product productoPrueba = new Product();
            productoPrueba.ModificarDescripcion("Monitor Original");

            Problema3 p3 = new Problema3();
            // Le pasamos un número cualquiera y nuestro producto de prueba
            string resultado3 = p3.CompararCopias(50, productoPrueba);
            Console.WriteLine(resultado3);
            Console.WriteLine();
        }
    }
}
