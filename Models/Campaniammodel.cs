using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Models
{
    public class CampaniaModel
    {
        public int Codigo { get; set; }

        [Required(ErrorMessage = "El barco es obligatorio.")]
        [DisplayName("Barco")]
        public int MatBarco { get; set; }

        [Required(ErrorMessage = "El puerto de salida es obligatorio.")]
        [DisplayName("Puerto de salida")]
        public int CodLugO { get; set; }

        [Required(ErrorMessage = "El puerto de llegada es obligatorio.")]
        [DisplayName("Puerto de llegada")]
        public int CodLugD { get; set; }

        [Required(ErrorMessage = "El inspector es obligatorio.")]
        [DisplayName("Inspector designado")]
        public int MatInspector { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DisplayName("Fecha inicio")]
        [DataType(DataType.Date)]
        public DateTime FDesde { get; set; }

        [Required(ErrorMessage = "La fecha estimada de fin es obligatoria.")]
        [DisplayName("Fecha fin estimada")]
        [DataType(DataType.Date)]
        public DateTime FHasta { get; set; }

        // Estos campos NO son obligatorios en el alta, se completan al editar
        [DisplayName("Fecha finalizacion real")]
        [DataType(DataType.Date)]
        public DateTime? FFinaliza { get; set; }

        [DisplayName("Cajones langostino")]
        [Range(0, 99999, ErrorMessage = "Valor invalido.")]
        public int CantCjEsp1 { get; set; }

        [DisplayName("Cajones merluza")]
        [Range(0, 99999, ErrorMessage = "Valor invalido.")]
        public int CantCjEsp2 { get; set; }

        public bool IsNew { get; set; }

        // Listas para los dropdowns
        public List<SelectListItem> BarcosList { get; set; }
        public List<SelectListItem> LugaresOrigenList { get; set; }
        public List<SelectListItem> LugaresDestinoList { get; set; }
        public List<SelectListItem> InspectoresList { get; set; }
    }

    public class CampaniaModelViewList
    {
        public int Codigo { get; set; }
        public string Barco { get; set; }
        public string LugarOrigen { get; set; }
        public string LugarDestino { get; set; }
        public string Inspector { get; set; }
        public string FDesde { get; set; }
        public string FHasta { get; set; }
        public string FFinaliza { get; set; }
        public int CantCjEsp1 { get; set; }
        public int CantCjEsp2 { get; set; }
    }
}