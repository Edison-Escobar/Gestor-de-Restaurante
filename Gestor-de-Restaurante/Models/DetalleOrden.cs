using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Restaurante.Models
{
    public class DetalleOrden
    {
        public Platillo Platillo { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal
        {
            get { return Platillo.Precio * Cantidad; }
        }
    }
}
