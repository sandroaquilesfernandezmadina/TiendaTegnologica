using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TiendaTegnologica.Models
{
    public class Registro
    {
   
        public int idProducto { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public int idCategoria { get; set; }
        public string nombreCategoria { get; set; }
        public int cantidad { get; set; }
        public decimal monto { get { return precio * cantidad; } }

    }
}