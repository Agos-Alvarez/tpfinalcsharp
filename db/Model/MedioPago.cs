using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "medio_pago")]
    public partial class MedioPago
    {
        #region variables locales        
        private int _codigo;
        private string _descripcion;
        private int _cod_banco;
        private Banco _banco = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "codigo", Tipo = typeof(int), EsAutoGenerado=true, EsClave=true)]
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        [Propiedad(Name = "descripcion", Tipo = typeof(string), Longitud = 50)]        
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        [Propiedad(Name = "cod_banco", Tipo = typeof(int))]
        public int CodBanco
        {
            get { return _cod_banco; }
            set {
                if (value != _cod_banco && value > 0)
                    this._banco = null;
                _cod_banco = value;
            }
        }
        #endregion  

        #region Relaciones con otras entidades
        public Banco BancoObj
        {
            get {
                if (_banco == null && _cod_banco != 0)
                {
                    _banco = Banco.FindByKeyStatic(_cod_banco);
                }
                return _banco;
            }
        }
        #endregion
    }
}
