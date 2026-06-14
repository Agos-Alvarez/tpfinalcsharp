using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

namespace Nautilus.db
{
    // Reflection para obtener metadata del mapeo con la Base de datos.
    public class PropiedadAttribute : Attribute
    {
        private Type _tipo;
        public PropiedadAttribute()
        {
            this.EsClave = false;
            this.EsNullable = false;
            this.EsAutoGenerado = false;
            this.Longitud = 0;
        }
        public string Name { get; set; }
        public Type Tipo { get { return _tipo; } 
            set {
                if (value == typeof(DateTime))
                    this.Format = "yyyy-M-d hh:m:ss";
                _tipo = value; } }
        public bool EsClave { get; set; }
        public bool EsAutoGenerado { get; set; }
        public int Longitud { get; set; }
        public bool EsNullable { get; set; }
        public string Format { get; set; } 
        public override string ToString()
        {
            return this.Name;
        }
    }
    public class TableAttribute : Attribute
    {
        public string Name { get; set; }
        public Type Tipo { get; set; }
        public override string ToString()
        {
            return this.Name;
        }
    }
    public class MetaDataClass
    {
        // Obtencion de Metadata: Nombre de la Tabla
        public static object GetTable(Type clase)
        {
            return Attribute.GetCustomAttribute(clase, typeof(TableAttribute));
        }
        // Obtencion de la metadata de la clase, Los atributos mapeados a las columna de la tabla.
        public static List<PropertyInfo> GetProps(Type clase, bool? keyColumns = null)
        {
            if (keyColumns == null)
                return clase.GetProperties().Where(pp => Attribute.IsDefined(pp, typeof(PropiedadAttribute))).ToList();
            return clase.GetProperties().Where(pp => Attribute.IsDefined(pp, typeof(PropiedadAttribute)) && (pp.GetCustomAttributes(false).ToList()[0] as PropiedadAttribute).EsClave == keyColumns).ToList();
            //return clase.GetProperties().Where(prop => Attribute.IsDefined(prop, typeof(PropiedadAttribute))).ToList();
        }
        // Obtencion de la lista de Columnas no Clave de la tabla: usado para el insert, update en SaveObject       
    }   
}
