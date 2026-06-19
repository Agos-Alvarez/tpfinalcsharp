using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "inspector")]
    public partial class Inspector
    {
        #region variables locales        
        private int _matricula;
        private string _nombre;
        private string _telefono;
        private int _codpostal;
        private Localidad _localidad = null;        
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "matricula", Tipo = typeof(int), EsAutoGenerado=false, EsClave=true)]
        public int Matricula
        {
            get { return _matricula; }
            set { _matricula = value; }
        }

        [Propiedad(Name = "nombre", Tipo = typeof(string), Longitud = 50)]        
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        [Propiedad(Name = "telefono", Tipo = typeof(string), Longitud = 25)]
        public string Telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        [Propiedad(Name = "codpostal", Tipo = typeof(int))]
        public int CodPostal
        {
            get { return _codpostal; }
            set {
                if (value != _codpostal && value > 0)
                    this._localidad = null;
                _codpostal = value;
            }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Localidad LocalidadObj
        {
            get
            {
                if (_localidad == null && _codpostal > 0)
                    _localidad = Localidad.FindByKeyStatic(_codpostal);
                return _localidad;
            }
        }   
        #endregion
    }
}
