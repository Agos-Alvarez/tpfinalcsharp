using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class MedioPago : BaseClass, IAccessDB<MedioPago>
    {  
        public event ValidarClaseDelegate ValidacionMedioPagoGuardar;
        public List<MedioPago> FindAll()
        {
            return this.FindAll(null);
        }
        public List<MedioPago> FindAll(string criterio)
        {
            return ORMDB<MedioPago>.FindAll(criterio); 
        }
        public MedioPago FindbyKey(params object[] key)
        {
            var obj = ORMDB<MedioPago>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.Descripcion = obj.Descripcion;
            this.CodBanco = obj.CodBanco;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionMedioPagoGuardar != null)
                {
                    if(Descripcion == "" )
                        ValidacionMedioPagoGuardar("No se puede poner Descripcion vacio");
                }
            }
            return ORMDB<MedioPago>.SaveObject(this);
        }
        public static List<MedioPago> FindAllStatic(string criterio=null, Comparison<MedioPago> compara=null)
        {
            var lista = ORMDB<MedioPago>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }
        public bool DeleteObj()
        {
            return ORMDB<MedioPago>.DeleteObject(this);
        }
        public static MedioPago FindByKeyStatic(params object[] key)
        {
            return ORMDB<MedioPago>.FindbyKey(key);
        }
    }
}
