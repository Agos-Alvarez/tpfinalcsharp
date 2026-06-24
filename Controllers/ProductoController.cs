using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class ProductoController : Controller
    {
        private ProductoModel CargarListas(ProductoModel model = null)
        {
            if (model == null) model = new ProductoModel();
            model.LotesList = LoteProdStatic.GetListado();
            return model;
        }

        
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Producto.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => ToViewList(p)).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        
        public ActionResult Create()
        {
            var model = CargarListas();
            model.IsNew = true;
            model.Disponible = true;
            return View(model);
        }

        
        [HttpPost]
        public ActionResult Create(ProductoModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View(model);

            var p = new Producto
            {
                CodLote = model.CodLote,
                Descripcion = model.Descripcion,
                Contenido = model.Contenido,
                Precio = model.Precio,
                Stock = model.Stock,
                Disponible = model.Disponible
            };

            if (p.SaveObj())
            {
                TempData["Success"] = "Producto creado correctamente.";
                return Redirect("/Producto");
            }

            ModelState.AddModelError("", "Error al crear el producto.");
            return View(model);
        }

        
        public ActionResult Show(int codigo)
        {
            var p = Producto.FindByKeyStatic(codigo);
            if (p == null) return Redirect("/Producto");

            var model = CargarListas();
            model.Codigo = p.Codigo;
            model.CodLote = p.CodLote;
            model.Descripcion = p.Descripcion;
            model.Contenido = p.Contenido;
            model.Precio = p.Precio;
            model.Stock = p.Stock;
            model.Disponible = p.Disponible;
            model.IsNew = false;
            return View(model);
        }

        
        [HttpPost]
        public ActionResult Update(ProductoModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("Show", model);

            var p = Producto.FindByKeyStatic(model.Codigo);
            if (p == null)
            {
                ModelState.AddModelError("", "Producto no encontrado.");
                return View("Show", model);
            }

            p.CodLote = model.CodLote;
            p.Descripcion = model.Descripcion;
            p.Contenido = model.Contenido;
            p.Precio = model.Precio;
            p.Stock = model.Stock;
            p.Disponible = model.Disponible;
            p.SetIsObjFromDB();

            if (p.SaveObj())
            {
                TempData["Success"] = "Producto actualizado correctamente.";
                return Redirect("/Producto");
            }

            ModelState.AddModelError("", "Error al actualizar el producto.");
            return View("Show", model);
        }

        
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var productos = Producto.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                productos = productos.Where(p =>
                    (p.Descripcion ?? "").ToLower().Contains(s) ||
                    (p.LoteProdObj != null && p.LoteProdObj.MateriaPObj != null
                     && p.LoteProdObj.MateriaPObj.CampaniaObj != null
                     && p.LoteProdObj.MateriaPObj.CampaniaObj.BarcoObj != null
                     && p.LoteProdObj.MateriaPObj.CampaniaObj.BarcoObj.Nombre.ToLower().Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "descripcion":
                    productos = asc ? productos.OrderBy(p => p.Descripcion).ToList()
                                    : productos.OrderByDescending(p => p.Descripcion).ToList();
                    break;
                case "precio":
                    productos = asc ? productos.OrderBy(p => p.Precio).ToList()
                                    : productos.OrderByDescending(p => p.Precio).ToList();
                    break;
                case "stock":
                    productos = asc ? productos.OrderBy(p => p.Stock).ToList()
                                    : productos.OrderByDescending(p => p.Stock).ToList();
                    break;
                default:
                    productos = productos.OrderBy(p => p.Descripcion).ToList();
                    break;
            }

            int total = productos.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = productos
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => ToViewList(p)).ToList();

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        
        public ActionResult ExportarListado(string search, string sortField, string sortDir)
        {
            var productos = Producto.FindAllStatic().OrderBy(p => p.Descripcion).ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo;Descripcion;Lote;Precio;Stock;Disponible");
            foreach (var p in productos)
            {
                var lote = p.LoteProdObj != null ? "#" + p.LoteProdObj.Codigo : p.CodLote.ToString();
                csv.AppendFormat("{0};{1};{2};{3};{4};{5}\r\n",
                    p.Codigo,
                    EscapeCsv(p.Descripcion),
                    EscapeCsv(lote),
                    p.Precio.ToString("F2"),
                    p.Stock,
                    p.Disponible ? "Si" : "No");
            }

            return File(
                System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8",
                "productos.csv");
        }

        private static ProductoModelViewList ToViewList(Producto p)
        {
            return new ProductoModelViewList
            {
                Codigo = p.Codigo,
                Descripcion = p.Descripcion,
                Lote = p.LoteProdObj != null ? "#" + p.LoteProdObj.Codigo : p.CodLote.ToString(),
                Precio = p.Precio,
                Stock = p.Stock,
                Disponible = p.Disponible
            };
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}