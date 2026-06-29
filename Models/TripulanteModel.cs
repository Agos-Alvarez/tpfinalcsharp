using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Models
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class UniqueCuilTripulanteAttribute : ValidationAttribute
    {
        private const string _defaultErrorMessage = "'{0}' ya existe registrado!";
        private readonly object _typeId = new object();

        public UniqueCuilTripulanteAttribute(string cuilProperty)
            : base(_defaultErrorMessage)
        {
            CuilProperty = cuilProperty;
        }

        public string CuilProperty { get; private set; }

        public override object TypeId { get { return _typeId; } }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentUICulture, ErrorMessageString, CuilProperty);
        }

        public override bool IsValid(object value)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(value);
            object cuilCheck = properties.Find(CuilProperty, true).GetValue(value);
            bool isNew = Convert.ToBoolean(properties.Find("IsNew", true).GetValue(value));
            if (isNew)
            {
                var tripulante = Tripulante.FindByKeyStatic(cuilCheck);
                if (tripulante != null)
                    return false;
            }
            return true;
        }
    }

    [UniqueCuilTripulante("Cuil", ErrorMessage = "Debe ingresar un CUIL único.")]
    public class TripulanteModel
    {
        [Required]
        [DisplayName("Cuil")]
        public string Cuil { get; set; }

        [Required]
        [DisplayName("Apellido")]
        public string Apellido { get; set; }

        [DisplayName("Nombres")]
        public string Nombres { get; set; }

        [DisplayName("Dirección")]
        public string Direccion { get; set; }

        [DisplayName("Teléfono")]
        public string Telefono { get; set; }

        [Required]
        [DisplayName("Localidad")]
        public int CodPostal { get; set; }

        public List<SelectListItem> LocalidadesList { get; set; }

        public bool IsNew { get; set; }

        public bool EsCapitan { get; set; }

        public List<CampaniaTripulanteView> HistorialCampanias { get; set; }
    }

    public class CampaniaTripulanteView
    {
        public string NombreBarco { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int? CodigoCampania { get; set; }
    }

    public class TripulanteModelViewList
    {
        public string Cuil { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Telefono { get; set; }
        public string Localidad { get; set; }
        public bool EsCapitan { get; set; }
    }

    public class TripulanteStatic
    {
        public static string ApellidoLimpio(string apellido)
        {
            if (!string.IsNullOrEmpty(apellido) && apellido.EndsWith("_capitan"))
                return apellido.Substring(0, apellido.Length - 8);
            return apellido ?? "";
        }

        public static List<SelectListItem> GetListado()
        {
            return Tripulante.FindAllStatic()
                .Select(t => new SelectListItem
                {
                    Text = (t.Apellido != null && t.Apellido.EndsWith("_capitan") ? "⚓ " : "")
                            + ApellidoLimpio(t.Apellido) + ", " + t.Nombres,
                    Value = t.Cuil
                })
                .ToList();
        }
    }
}