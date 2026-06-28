using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "campania")]
    public partial class Campania
    {
        #region variables locales        
        private int _codigo;
        private int _mat_barco;
        private int _cod_lug_o;
        private int _cod_lug_d;
        private int _mat_inspector;
        private DateTime _f_desde;
        private DateTime _f_hasta;
        private DateTime _f_finaliza;
        private int _cant_cj_esp1;
        private int _cant_cj_esp2;
        private Barco _barco = null;
        private Lugar _lugarOrigen = null;
        private Lugar _lugarDestino = null;
        private Inspector _inspector = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "codigo", Tipo = typeof(int), EsAutoGenerado=true, EsClave=true)]
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        [Propiedad(Name = "mat_barco", Tipo = typeof(int))]
        public int MatBarco
        {
            get { return _mat_barco; }
            set {
                if (value != _mat_barco && value > 0)
                    this._barco = null;
                _mat_barco = value;
            }
        }

        [Propiedad(Name = "cod_lug_o", Tipo = typeof(int))]
        public int CodLugO
        {
            get { return _cod_lug_o; }
            set {
                if (value != _cod_lug_o && value > 0)
                    this._lugarOrigen = null;
                _cod_lug_o = value;
            }
        }

        [Propiedad(Name = "cod_lug_d", Tipo = typeof(int))]
        public int CodLugD
        {
            get { return _cod_lug_d; }
            set {
                if (value != _cod_lug_d && value > 0)
                    this._lugarDestino = null;
                _cod_lug_d = value;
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

        [Propiedad(Name = "f_desde", Tipo = typeof(DateTime))]
        public DateTime FDesde
        {
            get { return _f_desde; }
            set { _f_desde = value; }
        }

        [Propiedad(Name = "f_hasta", Tipo = typeof(DateTime))]
        public DateTime FHasta
        {
            get { return _f_hasta; }
            set { _f_hasta = value; }
        }

        [Propiedad(Name = "f_finaliza", Tipo = typeof(DateTime))]
        public DateTime FFinaliza
        {
            get { return _f_finaliza; }
            set { _f_finaliza = value; }
        }

        [Propiedad(Name = "cant_cj_esp1", Tipo = typeof(int))]
        public int CantCjEsp1
        {
            get { return _cant_cj_esp1; }
            set { _cant_cj_esp1 = value; }
        }

        [Propiedad(Name = "cant_cj_esp2", Tipo = typeof(int))]
        public int CantCjEsp2
        {
            get { return _cant_cj_esp2; }
            set { _cant_cj_esp2 = value; }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Barco BarcoObj
        {
            get {
                if (_barco == null && _mat_barco != 0)
                
                    _barco = Barco.FindByKeyStatic(_mat_barco);
                return _barco;
            }
        }

        public Lugar LugarOrigenObj
        {
            get {
                if (_lugarOrigen == null && _cod_lug_o != 0)
                    _lugarOrigen = Lugar.FindByKeyStatic(_cod_lug_o);
                return _lugarOrigen;
            }
        }

        public Lugar LugarDestinoObj
        {
            get {
                if (_lugarDestino == null && _cod_lug_d != 0)
                    _lugarDestino = Lugar.FindByKeyStatic(_cod_lug_d);
                return _lugarDestino;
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
