using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "det_factura")]
    public partial class DetalleFactura
    {
        #region variables locales        
        private int _nro_fact;
        private int _serie_fact;
        private string _letra_fact;
        private int _renglon;
        private int _cod_producto;
        private float _precio_unit;
        private int _cantidad;
        private Producto _producto = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "nro_fact", Tipo = typeof(int), EsAutoGenerado=false, EsClave=true)]
        public int NroFact
        {
            get { return _nro_fact; }
            set { _nro_fact = value; }
        }

        [Propiedad(Name = "serie_fact", Tipo = typeof(int), EsClave=true)]
        public int SerieFact
        {
            get { return _serie_fact; }
            set { _serie_fact = value; }
        }

        [Propiedad(Name = "letra_fact", Tipo = typeof(string), Longitud = 1, EsClave=true)]
        public string LetraFact
        {
            get { return _letra_fact; }
            set { _letra_fact = value; }
        }

        [Propiedad(Name = "renglon", Tipo = typeof(int), EsClave=true)]
        public int Renglon
        {
            get { return _renglon; }
            set { _renglon = value; }
        }

        [Propiedad(Name = "cod_producto", Tipo = typeof(int))]
        public int CodProducto
        {
            get { return _cod_producto; }
            set {
                if (value != _cod_producto && value > 0)
                    this._producto = null;
                _cod_producto = value;
            }
        }

        [Propiedad(Name = "precio_unit", Tipo = typeof(float))]
        public float PrecioUnit
        {
            get { return _precio_unit; }
            set { _precio_unit = value; }
        }

        [Propiedad(Name = "cantidad", Tipo = typeof(int))]
        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Producto ProductoObj
        {
            get {
                if (this._producto == null && this._cod_producto != 0)
                    this._producto = ORMDB<Producto>.FindbyKey(_cod_producto);
                return _producto;
            }
        }
        #endregion
    }
}
