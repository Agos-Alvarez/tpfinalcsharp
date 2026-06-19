using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class BarcoTripulante : BaseClass, IAccessDB<BarcoTripulante>
    {  
        public event ValidarClaseDelegate ValidacionBarcoTripulanteGuardar;
        public List<BarcoTripulante> FindAll()
        {
            return this.FindAll(null);
        }
        public List<BarcoTripulante> FindAll(string criterio)
        {
            return ORMDB<BarcoTripulante>.FindAll(criterio); 
        }
        public BarcoTripulante FindbyKey(params object[] key)
        {
            var obj = ORMDB<BarcoTripulante>.FindbyKey(key);
            this.MatBarco = obj.MatBarco;
            this.CuilTripulante = obj.CuilTripulante;
            this.FDesde = obj.FDesde;
            this.FHasta = obj.FHasta;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<BarcoTripulante>.SaveObject(this);
        }
        public static List<BarcoTripulante> FindAllStatic(string criterio=null, Comparison<BarcoTripulante> compara=null)
        {
            var lista = ORMDB<BarcoTripulante>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static BarcoTripulante FindByKeyStatic(params object[] key)
        {
            return ORMDB<BarcoTripulante>.FindbyKey(key);
        }

        public static bool DeleteByKeyStatic(int matBarco, string cuilTripulante, DateTime fDesde)
        {
            string sql = String.Format(
                "DELETE FROM barco_tripulante WHERE mat_barco = {0} AND cuil_tripulante = '{1}' AND f_desde = '{2}'",
                matBarco,
                cuilTripulante.Replace("'", "''"),
                fDesde.ToString("yyyy-MM-dd"));
            AccessDB.GetExecuteSQL(sql);
            return true;
        }
    }
}
