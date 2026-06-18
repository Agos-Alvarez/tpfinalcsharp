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
    public sealed class UniqueMatriculaBarcoAttribute : ValidationAttribute
    {
        private const string _defaultErrorMessage = "'{0}' ya existe registrado!";
        private readonly object _typeId = new object();

        public UniqueMatriculaBarcoAttribute(string matriculaProperty)
            : base(_defaultErrorMessage)
        {
            MatriculaProperty = matriculaProperty;
        }

        public string MatriculaProperty { get; private set; }

        public override object TypeId { get { return _typeId; } }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentUICulture, ErrorMessageString, MatriculaProperty);
        }

        public override bool IsValid(object value)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(value);
            object matriculaCheck = properties.Find(MatriculaProperty, true).GetValue(value);
            bool isNew = Convert.ToBoolean(properties.Find("IsNew", true).GetValue(value));
            Barco barco = null;
            if (isNew)
            {
                barco = Barco.FindByKeyStatic(matriculaCheck);
                if (barco != null)
                    return false;
            }
            return true;
        }
    }

    [UniqueMatriculaBarco("Matricula", ErrorMessage = "Debe ingresar una matrícula única.")]
    public class BarcoModel
    {
        [Required]
        [DisplayName("Matrícula")]
        public int Matricula { get; set; }

        [Required]
        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [DisplayName("Año de creación")]
        public int AnioCrea { get; set; }

        [DisplayName("Capacidad")]
        public float Capacidad { get; set; }

        [DisplayName("Tipo")]
        public int Tipo { get; set; }

        [DisplayName("Activo")]
        public bool Activo { get; set; }

        public bool IsNew { get; set; }
    }

    public class BarcoModelViewList
    {
        public int Matricula { get; set; }
        public string Nombre { get; set; }
        public int AnioCrea { get; set; }
        public float Capacidad { get; set; }
        public int Tipo { get; set; }
        public bool Activo { get; set; }
    }

    public class BarcoStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return Barco.FindAllStatic()
                .Select(b => new SelectListItem { Text = b.Nombre, Value = b.Matricula.ToString() })
                .ToList();
        }
    }
}