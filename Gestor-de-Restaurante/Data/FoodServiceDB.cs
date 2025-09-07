using Gestor_de_Restaurante.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Restaurante.Data
{
    public static class FoodServiceDB
    {
        public static List<Categoria> categorias { get; set; } = new List<Categoria>
        {
            new Categoria { Id = 1, Nombre = "Entradas" },
            new Categoria {Id = 2, Nombre = "Principales"},
            new Categoria {Id = 3, Nombre = "Postres"},
            new Categoria {Id = 4, Nombre = "bebidas"}
        };

        public static List<Platillo> Platillos{ get; set;} = new List<Platillo>
        {
            new Platillo {Id = 1, Nombre = "Carne Asada", Precio = 120.00m, Categoria = categorias[2] },
            new Platillo {Id = 2, Nombre = "Nachos", Precio = 35.00m, Categoria = categorias[1]},
            new Platillo {Id = 1, Nombre = "Pastel de Chocolate", Precio = 45.00m, Categoria = categorias[2] },
            new Platillo {Id = 2, Nombre = "Frappe", Precio = 38.00m, Categoria = categorias[1]},

        };

        public static List<Orden> Ordenes { get; set; } = new List<Orden>();
    }
}
