using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "materia_p")]
    public partial class MateriaP
    {
        #region variables locales        
        private int _codigo;
        private int _cod_camp;
        private int _cant_caj1;
        private int _cant_caj2;
        private Campania _campania = null;
        #endregion        

        #region propiedades publicas
        
        [Propiedad(Name = "codigo", Tipo = typeof(int), EsAutoGenerado=true, EsClave=true)]
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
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

        [Propiedad(Name = "cant_caj1", Tipo = typeof(int))]
        public int CantCaj1
        {
            get { return _cant_caj1; }
            set { _cant_caj1 = value; }
        }

        [Propiedad(Name = "cant_caj2", Tipo = typeof(int))]
        public int CantCaj2
        {
            get { return _cant_caj2; }
            set { _cant_caj2 = value; }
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
        #endregion
    }
}
