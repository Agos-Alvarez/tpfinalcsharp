using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "lugar")]
    public partial class Lugar
    {
        #region variables locales        
        private int _codigo;
        private string _nombre;
        private int _cod_postal;
        private Localidad _localidad = null;        
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "codigo", Tipo = typeof(int), EsAutoGenerado=true, EsClave=true)]
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        [Propiedad(Name = "nombre", Tipo = typeof(string), Longitud = 60)]        
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        [Propiedad(Name = "cod_postal", Tipo = typeof(int))]
        public int CodPostal
        {
            get { return _cod_postal; }
            set {
                if (value != _cod_postal && value > 0)
                    this._localidad = null;
                _cod_postal = value;
            }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Localidad LocalidadObj
        {
            get {
                //TODO
                return null;
            }
        }    
        #endregion
    }
}
