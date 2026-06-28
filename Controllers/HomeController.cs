using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nautilus.db;

namespace WebDemo.Controllers
{
    [HandleError]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            // Totales generales
            var clientes = Cliente.FindAllStatic();
            var productos = Producto.FindAllStatic();
            var campanias = Campania.FindAllStatic();
            var facturas = Factura.FindAllStatic();
            var barcos = Barco.FindAllStatic();

            ViewData["TotalClientes"] = clientes != null ? clientes.Count : 0;
            ViewData["TotalProductos"] = productos != null ? productos.Count : 0;
            ViewData["TotalCampanias"] = campanias != null ? campanias.Count : 0;
            ViewData["TotalFacturas"] = facturas != null ? facturas.Count : 0;
            ViewData["TotalBarcos"] = barcos != null ? barcos.Count : 0;

            // Ultimas 5 facturas
            ViewData["UltimasFacturas"] = facturas != null
                ? facturas.OrderByDescending(f => f.Fecha).Take(5).ToList()
                : new List<Factura>();

            // Productos con stock bajo (menos de 10 unidades) y disponibles
            ViewData["StockBajo"] = productos != null
                ? productos.Where(p => p.Disponible && p.Stock < 10).OrderBy(p => p.Stock).Take(5).ToList()
                : new List<Producto>();

            // Campañas activas (sin fecha de finalización)
            ViewData["CampaniasActivas"] = campanias != null
                ? campanias.Where(c => c.FFinaliza >= DateTime.Today).OrderBy(c => c.FDesde).Take(5).ToList()
                : new List<Campania>();

            return View();
        }

        public ActionResult About()
        {
            return View();
        }
    }
}