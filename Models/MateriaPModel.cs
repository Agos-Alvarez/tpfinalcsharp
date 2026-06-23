using Nautilus.db;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace WebDemo.Models
{
    public class MateriaPModel
    {
        public int Codigo { get; set; }

        [Required(ErrorMessage = "La campana es obligatoria.")]
        [DisplayName("Campana de origen")]
        public int CodCamp { get; set; }

        [Required(ErrorMessage = "Indique la cantidad de cajones de langostino.")]
        [DisplayName("Cajones langostino")]
        [Range(0, 99999, ErrorMessage = "Valor invalido.")]
        public int CantCaj1 { get; set; }

        [Required(ErrorMessage = "Indique la cantidad de cajones de merluza.")]
        [DisplayName("Cajones merluza")]
        [Range(0, 99999, ErrorMessage = "Valor invalido.")]
        public int CantCaj2 { get; set; }

        public bool IsNew { get; set; }

        public List<SelectListItem> CampaniasList { get; set; }
    }

    public class MateriaPModelViewList
    {
        public int Codigo { get; set; }
        public string Campania { get; set; }
        public string Barco { get; set; }
        public int CantCaj1 { get; set; }
        public int CantCaj2 { get; set; }
    }

    public class MateriaPStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return MateriaP.FindAllStatic().Select(m =>
            {
                var barco = m.CampaniaObj != null && m.CampaniaObj.BarcoObj != null
                    ? m.CampaniaObj.BarcoObj.Nombre : "Camp. " + m.CodCamp;
                return new SelectListItem
                {
                    Text = string.Format("#{0} - {1} (L:{2} M:{3})", m.Codigo, barco, m.CantCaj1, m.CantCaj2),
                    Value = m.Codigo.ToString()
                };
            }).ToList();
        }
    }
}