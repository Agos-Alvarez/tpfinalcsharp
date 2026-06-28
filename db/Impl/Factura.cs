using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Factura : BaseClass, IAccessDB<Factura>
    {  
        public event ValidarClaseDelegate ValidacionFacturaGuardar;
        public List<Factura> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Factura> FindAll(string criterio)
        {
            return ORMDB<Factura>.FindAll(criterio); 
        }
        public Factura FindbyKey(params object[] key)
        {
            var obj = ORMDB<Factura>.FindbyKey(key);
            this.Nro = obj.Nro;
            this.Serie = obj.Serie;
            this.Letra = obj.Letra;
            this.Fecha = obj.Fecha;
            this.CuilCliente = obj.CuilCliente;
            this.CodMpago = obj.CodMpago;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<Factura>.SaveObject(this);
        }

        public bool DeleteObj()
        {
            return ORMDB<Factura>.DeleteObject(this);
        }

        public static List<Factura> FindAllStatic(string criterio=null, Comparison<Factura> compara=null)
        {
            var lista = ORMDB<Factura>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static Factura FindByKeyStatic(params object[] key)
        {
            return ORMDB<Factura>.FindbyKey(key);
        }
    }
}
