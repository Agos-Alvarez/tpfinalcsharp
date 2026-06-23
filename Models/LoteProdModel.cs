using Nautilus.db;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace WebDemo.Models
{
    public class LoteProdModel
    {
        public int Codigo { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DisplayName("Fecha de procesamiento")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La materia prima es obligatoria.")]
        [DisplayName("Materia prima")]
        public int CodMateria { get; set; }

        public bool IsNew { get; set; }

        public List<SelectListItem> MateriaPList { get; set; }
    }

    public class LoteProdModelViewList
    {
        public int Codigo { get; set; }
        public string Fecha { get; set; }
        public string MateriaP { get; set; }
        public string Barco { get; set; }
    }

    public class LoteProdStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return LoteProd.FindAllStatic().Select(l =>
            {
                var barco = l.MateriaPObj != null && l.MateriaPObj.CampaniaObj != null
                    && l.MateriaPObj.CampaniaObj.BarcoObj != null
                    ? l.MateriaPObj.CampaniaObj.BarcoObj.Nombre : "MP " + l.CodMateria;
                return new SelectListItem
                {
                    Text = string.Format("#{0} - {1} ({2:dd/MM/yyyy})", l.Codigo, barco, l.Fecha),
                    Value = l.Codigo.ToString()
                };
            }).ToList();
        }
    }
}