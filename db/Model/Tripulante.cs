using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "tripulante")]
    public partial class Tripulante
    {
        #region variables locales        
        private string _cuil;
        private string _apellido;
        private string _nombres;
        private string _direccion;
        private string _telefono;
        private int _codpostal;
        private Localidad _localidad = null;        
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "cuil", Tipo = typeof(string), Longitud = 20, EsAutoGenerado=false, EsClave=true)]
        public string Cuil
        {
            get { return _cuil; }
            set { _cuil = value; }
        }

        [Propiedad(Name = "apellido", Tipo = typeof(string), Longitud = 50)]        
        public string Apellido
        {
            get { return _apellido; }
            set { _apellido = value; }
        }

        [Propiedad(Name = "nombres", Tipo = typeof(string), Longitud = 90)]        
        public string Nombres
        {
            get { return _nombres; }
            set { _nombres = value; }
        }

        [Propiedad(Name = "direccion", Tipo = typeof(string), Longitud = 90)]
        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; }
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
