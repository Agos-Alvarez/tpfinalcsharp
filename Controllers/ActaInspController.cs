using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class ActaInspController : Controller
    {
        private ActaInspModel CargarListas(ActaInspModel model = null)
        {
            if (model == null) model = new ActaInspModel();
            model.CampaniasList = CampaniaStatic.GetListado();
            model.InspectoresList = InspectorStatic.GetListado();
            return model;
        }

        // GET /ActaInsp/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = ActaInsp.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => ToViewList(a)).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /ActaInsp/Create
        public ActionResult Create()
        {
            var model = CargarListas();
            model.IsNew = true;
            model.Fecha = DateTime.Today;
            model.Anulada = false;
            return View(model);
        }

        // POST /ActaInsp/Create
        [HttpPost]
        public ActionResult Create(ActaInspModel model)
        {
            CargarListas(model);
            // Descargo y Anulada no se cargan en el alta
            ModelState.Remove("Descargo");
            ModelState.Remove("Anulada");

            if (!ModelState.IsValid)
                return View(model);

            var a = new ActaInsp
            {
                Fecha = model.Fecha,
                CodCamp = model.CodCamp,
                MatInspector = model.MatInspector,
                Observaciones = model.Observaciones,
                Descargo = "",
                Importe = model.Importe,
                Anulada = false
            };

            if (a.SaveObj())
            {
                TempData["Success"] = "Acta de infraccion creada correctamente.";
                return Redirect("/ActaInsp");
            }

            ModelState.AddModelError("", "Error al crear el acta.");
            return View(model);
        }

        // GET /ActaInsp/Show?codigo=X
        public ActionResult Show(int codigo)
        {
            var a = ActaInsp.FindByKeyStatic(codigo);
            if (a == null) return Redirect("/ActaInsp");

            var model = CargarListas();
            model.Codigo = a.Codigo;
            model.Fecha = a.Fecha;
            model.CodCamp = a.CodCamp;
            model.MatInspector = a.MatInspector;
            model.Observaciones = a.Observaciones;
            model.Descargo = a.Descargo;
            model.Importe = a.Importe;
            model.Anulada = a.Anulada;
            model.IsNew = false;

            if (a.CampaniaObj != null && a.CampaniaObj.BarcoObj != null)
            {
                ViewData["MatBarco"] = a.CampaniaObj.MatBarco;
                ViewData["BarcoNombre"] = a.CampaniaObj.BarcoObj.Nombre;
            }
            return View(model);
        }

        // POST /ActaInsp/Update
        [HttpPost]
        public ActionResult Update(ActaInspModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("Show", model);

            var a = ActaInsp.FindByKeyStatic(model.Codigo);
            if (a == null)
            {
                ModelState.AddModelError("", "Acta no encontrada.");
                return View("Show", model);
            }

            a.Fecha = model.Fecha;
            a.CodCamp = model.CodCamp;
            a.MatInspector = model.MatInspector;
            a.Observaciones = model.Observaciones;
            a.Descargo = model.Descargo ?? "";
            a.Importe = model.Importe;
            // Solo se puede anular si hay descargo
            a.Anulada = model.Anulada && !string.IsNullOrWhiteSpace(model.Descargo);
            a.SetIsObjFromDB();

            if (a.SaveObj())
            {
                TempData["Success"] = "Acta actualizada correctamente.";
                return Redirect("/ActaInsp");
            }

            ModelState.AddModelError("", "Error al actualizar el acta.");
            return View("Show", model);
        }

        // GET /ActaInsp/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var actas = ActaInsp.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                actas = actas.Where(a =>
                    (a.Observaciones ?? "").ToLower().Contains(s) ||
                    (a.InspectorObj != null && a.InspectorObj.Nombre.ToLower().Contains(s)) ||
                    (a.CampaniaObj != null && a.CampaniaObj.BarcoObj != null &&
                     a.CampaniaObj.BarcoObj.Nombre.ToLower().Contains(s)) ||
                    a.Fecha.ToString("dd/MM/yyyy").Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "fecha":
                    actas = asc ? actas.OrderBy(a => a.Fecha).ToList()
                                : actas.OrderByDescending(a => a.Fecha).ToList();
                    break;
                case "inspector":
                    actas = asc
                        ? actas.OrderBy(a => a.InspectorObj != null ? a.InspectorObj.Nombre : "").ToList()
                        : actas.OrderByDescending(a => a.InspectorObj != null ? a.InspectorObj.Nombre : "").ToList();
                    break;
                case "importe":
                    actas = asc ? actas.OrderBy(a => a.Importe).ToList()
                                : actas.OrderByDescending(a => a.Importe).ToList();
                    break;
                default:
                    actas = actas.OrderByDescending(a => a.Fecha).ToList();
                    break;
            }

            int total = actas.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = actas
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => ToViewList(a)).ToList();

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /ActaInsp/ExportarListado
        public ActionResult ExportarListado(string search, string sortField, string sortDir)
        {
            var actas = ActaInsp.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                actas = actas.Where(a =>
                    (a.Observaciones ?? "").ToLower().Contains(s) ||
                    (a.InspectorObj != null && a.InspectorObj.Nombre.ToLower().Contains(s))
                ).ToList();
            }

            actas = actas.OrderByDescending(a => a.Fecha).ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo;Fecha;Campana;Inspector;Observaciones;Importe;Anulada");
            foreach (var a in actas)
            {
                var campDesc = a.CampaniaObj != null
                    ? string.Format("#{0} {1}", a.CampaniaObj.Codigo,
                        a.CampaniaObj.BarcoObj != null ? a.CampaniaObj.BarcoObj.Nombre : "")
                    : "";
                csv.AppendFormat("{0};{1};{2};{3};{4};{5};{6}\r\n",
                    a.Codigo,
                    a.Fecha.ToString("dd/MM/yyyy"),
                    EscapeCsv(campDesc),
                    EscapeCsv(a.InspectorObj != null ? a.InspectorObj.Nombre : ""),
                    EscapeCsv(a.Observaciones),
                    a.Importe.ToString("F2"),
                    a.Anulada ? "Si" : "No");
            }

            return File(
                System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8",
                "actas_infracciones.csv");
        }

        private static ActaInspModelViewList ToViewList(ActaInsp a)
        {
            var campDesc = a.CampaniaObj != null
                ? string.Format("#{0} - {1}", a.CampaniaObj.Codigo,
                    a.CampaniaObj.BarcoObj != null ? a.CampaniaObj.BarcoObj.Nombre : "")
                : a.CodCamp.ToString();
            return new ActaInspModelViewList
            {
                Codigo = a.Codigo,
                CodCamp = a.CodCamp,
                Fecha = a.Fecha.ToString("dd/MM/yyyy"),
                Campania = campDesc,
                Inspector = a.InspectorObj != null ? a.InspectorObj.Nombre : "",
                Observaciones = a.Observaciones,
                Importe = a.Importe,
                Anulada = a.Anulada
            };
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}