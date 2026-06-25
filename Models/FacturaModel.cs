using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.ComponentModel;
using Nautilus.db;
using System.Web.Mvc;

namespace WebDemo.Models
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class UniqueFacturaAttribute : ValidationAttribute
    {
        private const string _defaultErrorMessage = "La factura '{0}{1}-{2}' ya se encuentra registrada.";
        private readonly object _typeId = new object();

        public string LetraProperty { get; private set; }
        public string SerieProperty { get; private set; }
        public string NroProperty { get; private set; }

        public UniqueFacturaAttribute(string letraProperty, string serieProperty, string nroProperty)
            : base(_defaultErrorMessage)
        {
            LetraProperty = letraProperty;
            SerieProperty = serieProperty;
            NroProperty = nroProperty;
        }

        public override object TypeId
        {
            get { return _typeId; }
        }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentUICulture, ErrorMessageString, LetraProperty, SerieProperty, NroProperty);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            return ValidationResult.Success;
        }

        public override bool IsValid(object value)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(value);
            object letraCheck = properties.Find(LetraProperty, true).GetValue(value);
            object serieCheck = properties.Find(SerieProperty, true).GetValue(value);
            object nroCheck = properties.Find(NroProperty, true).GetValue(value);

            bool isNew = Convert.ToBoolean(properties.Find("IsNew", true).GetValue(value));

            if (isNew && letraCheck != null && serieCheck != null && nroCheck != null)
            {
                var fact = ORMDB<Factura>.FindbyKey(nroCheck, serieCheck, letraCheck);
                if (fact != null)
                    return false;
            }
            return true;
        }
    }
    [UniqueFactura("Letra", "Serie", "Nro", ErrorMessage = "Esta combinación de Letra, Serie y Número ya existe.")]
    public class FacturaModel
    {
        [Required(ErrorMessage = "La letra es obligatoria")]
        [DisplayName("Letra")]
        [StringLength(1, ErrorMessage = "La letra debe tener un solo caracter")]
        public string Letra { get; set; }

        [Required(ErrorMessage = "La serie es obligatoria")]
        [DisplayName("Serie")]
        public int Serie { get; set; }

        [Required(ErrorMessage = "El número es obligatorio")]
        [DisplayName("Número")]
        public int Nro { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DisplayName("Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        [DisplayName("Cliente")]
        public string CuilCliente { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un medio de pago")]
        [DisplayName("Medio de Pago")]

        public int CodMpago { get; set; }
        public List<SelectListItem> ClientesList { get; set; }
        public List<SelectListItem> MediosPagoList { get; set; }
        public bool IsNew { get; set; }
    }
    public class FacturaModelViewList
    {
        public string NumeroFactura { get; set; }
        public string Fecha { get; set; }
        public string ClienteRazonSocial { get; set; }
        public string MedioPagoDesc { get; set; }
        public float Total { get; set; }
        public string Letra { get; set; }
        public int Serie { get; set; }
        public int Nro { get; set; }
    }

    public class DataTableFactura
    {
        public List<FacturaModelViewList> data { get; set; }
    }
}