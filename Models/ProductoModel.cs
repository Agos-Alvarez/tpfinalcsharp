using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Models
{
    public class ProductoModel
    {
        public int Codigo { get; set; }

        [Required(ErrorMessage = "El lote de produccion es obligatorio.")]
        [DisplayName("Lote de produccion")]
        public int CodLote { get; set; }

        [Required(ErrorMessage = "La descripcion es obligatoria.")]
        [DisplayName("Descripcion")]
        [StringLength(80, ErrorMessage = "Maximo 80 caracteres.")]
        public string Descripcion { get; set; }

        [DisplayName("Contenido (kg/unid)")]
        [Range(0, 99999, ErrorMessage = "Valor invalido.")]
        public float Contenido { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [DisplayName("Precio ($)")]
        [Range(0, 9999999, ErrorMessage = "Valor invalido.")]
        public float Precio { get; set; }

        [DisplayName("Stock (unidades)")]
        [Range(0, 9999999, ErrorMessage = "Valor invalido.")]
        public float Stock { get; set; }

        [DisplayName("Disponible")]
        public bool Disponible { get; set; }

        public bool IsNew { get; set; }

        public List<SelectListItem> LotesList { get; set; }
    }

    public class ProductoModelViewList
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Lote { get; set; }
        public float Precio { get; set; }
        public float Stock { get; set; }
        public bool Disponible { get; set; }
    }
}