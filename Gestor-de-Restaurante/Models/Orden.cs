using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Restaurante.Models
{
    public class Orden
    {
        public int id { get; set; }

        public List<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();

        public decimal Total
        {
            get { return Detalles.Sum(d => d.Subtotal); }
        }
    }
}
