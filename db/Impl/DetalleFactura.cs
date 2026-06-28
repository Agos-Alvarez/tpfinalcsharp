using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class DetalleFactura : BaseClass, IAccessDB<DetalleFactura>
    {  
        public event ValidarClaseDelegate ValidacionDetalleFacturaGuardar;
        public List<DetalleFactura> FindAll()
        {
            return this.FindAll(null);
        }
        public List<DetalleFactura> FindAll(string criterio)
        {
            return ORMDB<DetalleFactura>.FindAll(criterio); 
        }
        public DetalleFactura FindbyKey(params object[] key)
        {
            var obj = ORMDB<DetalleFactura>.FindbyKey(key);
            this.NroFact = obj.NroFact;
            this.SerieFact = obj.SerieFact;
            this.LetraFact = obj.LetraFact;
            this.Renglon = obj.Renglon;
            this.CodProducto = obj.CodProducto;
            this.PrecioUnit = obj.PrecioUnit;
            this.Cantidad = obj.Cantidad;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            return ORMDB<DetalleFactura>.SaveObject(this);
        }

        public bool DeleteObj()
        {
            return ORMDB<DetalleFactura>.DeleteObject(this);
        }
        public static List<DetalleFactura> FindAllStatic(string criterio=null, Comparison<DetalleFactura> compara=null)
        {
            var lista = ORMDB<DetalleFactura>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static DetalleFactura FindByKeyStatic(params object[] key)
        {
            return ORMDB<DetalleFactura>.FindbyKey(key);
        }
    }
}
