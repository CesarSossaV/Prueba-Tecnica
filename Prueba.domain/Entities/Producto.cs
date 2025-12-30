using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba.Domain.Entities
{
    public class Producto
    {
        public int ProductoID { get; set; }
        public string Nombre{ get; set;}
        public decimal Precio { get; set; }
        public int Stock { get; set; }

    }
}
