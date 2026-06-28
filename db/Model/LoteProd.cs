using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nautilus.db
{
    [Table(Name = "lote_prod")]
    public partial class LoteProd
    {
        #region variables locales        
        private int _codigo;
        private DateTime _fecha;
        private int _cod_materia;
        private MateriaP _materiaP = null;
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

        [Propiedad(Name = "cod_materia", Tipo = typeof(int))]
        public int CodMateria
        {
            get { return _cod_materia; }
            set {
                if (value != _cod_materia && value > 0)
                    this._materiaP = null;
                _cod_materia = value;
            }
        }
        #endregion  

        #region Relaciones con otras entidades
        public MateriaP MateriaPObj
        {
            get {
                if (_materiaP == null && _cod_materia != 0)
                    _materiaP = MateriaP.FindByKeyStatic(_cod_materia);
                return _materiaP;
            }
        }
        #endregion
    }
}
