using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class BarcoController : Controller
    {
        // GET /Barco/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Barco.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BarcoModelViewList
                {
                    Matricula = b.Matricula,
                    Nombre = b.Nombre,
                    AnioCrea = b.AnioCrea,
                    Capacidad = b.Capacidad,
                    Tipo = b.Tipo,
                    Activo = b.Activo
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Barco/Create
        public ActionResult Create()
        {
            ViewData["TiposList"] = BarcoModel.TiposList;
            var model = new BarcoModel { IsNew = true, Activo = true };
            return View(model);
        }

        // POST /Barco/Create
        [HttpPost]
        public ActionResult Create(BarcoModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["TiposList"] = BarcoModel.TiposList;
                return View(model);
            }

            var barco = new Barco();
            barco.Matricula = model.Matricula;
            barco.Nombre = model.Nombre;
            barco.AnioCrea = model.AnioCrea;
            barco.Capacidad = model.Capacidad;
            barco.Tipo = model.Tipo;
            barco.Activo = model.Activo;

            if (barco.SaveObj())
            {
                TempData["Success"] = "Barco creado correctamente.";
                return Redirect("/Barco");
            }

            ModelState.AddModelError("", "Error al crear el barco.");
            ViewData["TiposList"] = BarcoModel.TiposList;
            return View(model);
        }

        // GET /Barco/Show/5
        public ActionResult Show(int id)
        {
            var barco = Barco.FindByKeyStatic(id);
            if (barco == null)
                return Redirect("/Barco");

            var model = new BarcoModel
            {
                Matricula = barco.Matricula,
                Nombre = barco.Nombre,
                AnioCrea = barco.AnioCrea,
                Capacidad = barco.Capacidad,
                Tipo = barco.Tipo,
                Activo = barco.Activo,
                IsNew = false
            };

            ViewData["TiposList"] = BarcoModel.TiposList;
            CargarDatosTripulacion(id);
            return View(model);
        }

        // POST /Barco/Update
        [HttpPost]
        public ActionResult Update(BarcoModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["TiposList"] = BarcoModel.TiposList;
                CargarDatosTripulacion(model.Matricula);
                return View("Show", model);
            }

            var barco = Barco.FindByKeyStatic(model.Matricula);
            barco.Nombre = model.Nombre;
            barco.AnioCrea = model.AnioCrea;
            barco.Capacidad = model.Capacidad;
            barco.Tipo = model.Tipo;
            barco.Activo = model.Activo;
            barco.SetIsObjFromDB();

            if (barco.SaveObj())
            {
                TempData["Success"] = "Barco actualizado correctamente.";
                return Redirect("/Barco");
            }

            ModelState.AddModelError("", "Error al actualizar el barco.");
            ViewData["TiposList"] = BarcoModel.TiposList;
            CargarDatosTripulacion(model.Matricula);
            return View("Show", model);
        }
        //POST /Barco/Eliminar 
        [HttpPost]
        public ActionResult Delete(int matricula)
        {
            var barco = Barco.FindByKeyStatic(matricula);
            if (barco != null)
            {
                if (barco.DeleteObj())
                    TempData["Success"] = "Barco eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar el barco porque tiene registros asociados.";
            }
            return Redirect("/Barco");
        }
        // POST /Barco/AsignarTripulante
        [HttpPost]
        public ActionResult AsignarTripulante(int matBarco, string cuilTripulante, string fDesde, string fHasta)
        {
            DateTime fechaDesde;
            if (!DateTime.TryParseExact(fDesde, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out fechaDesde))
            {
                TempData["Error"] = "Fecha de inicio invalida.";
                return Redirect("/Barco/Show/" + matBarco);
            }

            var nuevoTripulante = Tripulante.FindByKeyStatic(cuilTripulante);
            if (nuevoTripulante != null && !string.IsNullOrEmpty(nuevoTripulante.Apellido)
                && nuevoTripulante.Apellido.EndsWith("_capitan"))
            {
                var activos = BarcoTripulante.FindAllStatic("mat_barco = " + matBarco + " AND f_hasta IS NULL");
                bool yaHayCapitan = activos.Any(a =>
                {
                    var t = Tripulante.FindByKeyStatic(a.CuilTripulante);
                    return t != null && !string.IsNullOrEmpty(t.Apellido) && t.Apellido.EndsWith("_capitan");
                });
                if (yaHayCapitan)
                {
                    TempData["Error"] = "El barco ya tiene un capitán activo. Primero retire al capitán actual.";
                    return Redirect("/Barco/Show/" + matBarco);
                }
            }


            DateTime fechaHasta;
            bool tieneHasta = DateTime.TryParseExact(fHasta, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out fechaHasta);

            var bt = new BarcoTripulante();
            bt.MatBarco = matBarco;
            bt.CuilTripulante = cuilTripulante;
            bt.FDesde = fechaDesde;
            bt.FHasta = tieneHasta ? (DateTime?)fechaHasta : null;

            if (bt.SaveObj())
                TempData["Success"] = "Tripulante asignado correctamente.";
            else
                TempData["Error"] = "Error al asignar tripulante.";

            return Redirect("/Barco/Show/" + matBarco);
        }

        // GET /Barco/QuitarTripulante
        public ActionResult QuitarTripulante(int matBarco, string cuilTripulante, string fDesde)
        {
            DateTime fechaDesde;
            if (DateTime.TryParseExact(fDesde, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out fechaDesde))
            {
                if (BarcoTripulante.DeleteByKeyStatic(matBarco, cuilTripulante, fechaDesde))
                    TempData["Success"] = "Tripulante quitado correctamente.";
                else
                    TempData["Error"] = "Error al quitar tripulante.";
            }
            return Redirect("/Barco/Show/" + matBarco);
        }

        // GET /Barco/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var barcos = Barco.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                barcos = barcos.Where(b =>
                    (b.Nombre ?? "").Contains(s) ||
                    b.Matricula.ToString().Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "matricula": barcos = asc ? barcos.OrderBy(b => b.Matricula).ToList() : barcos.OrderByDescending(b => b.Matricula).ToList(); break;
                case "anio": barcos = asc ? barcos.OrderBy(b => b.AnioCrea).ToList() : barcos.OrderByDescending(b => b.AnioCrea).ToList(); break;
                case "tipo": barcos = asc ? barcos.OrderBy(b => b.Tipo).ToList() : barcos.OrderByDescending(b => b.Tipo).ToList(); break;
                default: barcos = barcos.OrderBy(b => b.Nombre).ToList(); break;
            }

            int total = barcos.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = barcos
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BarcoModelViewList
                {
                    Matricula = b.Matricula,
                    Nombre = b.Nombre,
                    AnioCrea = b.AnioCrea,
                    Capacidad = b.Capacidad,
                    Tipo = b.Tipo,
                    Activo = b.Activo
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

        // GET /Barco/ExportarListado
        public ActionResult ExportarListado()
        {
            var barcos = Barco.FindAllStatic();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Matricula,Nombre,AnioCrea,Capacidad,Tipo,Activo");
            foreach (var b in barcos)
            {
                csv.AppendFormat("{0},{1},{2},{3},{4},{5}\r\n",
                    b.Matricula,
                    EscapeCsv(b.Nombre),
                    b.AnioCrea,
                    b.Capacidad,
                    b.Tipo,
                    b.Activo ? "Si" : "No");
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "barcos.csv");
        }

        private void CargarDatosTripulacion(int matBarco)
        {
            var asignaciones = BarcoTripulante.FindAllStatic("mat_barco = " + matBarco);
            var todosTripulantes = Tripulante.FindAllStatic();
            var tripDict = todosTripulantes.ToDictionary(t => t.Cuil);

            var tripulacion = asignaciones.Select(a => new BarcoTripulanteViewItem
            {
                MatBarco = a.MatBarco,
                CuilTripulante = a.CuilTripulante,
                NombreTripulante = tripDict.ContainsKey(a.CuilTripulante)
                    ? (tripDict[a.CuilTripulante].Apellido != null && tripDict[a.CuilTripulante].Apellido.EndsWith("_capitan") ? "⚓ " : "")
                      + ApellidoLimpio(tripDict[a.CuilTripulante].Apellido)
                      + ", " + tripDict[a.CuilTripulante].Nombres
                    : a.CuilTripulante,
                FDesde = a.FDesde,
                FHasta = a.FHasta
            }).ToList();

            var cuilsEnBarco = new HashSet<string>(asignaciones.Select(a => a.CuilTripulante));
            var disponibles = todosTripulantes
                .Where(t => !cuilsEnBarco.Contains(t.Cuil))
                .Select(t => new SelectListItem
                {
                    Value = t.Cuil,
                    Text = t.Apellido + ", " + t.Nombres
                }).ToList();
            disponibles.Insert(0, new SelectListItem { Value = "", Text = "-- Seleccionar tripulante --" });

            ViewData["Tripulacion"] = tripulacion;
            ViewData["TripulantesDisponibles"] = disponibles;
        }

        private string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        private static string ApellidoLimpio(string apellido)
        {
            if (!string.IsNullOrEmpty(apellido) && apellido.EndsWith("_capitan"))
                return apellido.Substring(0, apellido.Length - 8);
            return apellido ?? "";
        }
    }
}