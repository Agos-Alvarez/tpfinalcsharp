using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class LoteProd : BaseClass, IAccessDB<LoteProd>
    {  
        public event ValidarClaseDelegate ValidacionLoteProdGuardar;
        public List<LoteProd> FindAll()
        {
            return this.FindAll(null);
        }
        public List<LoteProd> FindAll(string criterio)
        {
            return ORMDB<LoteProd>.FindAll(criterio); 
        }
        public LoteProd FindbyKey(params object[] key)
        {
            var obj = ORMDB<LoteProd>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.Fecha = obj.Fecha;
            this.CodMateria = obj.CodMateria;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<LoteProd>.SaveObject(this);
        }
        public static List<LoteProd> FindAllStatic(string criterio=null, Comparison<LoteProd> compara=null)
        {
            var lista = ORMDB<LoteProd>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }
        public bool DeleteObj()
        {
            return ORMDB<LoteProd>.DeleteObject(this);  
        }
        public static LoteProd FindByKeyStatic(params object[] key)
        {
            return ORMDB<LoteProd>.FindbyKey(key);
        }
    }
}
