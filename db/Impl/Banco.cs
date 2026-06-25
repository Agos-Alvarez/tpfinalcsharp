using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Banco : BaseClass, IAccessDB<Banco>
    {  
        public event ValidarClaseDelegate ValidacionBancoGuardar;
        public List<Banco> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Banco> FindAll(string criterio)
        {
            return ORMDB<Banco>.FindAll(criterio); 
        }
        public Banco FindbyKey(params object[] key)
        {
            var obj = ORMDB<Banco>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.Nombre = obj.Nombre;
            this.Direccion = obj.Direccion;
            this.Telefono = obj.Telefono;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionBancoGuardar != null)
                {
                    if(Nombre == "" )
                        ValidacionBancoGuardar("No se puede poner Nombre vacio");
                }
            }
            return ORMDB<Banco>.SaveObject(this);
        }
        public static List<Banco> FindAllStatic(string criterio=null, Comparison<Banco> compara=null)
        {
            var lista = ORMDB<Banco>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }
        public bool DeleteObj()
        {
            return ORMDB<Banco>.DeleteObject(this);  
        }
        public static Banco FindByKeyStatic(params object[] key)
        {
            return ORMDB<Banco>.FindbyKey(key);
        }
    }
}
