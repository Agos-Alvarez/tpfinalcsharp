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

            ModelState.AddModelError("", "Error interno al guardar la factura en la base de datos.");
            return View(CargarListas(model));
        }

        [HttpPost]
        public ActionResult AddDetalle(int nro_fact, int serie_fact, string letra_fact,
                                       int cod_producto, int cantidad, string precio_unit)
        {
            string redirectUrl = "/Factura/Detail?nro=" + nro_fact + "&serie=" + serie_fact + "&letra=" + letra_fact;

            // Parsear precio con punto como separador decimal
            float precioFloat = 0;
            float.TryParse(precio_unit,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out precioFloat);

            // Validar que el producto exista
            var producto = Producto.FindByKeyStatic(cod_producto);
            if (producto == null)
            {
                TempData["Error"] = "Producto no encontrado.";
                return Redirect(redirectUrl);
            }

            // Validar stock suficiente
            if (cantidad > (int)producto.Stock)
            {
                TempData["Error"] = "Stock insuficiente. Disponible: " + (int)producto.Stock + " unidades.";
                return Redirect(redirectUrl);
            }

            // Calcular proximo renglon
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
        

    }
}