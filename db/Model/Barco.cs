using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "barco")]
    public partial class Barco
    {
        #region variables locales        
        private int _matricula;
        private string _nombre;
        private int _anio_crea;
        private float _capacidad;
        private int _tipo;
        private bool _activo;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "matricula", Tipo = typeof(int), EsAutoGenerado=false, EsClave=true)]
        public int Matricula
        {
            get { return _matricula; }
            set { _matricula = value; }
        }

        [Propiedad(Name = "nombre", Tipo = typeof(string), Longitud = 60)]        
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        [Propiedad(Name = "anio_crea", Tipo = typeof(int))]
        public int AnioCrea
        {
            get { return _anio_crea; }
            set { _anio_crea = value; }
        }

        [Propiedad(Name = "capacidad", Tipo = typeof(float))]
        public float Capacidad
        {
            get { return _capacidad; }
            set { _capacidad = value; }
        }

        [Propiedad(Name = "tipo", Tipo = typeof(int))]
        public int Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        [Propiedad(Name = "activo", Tipo = typeof(bool))]
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }
        #endregion  
    }
}
