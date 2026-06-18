using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Models
{
    public class LugarModel
    {
        public int Codigo { get; set; }

        [Required]
        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [Required]
        [DisplayName("Localidad")]
        public int CodPostal { get; set; }

        public List<SelectListItem> LocalidadesList { get; set; }

        public bool IsNew { get; set; }
    }

    public class LugarModelViewList
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string Localidad { get; set; }
    }

    public class LugarStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return Lugar.FindAllStatic()
                .Select(l => new SelectListItem { Text = l.Nombre, Value = l.Codigo.ToString() })
                .ToList();
        }
    }
}