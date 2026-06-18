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
    public sealed class UniqueMatriculaInspectorAttribute : ValidationAttribute
    {
        private const string _defaultErrorMessage = "'{0}' ya existe registrado!";
        private readonly object _typeId = new object();

        public UniqueMatriculaInspectorAttribute(string matriculaProperty)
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

            Inspector inspector = null; 
            if (isNew)
            {
                inspector = Inspector.FindByKeyStatic(matriculaCheck);
                if (inspector != null)
                    return false;
            }
            return true;
        }
    }

    [UniqueMatriculaInspector("Matricula", ErrorMessage = "Debe ingresar una matrícula única.")]
    public class InspectorModel
    {
        [Required]
        [DisplayName("Matrícula")]
        public int Matricula { get; set; }

        [Required]
        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [DisplayName("Teléfono")]
        public string Telefono { get; set; }

        [Required]
        [DisplayName("Localidad")]
        public int CodPostal { get; set; }

        public List<SelectListItem> LocalidadesList { get; set; }

        public bool IsNew { get; set; }
    }

    public class InspectorModelViewList
    {
        public int Matricula { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Localidad { get; set; }
    }

    public class InspectorStatic
    {
        public static List<SelectListItem> GetListado()
        {
            return Inspector.FindAllStatic()
                .Select(i => new SelectListItem { Text = i.Nombre, Value = i.Matricula.ToString() })
                .ToList();
        }
    }
}