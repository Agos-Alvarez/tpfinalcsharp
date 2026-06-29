using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class TripulanteController : Controller
    {
        // GET /Tripulante/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Tripulante.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TripulanteModelViewList
                {
                    Cuil = t.Cuil,
                    Apellido = ApellidoLimpio(t.Apellido),
                    Nombres = t.Nombres,
                    Telefono = t.Telefono,
                    Localidad = localidades.ContainsKey(t.CodPostal) ? localidades[t.CodPostal].Nombre : "",
                    EsCapitan = !string.IsNullOrEmpty(t.Apellido) && t.Apellido.EndsWith("_capitan")
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Tripulante/Create
        public ActionResult Create()
        {
            var model = new TripulanteModel
            {
                IsNew = true,
                LocalidadesList = LocalidadStatic.GetListado()
            };
            return View(model);
        }

        // POST /Tripulante/Create
        [HttpPost]
        public ActionResult Create(TripulanteModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View(model);

            var tripulante = new Tripulante();
            tripulante.Cuil = model.Cuil;
            tripulante.Apellido = model.EsCapitan ? model.Apellido.TrimEnd() + "_capitan" : model.Apellido;
            tripulante.Nombres = model.Nombres ?? "";
            tripulante.Direccion = model.Direccion ?? "";
            tripulante.Telefono = model.Telefono ?? "";
            tripulante.CodPostal = model.CodPostal;

            if (tripulante.SaveObj())
            {
                TempData["Success"] = "Tripulante creado correctamente.";
                return Redirect("/Tripulante");
            }

            ModelState.AddModelError("", "Error al crear el tripulante.");
            return View(model);
        }

        // GET /Tripulante/Show/20-12345678-9  (id = Cuil)
        public ActionResult Show(string id)
        {
            var tripulante = Tripulante.FindByKeyStatic(id);
            if (tripulante == null)
                return Redirect("/Tripulante");
            var asignaciones = BarcoTripulante.FindAllStatic(string.Format("cuil_tripulante = '{0}'", tripulante.Cuil));
            var historial = new List<CampaniaTripulanteView>();

            if (asignaciones != null)
            {
                foreach (var asig in asignaciones)
                {
                    var campanias = Campania.FindAllStatic(string.Format("mat_barco = {0}", asig.MatBarco));
                    var campania = campanias != null ? campanias.FirstOrDefault() : null;
                    string nombreBarco = asig.BarcoObj != null ? asig.BarcoObj.Nombre : "Matrícula " + asig.MatBarco;
                    historial.Add(new CampaniaTripulanteView
                    {
                        NombreBarco = nombreBarco,
                        FechaDesde = asig.FDesde,
                        FechaHasta = asig.FHasta,
                        CodigoCampania = campania != null ? campania.Codigo : (int?)null
                    });
                }
            }

            bool esCapitan = !string.IsNullOrEmpty(tripulante.Apellido) && tripulante.Apellido.EndsWith("_capitan");
            var model = new TripulanteModel
            {
                Cuil = tripulante.Cuil,
                Apellido = ApellidoLimpio(tripulante.Apellido),
                Nombres = tripulante.Nombres,
                Direccion = tripulante.Direccion,
                Telefono = tripulante.Telefono,
                CodPostal = tripulante.CodPostal,
                EsCapitan = esCapitan,
                IsNew = false,
                LocalidadesList = LocalidadStatic.GetListado(),
                HistorialCampanias = historial.OrderByDescending(h => h.FechaDesde).ToList()
            };
            return View(model);
        }
       
        // POST /Tripulante/Update
        [HttpPost]
        public ActionResult Update(TripulanteModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View("Show", model);

            var tripulante = Tripulante.FindByKeyStatic(model.Cuil);
            tripulante.Apellido = model.EsCapitan ? model.Apellido.TrimEnd() + "_capitan" : model.Apellido;
            tripulante.Nombres = model.Nombres ?? "";
            tripulante.Direccion = model.Direccion ?? "";
            tripulante.Telefono = model.Telefono ?? "";
            tripulante.CodPostal = model.CodPostal;
            tripulante.SetIsObjFromDB();

            if (tripulante.SaveObj())
            {
                TempData["Success"] = "Tripulante actualizado correctamente.";
                return Redirect("/Tripulante");
            }

            ModelState.AddModelError("", "Error al actualizar el tripulante.");
            return View("Show", model);
        }
        // POST /Tripulante/Eliminar 
        [HttpPost]
        public ActionResult Delete(string cuil)
        {
            var obj = Tripulante.FindByKeyStatic(cuil);
            if (obj != null)
            {
                if (obj.DeleteObj())
                    TempData["Success"] = "Tripulante eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar el tripulante porque tiene registros asociados.";
            }
            return Redirect("/Tripulante");
        }

        // GET /Tripulante/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var tripulantes = Tripulante.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                tripulantes = tripulantes.Where(t =>
                    (t.Cuil ?? "").Contains(s) ||
                    (t.Apellido ?? "").Contains(s) ||
                    (t.Nombres ?? "").Contains(s) ||
                    (t.Telefono ?? "").Contains(s) ||
                    (localidades.ContainsKey(t.CodPostal) && (localidades[t.CodPostal].Nombre ?? "").Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "cuil":
                    tripulantes = asc ? tripulantes.OrderBy(t => t.Cuil).ToList()
                                      : tripulantes.OrderByDescending(t => t.Cuil).ToList();
                    break;
                case "localidad":
                    tripulantes = asc
                        ? tripulantes.OrderBy(t => localidades.ContainsKey(t.CodPostal) ? localidades[t.CodPostal].Nombre : "").ToList()
                        : tripulantes.OrderByDescending(t => localidades.ContainsKey(t.CodPostal) ? localidades[t.CodPostal].Nombre : "").ToList();
                    break;
                default:
                    tripulantes = tripulantes.OrderBy(t => t.Apellido).ToList();
                    break;
            }

            int total = tripulantes.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = tripulantes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TripulanteModelViewList
                {
                    Cuil = t.Cuil,
                    Apellido = ApellidoLimpio(t.Apellido),
                    Nombres = t.Nombres,
                    Telefono = t.Telefono,
                    Localidad = localidades.ContainsKey(t.CodPostal) ? localidades[t.CodPostal].Nombre : "",
                    EsCapitan = !string.IsNullOrEmpty(t.Apellido) && t.Apellido.EndsWith("_capitan")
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

        // GET /Tripulante/ExportarListado
        public ActionResult ExportarListado()
        {
            var tripulantes = Tripulante.FindAllStatic();
            var localidades = Localidad.FindAllStatic().ToDictionary(l => l.Codigo);

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Cuil,Apellido,Nombres,Telefono,Localidad");
            foreach (var t in tripulantes)
            {
                csv.AppendFormat("{0},{1},{2},{3},{4}\r\n",
                    EscapeCsv(t.Cuil),
                    EscapeCsv(ApellidoLimpio(t.Apellido)),
                    EscapeCsv(t.Nombres),
                    EscapeCsv(t.Telefono),
                    EscapeCsv(localidades.ContainsKey(t.CodPostal) ? localidades[t.CodPostal].Nombre : ""));
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "tripulantes.csv");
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