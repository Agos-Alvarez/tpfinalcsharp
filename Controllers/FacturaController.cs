using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class FacturaController : Controller
    {
        public ActionResult Index(string cuil)
        {
            string criterio = null;
            if (!string.IsNullOrEmpty(cuil))
                criterio = "cuil_cliente='" + cuil + "'";
            var facturas = Factura.FindAllStatic(criterio);
            var clientes = Cliente.FindAllStatic();
            ViewData["Facturas"] = facturas;
            ViewData["CuilFiltro"] = cuil;
            ViewData["Clientes"] = clientes;
            return View();
        }

        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var facturas = Factura.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                facturas = facturas.Where(f =>
                    (f.Letra + f.Serie.ToString("D4") + "-" + f.Nro.ToString("D8")).ToLower().Contains(s) ||
                    f.Fecha.ToString("dd/MM/yyyy").Contains(s) ||
                    (f.ClienteObj != null && f.ClienteObj.RazonSocial.ToLower().Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "nro": facturas = asc ? facturas.OrderBy(f => f.Nro).ToList() : facturas.OrderByDescending(f => f.Nro).ToList(); break;
                case "fecha": facturas = asc ? facturas.OrderBy(f => f.Fecha).ToList() : facturas.OrderByDescending(f => f.Fecha).ToList(); break;
                case "letra": facturas = asc ? facturas.OrderBy(f => f.Letra).ToList() : facturas.OrderByDescending(f => f.Letra).ToList(); break;
                default: facturas = facturas.OrderByDescending(f => f.Fecha).ToList(); break;
            }

            int total = facturas.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            ViewData["Facturas"] = facturas.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return View();
        }

        public ActionResult ExportarListado(string search)
        {
            var facturas = Factura.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                facturas = facturas.Where(f =>
                    f.Letra.ToLower().Contains(s) ||
                    f.Nro.ToString().Contains(s) ||
                    (f.ClienteObj != null && f.ClienteObj.RazonSocial.ToLower().Contains(s))
                ).ToList();
            }

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Factura,Fecha,Cliente,MedioPago,Total");
            foreach (var f in facturas)
            {
                var detalles = DetalleFactura.FindAllStatic("nro_fact=" + f.Nro + " and serie_fact=" + f.Serie + " and letra_fact='" + f.Letra + "'");
                float total = 0;
                if (detalles != null) total = detalles.Sum(d => d.PrecioUnit * d.Cantidad);
                csv.AppendFormat("{0},{1},{2},{3},{4}\r\n",
                    f.Letra + f.Serie.ToString("D4") + "-" + f.Nro.ToString("D8"),
                    f.Fecha.ToString("dd/MM/yyyy"),
                    EscapeCsv(f.ClienteObj != null ? f.ClienteObj.RazonSocial : "-"),
                    EscapeCsv(f.MedioPagoObj != null ? f.MedioPagoObj.Descripcion : "-"),
                    total.ToString("N2"));
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "facturas.csv");
        }

        public ActionResult Detail(int nro, int serie, string letra)
        {
            var facturas = Factura.FindAllStatic("nro=" + nro + " and serie=" + serie + " and letra='" + letra + "'");
            if (facturas == null || facturas.Count == 0)
                return Redirect("/Factura");

            var fact = facturas[0];
            var detalles = DetalleFactura.FindAllStatic("nro_fact=" + nro + " and serie_fact=" + serie + " and letra_fact='" + letra + "'");
            ViewData["Productos"] = Producto.FindAllStatic();
            ViewData["Factura"] = fact;
            ViewData["Detalles"] = detalles;
            return View();
        }

        public ActionResult Show(int nro, int serie, string letra)
        {
            var facturas = Factura.FindAllStatic("nro=" + nro + " and serie=" + serie + " and letra='" + letra + "'");
            if (facturas == null || facturas.Count == 0)
                return Redirect("/Factura");

            ViewData["Factura"] = facturas[0];
            ViewData["Detalles"] = DetalleFactura.FindAllStatic("nro_fact=" + nro + " and serie_fact=" + serie + " and letra_fact='" + letra + "'");
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int nro, int serie, string letra)
        {
            // Primero borrar los renglones
            var detalles = DetalleFactura.FindAllStatic("nro_fact=" + nro + " and serie_fact=" + serie + " and letra_fact='" + letra + "'");
            if (detalles != null)
            {
                foreach (var d in detalles)
                    d.DeleteObj();
            }

            // Ahora borrar la factura
            var facturas = Factura.FindAllStatic("nro=" + nro + " and serie=" + serie + " and letra='" + letra + "'");
            if (facturas != null && facturas.Count > 0)
            {
                if (facturas[0].DeleteObj())
                    TempData["Success"] = "Factura eliminada correctamente.";
                else
                    TempData["Error"] = "No se pudo eliminar la factura.";
            }

            return Redirect("/Factura");
        }

        private FacturaModel CargarListas(FacturaModel model = null)
        {
            if (model == null) model = new FacturaModel();
            var clientes = Cliente.FindAllStatic();
            model.ClientesList = clientes != null
                ? clientes.Select(c => new SelectListItem { Value = c.Cuil, Text = c.RazonSocial }).ToList()
                : new List<SelectListItem>();

            var medios = MedioPago.FindAllStatic();
            model.MediosPagoList = medios != null
                ? medios.Select(m => new SelectListItem { Value = m.Codigo.ToString(), Text = m.Descripcion }).ToList()
                : new List<SelectListItem>();

            return model;
        }

        public ActionResult Create()
        {
            var model = CargarListas();
            model.IsNew = true;
            model.Fecha = DateTime.Today;
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(FacturaModel model)
        {
            if (!ModelState.IsValid)
                return View(CargarListas(model));

            var nuevaFactura = new Factura
            {
                Nro = model.Nro,
                Serie = model.Serie,
                Letra = model.Letra,
                Fecha = model.Fecha,
                CuilCliente = model.CuilCliente,
                CodMpago = model.CodMpago
            };

            if (nuevaFactura.SaveObj())
                return Redirect("/Factura/Detail?nro=" + model.Nro + "&serie=" + model.Serie + "&letra=" + model.Letra);

            ModelState.AddModelError("", "Error interno al guardar la factura.");
            return View(CargarListas(model));
        }

        [HttpPost]
        public ActionResult AddDetalle(int nro_fact, int serie_fact, string letra_fact,
                                       int cod_producto, int cantidad, string precio_unit)
        {
            string redirectUrl = "/Factura/Detail?nro=" + nro_fact + "&serie=" + serie_fact + "&letra=" + letra_fact;

            float precioFloat = 0;
            float.TryParse(precio_unit,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out precioFloat);

            var producto = Producto.FindByKeyStatic(cod_producto);
            if (producto == null)
            {
                TempData["Error"] = "Producto no encontrado.";
                return Redirect(redirectUrl);
            }

            if (cantidad > (int)producto.Stock)
            {
                TempData["Error"] = "Stock insuficiente. Disponible: " + (int)producto.Stock + " unidades.";
                return Redirect(redirectUrl);
            }

            var detallesActuales = DetalleFactura.FindAllStatic("nro_fact=" + nro_fact +
                " and serie_fact=" + serie_fact + " and letra_fact='" + letra_fact + "'");
            int proximoRenglon = 1;
            if (detallesActuales != null && detallesActuales.Count > 0)
                proximoRenglon = detallesActuales.Max(d => d.Renglon) + 1;

            var nuevoDetalle = new DetalleFactura
            {
                NroFact = nro_fact,
                SerieFact = serie_fact,
                LetraFact = letra_fact,
                Renglon = proximoRenglon,
                CodProducto = cod_producto,
                Cantidad = cantidad,
                PrecioUnit = precioFloat
            };

            if (nuevoDetalle.SaveObj())
            {
                producto.Stock -= cantidad;
                producto.SetIsObjFromDB();
                producto.SaveObj();
                TempData["Success"] = "Renglon agregado correctamente.";
            }
            else
            {
                TempData["Error"] = "Error al guardar el renglon.";
            }

            return Redirect(redirectUrl);
        }

        private string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}