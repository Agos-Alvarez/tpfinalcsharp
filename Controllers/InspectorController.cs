using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class InspectorController : Controller
    {
        // GET /Inspector/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Inspector.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InspectorModelViewList
                {
                    Matricula = i.Matricula,
                    Nombre = i.Nombre,
                    Telefono = i.Telefono,
                    Localidad = localidades.ContainsKey(i.CodPostal) ? localidades[i.CodPostal].Nombre : ""
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Inspector/Create
        public ActionResult Create()
        {
            var model = new InspectorModel
            {
                IsNew = true,
                LocalidadesList = LocalidadStatic.GetListado()
            };
            return View(model);
        }

        // POST /Inspector/Create
        [HttpPost]
        public ActionResult Create(InspectorModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View(model);

            var inspector = new Inspector();
            inspector.Matricula = model.Matricula;
            inspector.Nombre = model.Nombre;
            inspector.Telefono = model.Telefono ?? "";
            inspector.CodPostal = model.CodPostal;

            if (inspector.SaveObj())
            {
                TempData["Success"] = "Inspector creado correctamente.";
                return Redirect("/Inspector");
            }

            ModelState.AddModelError("", "Error al crear el inspector.");
            return View(model);
        }

        // GET /Inspector/Show/5  (5 = Matricula)
        public ActionResult Show(int id)
        {
            var inspector = Inspector.FindByKeyStatic(id);
            if (inspector == null)
                return Redirect("/Inspector");

            var model = new InspectorModel
            {
                Matricula = inspector.Matricula,
                Nombre = inspector.Nombre,
                Telefono = inspector.Telefono,
                CodPostal = inspector.CodPostal,
                IsNew = false,
                LocalidadesList = LocalidadStatic.GetListado()
            };
            return View(model);
        }

        // POST /Inspector/Update
        [HttpPost]
        public ActionResult Update(InspectorModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View("Show", model);

            var inspector = Inspector.FindByKeyStatic(model.Matricula);
            inspector.Nombre = model.Nombre;
            inspector.Telefono = model.Telefono ?? "";
            inspector.CodPostal = model.CodPostal;
            inspector.SetIsObjFromDB();

            if (inspector.SaveObj())
            {
                TempData["Success"] = "Inspector actualizado correctamente.";
                return Redirect("/Inspector");
            }

            ModelState.AddModelError("", "Error al actualizar el inspector.");
            return View("Show", model);
        }

        // POST /Inspector/Eliminar
        [HttpPost]
        public ActionResult Delete(int matricula)
        {
            var obj = Inspector.FindByKeyStatic(matricula);
            if (obj != null)
            {
                if (obj.DeleteObj())
                    TempData["Success"] = "Inspector eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar el insperctor porque tiene registros asociados.";
            }
            return Redirect("/Inspector");
        }

        // GET /Inspector/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var inspectores = Inspector.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                inspectores = inspectores.Where(i =>
                    (i.Nombre ?? "").Contains(s) ||
                    (i.Telefono ?? "").Contains(s) ||
                    i.Matricula.ToString().Contains(s) ||
                    (localidades.ContainsKey(i.CodPostal) && (localidades[i.CodPostal].Nombre ?? "").Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "matricula":
                    inspectores = asc ? inspectores.OrderBy(i => i.Matricula).ToList()
                                      : inspectores.OrderByDescending(i => i.Matricula).ToList();
                    break;
                case "localidad":
                    inspectores = asc
                        ? inspectores.OrderBy(i => localidades.ContainsKey(i.CodPostal) ? localidades[i.CodPostal].Nombre : "").ToList()
                        : inspectores.OrderByDescending(i => localidades.ContainsKey(i.CodPostal) ? localidades[i.CodPostal].Nombre : "").ToList();
                    break;
                default:
                    inspectores = inspectores.OrderBy(i => i.Nombre).ToList();
                    break;
            }

            int total = inspectores.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = inspectores
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InspectorModelViewList
                {
                    Matricula = i.Matricula,
                    Nombre = i.Nombre,
                    Telefono = i.Telefono,
                    Localidad = localidades.ContainsKey(i.CodPostal) ? localidades[i.CodPostal].Nombre : ""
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

        // GET /Inspector/ExportarListado
        public ActionResult ExportarListado()
        {
            var inspectores = Inspector.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Matricula,Nombre,Telefono,Localidad");
            foreach (var i in inspectores)
            {
                csv.AppendFormat("{0},{1},{2},{3}\r\n",
                    i.Matricula,
                    EscapeCsv(i.Nombre),
                    EscapeCsv(i.Telefono),
                    EscapeCsv(localidades.ContainsKey(i.CodPostal) ? localidades[i.CodPostal].Nombre : ""));
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "inspectores.csv");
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