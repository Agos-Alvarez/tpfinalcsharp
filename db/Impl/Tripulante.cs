using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Tripulante : BaseClass, IAccessDB<Tripulante>
    {  
        public event ValidarClaseDelegate ValidacionTripulanteGuardar;
        public List<Tripulante> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Tripulante> FindAll(string criterio)
        {
            return ORMDB<Tripulante>.FindAll(criterio); 
        }
        public Tripulante FindbyKey(params object[] key)
        {
            var obj = ORMDB<Tripulante>.FindbyKey(key);
            this.Cuil = obj.Cuil;
            this.Apellido = obj.Apellido;
            this.Nombres = obj.Nombres;
            this.Direccion = obj.Direccion;
            this.Telefono = obj.Telefono;
            this.CodPostal = obj.CodPostal;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionTripulanteGuardar != null)
                {
                    if(Apellido == "" )
                        ValidacionTripulanteGuardar("No se puede poner Apellido vacio");
                }
            }
            return ORMDB<Tripulante>.SaveObject(this);
        }
        public static List<Tripulante> FindAllStatic(string criterio=null, Comparison<Tripulante> compara=null)
        {
            var lista = ORMDB<Tripulante>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }
        public bool DeleteObj()
        {
            return ORMDB<Tripulante>.DeleteObject(this);
        }
        public static Tripulante FindByKeyStatic(params object[] key)
        {
            return ORMDB<Tripulante>.FindbyKey(key);
        }
    }
}
