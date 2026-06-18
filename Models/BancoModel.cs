using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Models
{
    public class BancoModel
    {
        public int Codigo { get; set; }

        [Required]
        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [DisplayName("Dirección")]
        public string Direccion { get; set; }

        [DisplayName("Teléfono")]
        public string Telefono { get; set; }

        public bool IsNew { get; set; }
    }

    public class BancoModelViewList
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
    }

    public class BancoStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return Banco.FindAllStatic()
                .Select(b => new SelectListItem { Text = b.Nombre, Value = b.Codigo.ToString() })
                .ToList();
        }
    }
}