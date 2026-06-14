using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class MateriaP : BaseClass, IAccessDB<MateriaP>
    {  
        public event ValidarClaseDelegate ValidacionMateriaPGuardar;
        public List<MateriaP> FindAll()
        {
            return this.FindAll(null);
        }
        public List<MateriaP> FindAll(string criterio)
        {
            return ORMDB<MateriaP>.FindAll(criterio); 
        }
        public MateriaP FindbyKey(params object[] key)
        {
            var obj = ORMDB<MateriaP>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.CodCamp = obj.CodCamp;
            this.CantCaj1 = obj.CantCaj1;
            this.CantCaj2 = obj.CantCaj2;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<MateriaP>.SaveObject(this);
        }
        public static List<MateriaP> FindAllStatic(string criterio=null, Comparison<MateriaP> compara=null)
        {
            var lista = ORMDB<MateriaP>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static MateriaP FindByKeyStatic(params object[] key)
        {
            return ORMDB<MateriaP>.FindbyKey(key);
        }
    }
}
