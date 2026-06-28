using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "acta_insp")]
    public partial class ActaInsp
    {
        #region variables locales        
        private int _codigo;
        private DateTime _fecha;
        private int _cod_camp;
        private int _mat_inspector;
        private string _observaciones;
        private string _descargo;
        private float _importe;
        private bool _anulada;
        private Campania _campania = null;
        private Inspector _inspector = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "codigo", Tipo = typeof(int), EsAutoGenerado=true, EsClave=true)]
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        [Propiedad(Name = "fecha", Tipo = typeof(DateTime))]
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        [Propiedad(Name = "cod_camp", Tipo = typeof(int))]
        public int CodCamp
        {
            get { return _cod_camp; }
            set {
                if (value != _cod_camp && value > 0)
                    this._campania = null;
                _cod_camp = value;
            }
        }

        [Propiedad(Name = "mat_inspector", Tipo = typeof(int))]
        public int MatInspector
        {
            get { return _mat_inspector; }
            set {
                if (value != _mat_inspector && value > 0)
                    this._inspector = null;
                _mat_inspector = value;
            }
        }

        [Propiedad(Name = "observaciones", Tipo = typeof(string), Longitud = 120)]
        public string Observaciones
        {
            get { return _observaciones; }
            set { _observaciones = value; }
        }

        [Propiedad(Name = "descargo", Tipo = typeof(string), Longitud = 120)]
        public string Descargo
        {
            get { return _descargo; }
            set { _descargo = value; }
        }

        [Propiedad(Name = "importe", Tipo = typeof(float))]
        public float Importe
        {
            get { return _importe; }
            set { _importe = value; }
        }

        [Propiedad(Name = "anulada", Tipo = typeof(bool))]
        public bool Anulada
        {
            get { return _anulada; }
            set { _anulada = value; }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Campania CampaniaObj
        {
            get {
                if (_campania == null && _cod_camp != 0)
                {
                    _campania = Campania.FindByKeyStatic(_cod_camp);
                }
                return _campania;
            }
        }

        public Inspector InspectorObj
        {
            get {
                if (_inspector == null && _mat_inspector != 0)
                {
                    _inspector = Inspector.FindByKeyStatic(_mat_inspector);
                }
                return _inspector;
            }
        }
        #endregion
    }
}
