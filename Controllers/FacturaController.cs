using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Controllers
{
    public class FacturaController : Controller
    {
        public ActionResult Index(string cuil)
        {
            string criterio = null;
            if (!string.IsNullOrEmpty(cuil))
                criterio = "cuil_cliente='" + cuil + "'";
            // acceder al modelo para recuperar la informacion
            var facturas = Factura.FindAllStatic(criterio);
            var clientes = Cliente.FindAllStatic();

            // resguardar en el diccionario de intercambio con la pagina visual
            ViewData["Facturas"] = facturas;
            ViewData["CuilFiltro"] = cuil;            
            ViewData["Clientes"] = clientes;
            // mostrar la pagina.
            return View();
        }

        public ActionResult Detail(int nro, int serie, string letra)
        {
            var facturas = Factura.FindAllStatic("nro=" + nro + " and serie=" + serie + " and letra='" + letra + "'");
            if (facturas == null || facturas.Count == 0)
                return Redirect("/Factura");

            var fact = facturas[0];
            var detalles = DetalleFactura.FindAllStatic("nro_fact=" + nro + " and serie_fact=" + serie + " and letra_fact='" + letra + "'");
            // resguardar en el diccionario de intercambio con la pagina visual
            ViewData["Factura"] = fact;
            ViewData["Detalles"] = detalles;
            return View();
        }
    }
}
