using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Models
{
    public class MedioPagoModel
    {
        public int Codigo { get; set; }

        [Required]
        [DisplayName("Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [DisplayName("Banco")]
        public int CodBanco { get; set; }

        public List<SelectListItem> BancosList { get; set; }

        public bool IsNew { get; set; }
    }

    public class MedioPagoModelViewList
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Banco { get; set; }
    }

    public class MedioPagoStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return MedioPago.FindAllStatic()
                .Select(m => new SelectListItem { Text = m.Descripcion, Value = m.Codigo.ToString() })
                .ToList();
        }
    }
}