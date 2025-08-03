using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TiendaTegnologica.Models
{
    public class Producto
    {

        [Display(Name = "Código del Producto")]
        public int idProducto { get; set; }
        [Display(Name = "Nombre")]
        public string nombre { get; set; }
        [Display(Name = "descripcion")]
        public string descripcion { get; set; }
        [Display(Name = "Precio")]
        public decimal precio{ get; set; }
        [Display(Name = "Stock")]
        public int stock { get; set; }
        public int idCategoria { get; set; }
        [Display(Name = "Categoria")]
        public string nombreCategoria { get; set; }
    }
}