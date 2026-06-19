using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "barco_tripulante")]
    public partial class BarcoTripulante
    {
        #region variables locales        
        private int _mat_barco;
        private string _cuil_tripulante;
        private DateTime _f_desde;
        private DateTime? _f_hasta;
        private Barco _barco = null;
        private Tripulante _tripulante = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "mat_barco", Tipo = typeof(int), EsAutoGenerado=false, EsClave=true)]
        public int MatBarco
        {
            get { return _mat_barco; }
            set {
                if (value != _mat_barco && value > 0)
                    this._barco = null;
                _mat_barco = value;
            }
        }

        [Propiedad(Name = "cuil_tripulante", Tipo = typeof(string), Longitud = 20, EsClave=true)]
        public string CuilTripulante
        {
            get { return _cuil_tripulante; }
            set {
                if (value != _cuil_tripulante && !string.IsNullOrEmpty(value))
                    this._tripulante = null;
                _cuil_tripulante = value;
            }
        }

        [Propiedad(Name = "f_desde", Tipo = typeof(DateTime), EsClave=true)]
        public DateTime FDesde
        {
            get { return _f_desde; }
            set { _f_desde = value; }
        }

        [Propiedad(Name = "f_hasta", Tipo = typeof(DateTime))]
        public DateTime? FHasta
        {
            get { return _f_hasta; }
            set { _f_hasta = value; }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Barco BarcoObj
        {
            get {
                //TODO
                if (_barco == null && _mat_barco > 0)
                    _barco = Barco.FindByKeyStatic(_mat_barco);
                return _barco;
            }
        }

        public Tripulante TripulanteObj
        {
            get {
                //TODO
                if (_tripulante == null && !string.IsNullOrEmpty(_cuil_tripulante))
                    _tripulante = Tripulante.FindByKeyStatic(_cuil_tripulante);
                return _tripulante;
            }
        }
        #endregion
    }
}
