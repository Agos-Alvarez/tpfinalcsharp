using Nautilus.db;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace WebDemo.Models
{
    public class ActaInspModel
    {
        public int Codigo { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DisplayName("Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La campana es obligatoria.")]
        [DisplayName("Campana")]
        public int CodCamp { get; set; }

        [Required(ErrorMessage = "El inspector es obligatorio.")]
        [DisplayName("Inspector")]
        public int MatInspector { get; set; }

        [Required(ErrorMessage = "Las observaciones son obligatorias.")]
        [DisplayName("Tipo / Observaciones")]
        [StringLength(120, ErrorMessage = "Maximo 120 caracteres.")]
        public string Observaciones { get; set; }

        [DisplayName("Descargo del capitan")]
        [StringLength(120, ErrorMessage = "Maximo 120 caracteres.")]
        public string Descargo { get; set; }

        [Required(ErrorMessage = "El importe es obligatorio.")]
        [DisplayName("Importe ($)")]
        [Range(0, 9999999, ErrorMessage = "Valor invalido.")]
        public float Importe { get; set; }

        [DisplayName("Anulada")]
        public bool Anulada { get; set; }

        public bool IsNew { get; set; }

        // Listas para dropdowns
        public List<SelectListItem> CampaniasList { get; set; }
        public List<SelectListItem> InspectoresList { get; set; }
    }

    public class ActaInspModelViewList
    {
        public int Codigo { get; set; }
        public string Fecha { get; set; }
        public int CodCamp { get; set; }
        public string Campania { get; set; }
        public string Inspector { get; set; }
        public string Observaciones { get; set; }
        public float Importe { get; set; }
        public bool Anulada { get; set; }
    }

    public class CampaniaStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return Campania.FindAllStatic().Select(c =>
            {
                var barco = c.BarcoObj != null ? c.BarcoObj.Nombre : "Barco " + c.MatBarco;
                return new SelectListItem
                {
                    Text = string.Format("#{0} - {1} ({2:dd/MM/yyyy})", c.Codigo, barco, c.FDesde),
                    Value = c.Codigo.ToString()
                };
            }).ToList();
        }
    }
}