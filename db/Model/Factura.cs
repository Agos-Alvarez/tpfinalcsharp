using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "factura")]
    public partial class Factura
    {
        #region variables locales        
        private int _nro;
        private int _serie;
        private string _letra;
        private DateTime _fecha;
        private string _cuil_cliente;
        private int _cod_mpago;
        private Cliente _cliente = null;
        private MedioPago _medioPago = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "nro", Tipo = typeof(int), EsAutoGenerado=false, EsClave=true)]
        public int Nro
        {
            get { return _nro; }
            set { _nro = value; }
        }

        [Propiedad(Name = "serie", Tipo = typeof(int), EsClave=true)]
        public int Serie
        {
            get { return _serie; }
            set { _serie = value; }
        }

        [Propiedad(Name = "letra", Tipo = typeof(string), Longitud = 1, EsClave=true)]
        public string Letra
        {
            get { return _letra; }
            set { _letra = value; }
        }

        [Propiedad(Name = "fecha", Tipo = typeof(DateTime))]
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        [Propiedad(Name = "cuil_cliente", Tipo = typeof(string), Longitud = 20)]
        public string CuilCliente
        {
            get { return _cuil_cliente; }
            set {
                if (value != _cuil_cliente && !string.IsNullOrEmpty(value))
                    this._cliente = null;
                _cuil_cliente = value;
            }
        }

        [Propiedad(Name = "cod_mpago", Tipo = typeof(int))]
        public int CodMpago
        {
            get { return _cod_mpago; }
            set {
                if (value != _cod_mpago && value > 0)
                    this._medioPago = null;
                _cod_mpago = value;
            }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Cliente ClienteObj
        {
            get {
                if (_cliente == null &&  !string.IsNullOrEmpty(_cuil_cliente))
                {
                    _cliente = ORMDB<Cliente>.FindbyKey(_cuil_cliente);
                }
                return _cliente;
            }
        }

        public MedioPago MedioPagoObj
        {
            get {
                if (_medioPago == null && _cod_mpago > 0)
                {
                    _medioPago = ORMDB<MedioPago>.FindbyKey(_cod_mpago);
                }
                return _medioPago;
            }
        }
        #endregion
    }
}
