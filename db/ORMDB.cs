using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Npgsql;
using System.Reflection;
using Nautilus.db.orm;
using Nautilus.db;

namespace Nautilus.db
{
    /*
     Clase de Uso Generica segun el tipo pasado por parametros. Consume informacion de metadata de la clase para armar las cadenas SQL.
     */
    public class ORMDB<T> where T : BaseClass , new()
    {
        
        public static List<T> FindAll(string criteria)
        {
            Type clase = typeof(T);
            // Obtener conjunto de atributos publicos de la clase para generar el listado de campos con los cuales se mapea la clase.
            var props = MetaDataClass.GetProps(clase);
            
            List<T> lista =  new List<T>();
            DataTable dt = AccessDB.GetExecuteSQL(
                String.Format(
                    "select {0} from {1} {2};",
                    // listado de nombre de columnas - Obtenido desde la metadata de los atributos publicos de la clase
                    String.Join(",",props.Select(pp => pp.GetCustomAttributes(typeof(PropiedadAttribute), true)[0])),
                    // nombre de la tabla - Obtenido desde la metadata de la clase
                    MetaDataClass.GetTable(clase),
                    (criteria==null? "" : String.Format(" where {0}",criteria))
                    )
             ); 
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; ++i)
                {
                    T obj = new T();
                     // Para cada propiedad customizada con metadata, inicializar con datos obtenidos desde la Base.
                    foreach (PropertyInfo prop in props)
                    {
                        string propName = (prop.GetCustomAttributes(typeof(PropiedadAttribute), true)[0] as PropiedadAttribute).Name;
                        Type t = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                        object safeValue = (dt.Rows[i][propName] == DBNull.Value) ? null : Convert.ChangeType(dt.Rows[i][propName], t);

                        prop.SetValue(obj, safeValue, null);                        
                        
                    }
                    obj.SetIsObjFromDB();
                    
                    lista.Add(obj);
                }
            }            
            return lista;
        }
        public static T FindbyKey(params object[] key)
        {
            string colKey = "";
            string colVal = "";
            Type clase = typeof(T);
            var props = MetaDataClass.GetProps(clase);
            foreach (var prop in props)
            {
                PropiedadAttribute propAt = (prop.GetCustomAttributes(typeof(PropiedadAttribute), true)[0] as PropiedadAttribute);
                if (propAt.EsClave)
                {
                    colKey = propAt.Name;
                    object val = key.GetValue(0);
                    if (propAt.Tipo == typeof(string))
                        colVal = String.Format("'{0}'", val);
                    else if (propAt.Tipo == typeof(bool))
                        colVal = val.ToString().ToLower();
                    else
                        colVal = val.ToString();
                    break;
                }
            }

            List<T> listObj = FindAll(String.Format("{0}={1}", colKey, colVal));
            if (listObj == null)
            {
                return null;
            }
            else
                if (listObj.Count == 0)
                    return null;
            return listObj[0];
        }
        private static string FormatSqlValue(PropertyInfo prop, object val)
        {
            if (val == null || val == DBNull.Value)
                return "NULL";
            Type t = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            if (t == typeof(string))
                return String.Format("'{0}'", val);
            if (t == typeof(DateTime))
            {
                PropiedadAttribute pa = (prop.GetCustomAttributes(typeof(PropiedadAttribute), true)[0] as PropiedadAttribute);
                if (pa.Format.IndexOf("HH") != -1)
                    return String.Format("TO_TIMESTAMP('{0}','{1}')", Convert.ToDateTime(val).ToString(pa.Format), "HH24:MI:SS");
                return String.Format("'{0}'", Convert.ToDateTime(val).ToString(pa.Format));
            }
            if (t == typeof(int) || t == typeof(long) || t == typeof(short))
                return val.ToString();
            if (t == typeof(float) || t == typeof(double) || t == typeof(decimal))
                return String.Format("{0:F2}", val).Replace(",", ".");
            if (t == typeof(bool))
                return val.ToString().ToLower();
            return val.ToString();
        }

        public static bool SaveObject(T obj)
        {
            string sql = "";
            var clase  = typeof(T);
            var props = MetaDataClass.GetProps(clase);
            var table = MetaDataClass.GetTable(clase);
            bool KeyAutoGen = false;
            string whereCondicion="";
            string propKey = "";
            List<string> listValues = new List<string>();

            if (obj.IsNew)
            {                
                foreach (var prop in props)
                {
                    PropiedadAttribute propAt = (prop.GetCustomAttributes(typeof(PropiedadAttribute), true)[0] as PropiedadAttribute);
                    if (!propAt.EsClave)
                    {
                        object val = prop.GetValue(obj, null);
                        listValues.Add(FormatSqlValue(prop, val));
                    }
                    else
                    {
                        propKey = propAt.Name;
                        if (propAt.EsAutoGenerado)
                        {
                            KeyAutoGen = true;
                            listValues.Add(String.Format("coalesce((select max({0})+1 from {1}),1)", propAt.Name, table));
                        }
                        else
                        {
                            object val = prop.GetValue(obj, null);
                            listValues.Add(FormatSqlValue(prop, val));
                        }                        
                    }
                }
                sql = String.Format("insert into {0} ({1}) values ({2}){3};",
                    table,
                    String.Join(",", props.Select(pd => (pd.GetCustomAttributes(false)[0] as PropiedadAttribute).Name).ToList()),
                    String.Join(",", listValues),
                    KeyAutoGen ? String.Format(" RETURNING {0}", propKey) : "");
                sql = sql.Replace("'0001-00-01'", "NULL");
            }
            else
            {
                foreach (var prop in props)
                {
                    PropiedadAttribute propAt = (prop.GetCustomAttributes(typeof(PropiedadAttribute), true)[0] as PropiedadAttribute);
                    if (!propAt.EsClave)
                    {
                        object val = prop.GetValue(obj, null);
                        listValues.Add(String.Format("{0}={1}", propAt.Name, FormatSqlValue(prop, val)));
                    }
                    else
                    {
                        object val = prop.GetValue(obj, null);
                        whereCondicion = String.Format("{0}={1}", propAt.Name, FormatSqlValue(prop, val));
                    }
                }
                sql = String.Format("update {0} set {1} where {2}", table, String.Join(",", listValues), whereCondicion);
            }
            // ejecutar sql 
            DataTable dt = AccessDB.GetExecuteSQL(sql);
            // aplicar a clases auditables, si implementa la interface registrar la informacion en la tabla de Auditoria
            //if (obj is IAuditable)
            //{
            //    IAuditable IObj = obj as IAuditable;
            //    // Registro de auditoria de la clase.
            //    //Logger.Log();
            //}
            if (obj.IsNew && KeyAutoGen)
                props[0].SetValue(obj, Convert.ChangeType(dt.Rows[0][propKey], props[0].PropertyType), null);
            obj.SetIsObjFromDB();
  
            return true;
        }

        public static bool DeleteObject(T obj)
        {
            try
            {
                var clase = typeof(T);
                var props = MetaDataClass.GetProps(clase);
                var table = MetaDataClass.GetTable(clase);
                string whereCondicion = "";

                foreach (var prop in props)
                {
                    PropiedadAttribute propAt = (prop.GetCustomAttributes(typeof(PropiedadAttribute), true)[0] as PropiedadAttribute);
                    if (propAt.EsClave)
                    {
                        object val = prop.GetValue(obj, null);
                        whereCondicion = String.Format("{0}={1}", propAt.Name, FormatSqlValue(prop, val));
                        break;
                    }
                }

                if (string.IsNullOrEmpty(whereCondicion))
                    return false;

                string sql = String.Format("delete from {0} where {1}", table, whereCondicion);
                AccessDB.GetExecuteSQL(sql);
                return true;
            }
            catch
            {
                return false;
            }
        }

        internal static Producto FindbyKeyEstatic(int cod_producto)
        {
            throw new NotImplementedException();
        }
    }    
}
