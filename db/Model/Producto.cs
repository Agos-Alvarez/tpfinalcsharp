using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "producto")]
    public partial class Producto
    {
        #region variables locales        
        private int _codigo;
        private int _cod_lote;
        private string _descripcion;
        private float _contenido;
        private float _precio;
        private float _stock;
        private bool _disponible;
        private LoteProd _loteProd = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "codigo", Tipo = typeof(int), EsAutoGenerado=true, EsClave=true)]
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        [Propiedad(Name = "cod_lote", Tipo = typeof(int))]
        public int CodLote
        {
            get { return _cod_lote; }
            set {
                if (value != _cod_lote && value > 0)
                    this._loteProd = null;
                _cod_lote = value;
            }
        }

        [Propiedad(Name = "descripcion", Tipo = typeof(string), Longitud = 80)]
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        [Propiedad(Name = "contenido", Tipo = typeof(float))]
        public float Contenido
        {
            get { return _contenido; }
            set { _contenido = value; }
        }

        [Propiedad(Name = "precio", Tipo = typeof(float))]
        public float Precio
        {
            get { return _precio; }
            set { _precio = value; }
        }

        [Propiedad(Name = "stock", Tipo = typeof(float))]
        public float Stock
        {
            get { return _stock; }
            set { _stock = value; }
        }

        [Propiedad(Name = "disponible", Tipo = typeof(bool))]
        public bool Disponible
        {
            get { return _disponible; }
            set { _disponible = value; }
        }
        #endregion  

        #region Relaciones con otras entidades
        public LoteProd LoteProdObj
        {
            get {
                if (_loteProd == null && _cod_lote != 0)
                {
                    _loteProd = LoteProd.FindByKeyStatic(_cod_lote);
                }
                return null;
            }
        }
        #endregion
    }
}
