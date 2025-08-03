using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TiendaTegnologica.Models
{
    public class Pedido
    {
        [Display(Name = "DNI Cliente")]
        public string dnicliente { get; set; }
        [Display(Name = "Nombre Cliente")]
        public string nomcliente { get; set; }
        [Display(Name = "Email Cliente")]
        public string emailcliente { get; set; }
        [Display(Name = "Teléfono")]
        public string fonocliente { get; set; } 
    }
}


