using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IVA
{
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public bool AplicaIVA { get; set; }

        public Producto(string nombre, decimal precio, bool aplicaIVA)
        {
            Nombre = nombre;
            Precio = precio;
            AplicaIVA = aplicaIVA;
        }

        public decimal PrecioFinal(decimal tasaIVA = 0.15m)
        {
            return AplicaIVA ? Precio * (1m + tasaIVA) : Precio;
        }

        public override string ToString()
        {
            return $"{Nombre} : Base: {Precio:0.00} : IVA: {(AplicaIVA ? "Sí" : "No")} : Final: {PrecioFinal():0.00}";
        }
    }
}