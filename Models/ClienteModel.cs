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
    public sealed class UniqueCuilAttribute : ValidationAttribute
    {
        private const string _defaultErrorMessage = "'{0}' ya existe registrado!";
        private readonly object _typeId = new object();

        public UniqueCuilAttribute(string cuilProperty)
            : base(_defaultErrorMessage)
        {
            CuilProperty = cuilProperty;
        }

        public string CuilProperty { get; private set; }

        public override object TypeId
        {
            get
            {
                return _typeId;
            }
        }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentUICulture, ErrorMessageString, CuilProperty);
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            return ValidationResult.Success;
        }
        public override bool IsValid(object value)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(value);
            object cuilCheck = properties.Find(CuilProperty, true).GetValue(value);
            bool isNew = Convert.ToBoolean(properties.Find("IsNew", true).GetValue(value));
            Cliente cli = null;
            if (isNew)
            {
                cli = Cliente.FindByKeyStatic(cuilCheck);
                if (cli != null)
                    return false;
            }
            return true;
        }
    }

    [UniqueCuil("Cuil", ErrorMessage = "Debe ingresar cuil unico.")]
    public class ClienteModel
    {
        [Required]
        [DisplayName("Cuil")]
        public string Cuil { get; set; }

        [Required]
        [DisplayName("Razon Social")]
        public string RazonSocial { get; set; }

        [DisplayName("Direccion")]
        public string Direccion { get; set; }

        [DisplayName("Localidad")]
        public int CodPostal { get; set; }

        public List<SelectListItem> LocalidadesList { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [DisplayName("Celular")]
        public string Celular { get; set; }


        [System.ComponentModel.DisplayName("Tipo de cliente")]
        public bool Mayorista { get; set; }

        public bool IsNew { get; set; }
    }
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class ClaveValidaAttribute : ValidationAttribute
    {
        private const string _defaultErrorMessage = "'{0}' and '{1}' no coinciden.";
        private readonly object _typeId = new object();

        public ClaveValidaAttribute(string originalProperty, string confirmProperty)
            : base(_defaultErrorMessage)
        {
            OriginalProperty = originalProperty;
            ConfirmProperty = confirmProperty;
        }

        public string ConfirmProperty { get; private set; }
        public string OriginalProperty { get; private set; }

        public override object TypeId
        {
            get
            {
                return _typeId;
            }
        }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentUICulture, ErrorMessageString,
                OriginalProperty, ConfirmProperty);
        }

        public override bool IsValid(object value)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(value);
            object originalValue = properties.Find(OriginalProperty, true /* ignoreCase */).GetValue(value);
            object confirmValue = properties.Find(ConfirmProperty, true /* ignoreCase */).GetValue(value);
            return Object.Equals(originalValue, confirmValue);
        }
    }
    public class ClienteModelViewList
    {
        public string Cuil { get; set; }
        public string RazonSocial { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public string Localidad { get; set; }
        public string Celular { get; set; }
        public bool Mayorista { get; set; }
    }
    public class DataTableCliente
    {
        public List<ClienteModelViewList> data { get; set; }
    }
}