using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IVA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productos = new List<Producto>
            {
                new Producto("Arroz", 22.50m, true),
                new Producto("Leche", 18.00m, true),
                new Producto("Pan", 12.75m, false),
                new Producto("Café", 35.90m, true),
                new Producto("Sal", 9.25m, false),
            };

            var ordenados = productos
                .OrderByDescending(p => p.PrecioFinal())
                .ToList();

            Console.WriteLine("Listado de productos (precio final, de mayor a menor):");
            foreach (var p in ordenados)
            {
                Console.WriteLine(p);
            }

            var mayor = ordenados.First();
            Console.WriteLine();
            Console.WriteLine("Producto con el precio mayor:");
            Console.WriteLine(mayor);

            Console.ReadKey();
        }
    }
}
