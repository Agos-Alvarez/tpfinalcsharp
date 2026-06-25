using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class LugarController : Controller
    {
        // GET /Lugar/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Lugar.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LugarModelViewList
                {
                    Codigo = l.Codigo,
                    Nombre = l.Nombre,
                    Localidad = localidades.ContainsKey(l.CodPostal) ? localidades[l.CodPostal].Nombre : ""
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Lugar/Create
        public ActionResult Create()
        {
            var model = new LugarModel();
            model.LocalidadesList = LocalidadStatic.GetListado();
            model.IsNew = true;
            return View(model);
        }

        // POST /Lugar/Create
        [HttpPost]
        public ActionResult Create(LugarModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View(model);

            var lugar = new Lugar();
            lugar.Nombre = model.Nombre;
            lugar.CodPostal = model.CodPostal;

            if (lugar.SaveObj())
            {
                TempData["Success"] = "Lugar creado correctamente.";
                return Redirect("/Lugar");
            }

            ModelState.AddModelError("", "Error al crear el lugar.");
            return View(model);
        }

        // GET /Lugar/Show/5
        public ActionResult Show(int id)
        {
            var lugar = Lugar.FindByKeyStatic(id);
            if (lugar == null)
                return Redirect("/Lugar");

            var model = new LugarModel
            {
                Codigo = lugar.Codigo,
                Nombre = lugar.Nombre,
                CodPostal = lugar.CodPostal,
                IsNew = false,
                LocalidadesList = LocalidadStatic.GetListado()
            };
            return View(model);
        }

        // POST /Lugar/Update
        [HttpPost]
        public ActionResult Update(LugarModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View("Show", model);

            var lugar = Lugar.FindByKeyStatic(model.Codigo);
            lugar.Nombre = model.Nombre;
            lugar.CodPostal = model.CodPostal;
            lugar.SetIsObjFromDB();

            if (lugar.SaveObj())
            {
                TempData["Success"] = "Lugar actualizado correctamente.";
                return Redirect("/Lugar");
            }

            ModelState.AddModelError("", "Error al actualizar el lugar.");
            return View("Show", model);
        }
        // POST /Lugar/Eliminar
        [HttpPost]
        public ActionResult Delete(int codigo)
        {
            var obj = Lugar.FindByKeyStatic(codigo);  
            if (obj != null)
            {
                if (obj.DeleteObj())
                    TempData["Success"] = "Eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar porque tiene registros asociados.";
            }
            return Redirect("/Lugar");  
        }

        // GET /Lugar/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var lugares = Lugar.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                lugares = lugares.Where(l =>
                    (l.Nombre ?? "").Contains(s) ||
                    (localidades.ContainsKey(l.CodPostal) && (localidades[l.CodPostal].Nombre ?? "").Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "codigo":
                    lugares = asc ? lugares.OrderBy(l => l.Codigo).ToList()
                                  : lugares.OrderByDescending(l => l.Codigo).ToList();
                    break;
                case "localidad":
                    lugares = asc
                        ? lugares.OrderBy(l => localidades.ContainsKey(l.CodPostal) ? localidades[l.CodPostal].Nombre : "").ToList()
                        : lugares.OrderByDescending(l => localidades.ContainsKey(l.CodPostal) ? localidades[l.CodPostal].Nombre : "").ToList();
                    break;
                default:
                    lugares = lugares.OrderBy(l => l.Nombre).ToList();
                    break;
            }

            int total = lugares.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = lugares
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LugarModelViewList
                {
                    Codigo = l.Codigo,
                    Nombre = l.Nombre,
                    Localidad = localidades.ContainsKey(l.CodPostal) ? localidades[l.CodPostal].Nombre : ""
                }).ToList();

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }


        // GET /Lugar/ExportarListado
        public ActionResult ExportarListado()
        {
            var lugares = Lugar.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo,Nombre,Localidad");
            foreach (var l in lugares)
            {
                csv.AppendFormat("{0},{1},{2}\r\n",
                    l.Codigo,
                    EscapeCsv(l.Nombre),
                    EscapeCsv(localidades.ContainsKey(l.CodPostal) ? localidades[l.CodPostal].Nombre : ""));
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "lugares.csv");
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}