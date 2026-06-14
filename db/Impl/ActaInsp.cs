using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class ActaInsp : BaseClass, IAccessDB<ActaInsp>
    {  
        public event ValidarClaseDelegate ValidacionActaInspGuardar;
        public List<ActaInsp> FindAll()
        {
            return this.FindAll(null);
        }
        public List<ActaInsp> FindAll(string criterio)
        {
            return ORMDB<ActaInsp>.FindAll(criterio); 
        }
        public ActaInsp FindbyKey(params object[] key)
        {
            var obj = ORMDB<ActaInsp>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.Fecha = obj.Fecha;
            this.CodCamp = obj.CodCamp;
            this.MatInspector = obj.MatInspector;
            this.Observaciones = obj.Observaciones;
            this.Descargo = obj.Descargo;
            this.Importe = obj.Importe;
            this.Anulada = obj.Anulada;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<ActaInsp>.SaveObject(this);
        }
        public static List<ActaInsp> FindAllStatic(string criterio=null, Comparison<ActaInsp> compara=null)
        {
            var lista = ORMDB<ActaInsp>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static ActaInsp FindByKeyStatic(params object[] key)
        {
            return ORMDB<ActaInsp>.FindbyKey(key);
        }
    }
}
