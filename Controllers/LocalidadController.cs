using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;
using Newtonsoft.Json;

namespace WebDemo.Controllers
{
    public class LocalidadController : Controller
    {
        public ActionResult Index()
        {
            var localidades = Localidad.FindAllStatic();            
            return View(localidades);
        }

        public ActionResult Create()
        {
            var model = new LocalidadModel { IsNew = true };
            return View(model);
        }
                
        [HttpPost]
        public ActionResult Create(LocalidadModel model)
        {
            model.IsNew = true;
            if (!ModelState.IsValid)
                return View(model);
                
            Localidad loc = new Localidad { Codigo = model.CodigoPostal, Nombre = model.Nombre };

            if (loc.SaveObj())
            {
                TempData["Success"] = "Localidad creada correctamente.";
                return Redirect("/Localidad");
            }

            ModelState.AddModelError("", "Error al crear la localidad.");
            return View(model);            
        }

        public ActionResult Show(int codigo)
        {
            var loc = Localidad.FindByKeyStatic(codigo);
            if (loc == null)
                return Redirect("/Localidad");
            var model = new LocalidadModel { CodigoPostal = loc.Codigo, Nombre = loc.Nombre, IsNew = false };
            return View(model);
        }

        [HttpPost]
        public ActionResult Update(LocalidadModel model)
        {
            if (!ModelState.IsValid)
                return View("Show", model);

            Localidad loc = Localidad.FindByKeyStatic(model.CodigoPostal);
            if (loc == null)
                return Redirect("/Localidad");

            loc.Nombre = model.Nombre;

            if (loc.SaveObj())
            {
                TempData["Success"] = "Localidad actualizada correctamente.";
                return Redirect("/Localidad");
            }

            ModelState.AddModelError("", "Error al actualizar la localidad.");
            return View("Show", model);
        }

        [HttpPost]
        public ActionResult Delete(int codigo)
        {
            Localidad loc = Localidad.FindByKeyStatic(codigo);
            if (loc != null)
            {
                if (loc.DeleteObj())
                    TempData["Success"] = "Localidad eliminada correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar la localidad porque esta siendo utilizada por otros registros.";
            }
            return Redirect("/Localidad");
        }
        
        public ActionResult Listar()
        {
            var datatable = new DataTableLocalidad { data = Localidad.FindAllStatic().Select(e => new LocalidadModel { CodigoPostal = e.Codigo, Nombre = e.Nombre }).ToList() };
            return Content(JsonConvert.SerializeObject(datatable));
        }

       public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var localidades = Localidad.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                localidades = localidades.Where(l =>
                    l.Codigo.ToString().Contains(s) ||
                    (l.Nombre ?? "").ToLower().Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "codigo":
                    localidades = asc ? localidades.OrderBy(l => l.Codigo).ToList()
                                      : localidades.OrderByDescending(l => l.Codigo).ToList();
                    break;
                case "nombre":
                    localidades = asc ? localidades.OrderBy(l => l.Nombre).ToList()
                                      : localidades.OrderByDescending(l => l.Nombre).ToList();
                    break;
                default:
                    localidades = localidades.OrderBy(l => l.Nombre).ToList();
                    break;
            }

            int total = localidades.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = localidades
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LocalidadModel
                {
                    CodigoPostal = l.Codigo,
                    Nombre = l.Nombre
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

        public ActionResult ExportarListado(string search, string sortField, string sortDir)
        {
            var localidades = Localidad.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                localidades = localidades.Where(l =>
                    l.Codigo.ToString().Contains(s) ||
                    (l.Nombre ?? "").ToLower().Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "codigo":
                    localidades = asc ? localidades.OrderBy(l => l.Codigo).ToList()
                                      : localidades.OrderByDescending(l => l.Codigo).ToList();
                    break;
                case "nombre":
                    localidades = asc ? localidades.OrderBy(l => l.Nombre).ToList()
                                      : localidades.OrderByDescending(l => l.Nombre).ToList();
                    break;
                default:
                    localidades = localidades.OrderBy(l => l.Nombre).ToList();
                    break;
            }

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo Postal;Nombre");
            foreach (var l in localidades)
            {
                csv.AppendFormat("{0};{1}\r\n",
                    l.Codigo,
                    EscapeCsvLoc(l.Nombre));
            }

            return File(
                System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8",
                "localidades.csv");
        }

        private static string EscapeCsvLoc(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
