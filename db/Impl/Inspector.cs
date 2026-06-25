using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Inspector : BaseClass, IAccessDB<Inspector>
    {  
        public event ValidarClaseDelegate ValidacionInspectorGuardar;
        public List<Inspector> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Inspector> FindAll(string criterio)
        {
            return ORMDB<Inspector>.FindAll(criterio); 
        }
        public Inspector FindbyKey(params object[] key)
        {
            var obj = ORMDB<Inspector>.FindbyKey(key);
            this.Matricula = obj.Matricula;
            this.Nombre = obj.Nombre;
            this.Telefono = obj.Telefono;
            this.CodPostal = obj.CodPostal;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionInspectorGuardar != null)
                {
                    if(Nombre == "" )
                        ValidacionInspectorGuardar("No se puede poner Nombre vacio");
                }
            }
            return ORMDB<Inspector>.SaveObject(this);
        }
        public static List<Inspector> FindAllStatic(string criterio=null, Comparison<Inspector> compara=null)
        {
            var lista = ORMDB<Inspector>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }
        public bool DeleteObj()
        {
            return ORMDB<Inspector>.DeleteObject(this);
        }
        public static Inspector FindByKeyStatic(params object[] key)
        {
            return ORMDB<Inspector>.FindbyKey(key);
        }
    }
}
