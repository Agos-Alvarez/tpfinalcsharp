using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nautilus.db.orm;

namespace Nautilus.db
{
    public partial class Producto : BaseClass, IAccessDB<Producto>
    {  
        public event ValidarClaseDelegate ValidacionProductoGuardar;
        public List<Producto> FindAll()
        {
            return this.FindAll(null);
        }
        public List<Producto> FindAll(string criterio)
        {
            return ORMDB<Producto>.FindAll(criterio); 
        }
        public Producto FindbyKey(params object[] key)
        {
            var obj = ORMDB<Producto>.FindbyKey(key);
            this.Codigo = obj.Codigo;
            this.CodLote = obj.CodLote;
            this.Descripcion = obj.Descripcion;
            this.Contenido = obj.Contenido;
            this.Precio = obj.Precio;
            this.Stock = obj.Stock;
            this.Disponible = obj.Disponible;
            this.SetIsObjFromDB();
            return this;
        }
        public bool SaveObj()
        {
            if (!this.IsNew)
            {
                if (this.ValidacionProductoGuardar != null)
                {
                    if(Descripcion == "" )
                        ValidacionProductoGuardar("No se puede poner Descripcion vacio");
                }
            }
            return ORMDB<Producto>.SaveObject(this);
        }
        public static List<Producto> FindAllStatic(string criterio=null, Comparison<Producto> compara=null)
        {
            var lista = ORMDB<Producto>.FindAll(criterio);
            if (compara != null)
                lista.Sort(compara);
            return lista;
        }        

        public static Producto FindByKeyStatic(params object[] key)
        {
            return ORMDB<Producto>.FindbyKey(key);
        }
    }
}
