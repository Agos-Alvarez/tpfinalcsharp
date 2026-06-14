using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Campania : BaseClass, IAccessDB<Campania>
    {  
        public event ValidarClaseDelegate ValidacionCampaniaGuardar;
        public List<Campania> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Campania> FindAll(string criterio)
        {
            return ORMDB<Campania>.FindAll(criterio); 
        }
        public Campania FindbyKey(params object[] key)
        {
            var obj = ORMDB<Campania>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.MatBarco = obj.MatBarco;
            this.CodLugO = obj.CodLugO;
            this.CodLugD = obj.CodLugD;
            this.MatInspector = obj.MatInspector;
            this.FDesde = obj.FDesde;
            this.FHasta = obj.FHasta;
            this.FFinaliza = obj.FFinaliza;
            this.CantCjEsp1 = obj.CantCjEsp1;
            this.CantCjEsp2 = obj.CantCjEsp2;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<Campania>.SaveObject(this);
        }
        public static List<Campania> FindAllStatic(string criterio=null, Comparison<Campania> compara=null)
        {
            var lista = ORMDB<Campania>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static Campania FindByKeyStatic(params object[] key)
        {
            return ORMDB<Campania>.FindbyKey(key);
        }
    }
}
