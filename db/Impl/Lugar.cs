using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Lugar : BaseClass, IAccessDB<Lugar>
    {  
        public event ValidarClaseDelegate ValidacionLugarGuardar;
        public List<Lugar> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Lugar> FindAll(string criterio)
        {
            return ORMDB<Lugar>.FindAll(criterio); 
        }
        public Lugar FindbyKey(params object[] key)
        {
            var obj = ORMDB<Lugar>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.Nombre = obj.Nombre;
            this.CodPostal = obj.CodPostal;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionLugarGuardar != null)
                {
                    if(Nombre == "" )
                        ValidacionLugarGuardar("No se puede poner Nombre vacio");
                }
            }
            return ORMDB<Lugar>.SaveObject(this);
        }
        public static List<Lugar> FindAllStatic(string criterio=null, Comparison<Lugar> compara=null)
        {
            var lista = ORMDB<Lugar>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }
        public bool DeleteObj()
        {
            return ORMDB<Lugar>.DeleteObject(this);
        }
        public static Lugar FindByKeyStatic(params object[] key)
        {
            return ORMDB<Lugar>.FindbyKey(key);
        }
    }
}
