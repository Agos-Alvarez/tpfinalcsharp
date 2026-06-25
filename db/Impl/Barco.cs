using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Barco : BaseClass, IAccessDB<Barco>
    {  
        public event ValidarClaseDelegate ValidacionBarcoGuardar;
        public List<Barco> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Barco> FindAll(string criterio)
        {
            return ORMDB<Barco>.FindAll(criterio); 
        }
        public Barco FindbyKey(params object[] key)
        {
            var obj = ORMDB<Barco>.FindbyKey(key);
            this.Matricula = obj.Matricula;
            this.Nombre = obj.Nombre;
            this.AnioCrea = obj.AnioCrea;
            this.Capacidad = obj.Capacidad;
            this.Tipo = obj.Tipo;
            this.Activo = obj.Activo;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionBarcoGuardar != null)
                {
                    if(Nombre == "" )
                        ValidacionBarcoGuardar("No se puede poner Nombre vacio");
                }
            }
            return ORMDB<Barco>.SaveObject(this);
        }
        public static List<Barco> FindAllStatic(string criterio=null, Comparison<Barco> compara=null)
        {
            var lista = ORMDB<Barco>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static Barco FindByKeyStatic(params object[] key)
        {
            return ORMDB<Barco>.FindbyKey(key);
        }

        public bool DeleteObj()
        {
            return ORMDB<Barco>.DeleteObject(this);
        }
    }
}
