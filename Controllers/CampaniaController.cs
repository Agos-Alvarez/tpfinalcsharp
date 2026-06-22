using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class CampaniaController : Controller
    {
        private static readonly Dictionary<int, string> TiposBarco = new Dictionary<int, string>
        {
            { 1, "Costero" },
            { 2, "Media distancia" },
            { 3, "Aguas lejanas" },
            { 4, "Altura prolongada" }
        };

        private CampaniaModel CargarListas(CampaniaModel model = null)
        {
            if (model == null) model = new CampaniaModel();
            model.BarcosList = BarcoStatic.GetListado();
            model.LugaresOrigenList = LugarStatic.GetListado();
            model.LugaresDestinoList = LugarStatic.GetListado();
            model.InspectoresList = InspectorStatic.GetListado();
            return model;
        }

        // GET /Campania/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Campania.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => ToViewList(c)).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Campania/Create
        public ActionResult Create()
        {
            var model = CargarListas();
            model.IsNew = true;
            model.FDesde = DateTime.Today;
            model.FHasta = DateTime.Today;
            return View(model);
        }

        // POST /Campania/Create
        // Solo guarda datos de planificacion; FFinaliza y cajones se completan al editar
        [HttpPost]
        public ActionResult Create(CampaniaModel model)
        {
            CargarListas(model);

            // En el alta ignoramos FFinaliza y cajones (no estan en el form)
            ModelState.Remove("FFinaliza");
            ModelState.Remove("CantCjEsp1");
            ModelState.Remove("CantCjEsp2");

            if (!ModelState.IsValid)
                return View(model);

            var c = new Campania
            {
                MatBarco = model.MatBarco,
                CodLugO = model.CodLugO,
                CodLugD = model.CodLugD,
                MatInspector = model.MatInspector,
                FDesde = model.FDesde,
                FHasta = model.FHasta,
                FFinaliza = model.FHasta,  // por defecto igual a la estimada
                CantCjEsp1 = 0,
                CantCjEsp2 = 0
            };

            if (c.SaveObj())
            {
                TempData["Success"] = "Campana creada correctamente. Complete la fecha de finalizacion y la captura al editar.";
                return Redirect("/Campania");
            }

            ModelState.AddModelError("", "Error al crear la campana.");
            return View(model);
        }

        // GET /Campania/Show?codigo=X
        public ActionResult Show(int codigo)
        {
            var c = Campania.FindByKeyStatic(codigo);
            if (c == null) return Redirect("/Campania");

            var model = CargarListas();
            model.Codigo = c.Codigo;
            model.MatBarco = c.MatBarco;
            model.CodLugO = c.CodLugO;
            model.CodLugD = c.CodLugD;
            model.MatInspector = c.MatInspector;
            model.FDesde = c.FDesde;
            model.FHasta = c.FHasta;
            model.FFinaliza = c.FFinaliza;
            model.CantCjEsp1 = c.CantCjEsp1;
            model.CantCjEsp2 = c.CantCjEsp2;
            model.IsNew = false;

            var barco = Barco.FindByKeyStatic(c.MatBarco);
            if (barco != null)
                ViewData["TipoBarco"] = TiposBarco.ContainsKey(barco.Tipo)
                    ? TiposBarco[barco.Tipo] : "Desconocido";

            return View(model);
        }

        // POST /Campania/Update
        [HttpPost]
        public ActionResult Update(CampaniaModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("Show", model);

            var c = Campania.FindByKeyStatic(model.Codigo);
            if (c == null)
            {
                ModelState.AddModelError("", "Campana no encontrada.");
                return View("Show", model);
            }

            c.MatBarco = model.MatBarco;
            c.CodLugO = model.CodLugO;
            c.CodLugD = model.CodLugD;
            c.MatInspector = model.MatInspector;
            c.FDesde = model.FDesde;
            c.FHasta = model.FHasta;
            c.FFinaliza = model.FFinaliza ?? model.FHasta;
            c.CantCjEsp1 = model.CantCjEsp1;
            c.CantCjEsp2 = model.CantCjEsp2;
            c.SetIsObjFromDB();

            if (c.SaveObj())
            {
                TempData["Success"] = "Campana actualizada correctamente.";
                return Redirect("/Campania");
            }

            ModelState.AddModelError("", "Error al actualizar la campana.");
            return View("Show", model);
        }

        // GET /Campania/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var campanias = Campania.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                campanias = campanias.Where(c =>
                    (c.BarcoObj != null && c.BarcoObj.Nombre.ToLower().Contains(s)) ||
                    (c.LugarOrigenObj != null && c.LugarOrigenObj.Nombre.ToLower().Contains(s)) ||
                    (c.LugarDestinoObj != null && c.LugarDestinoObj.Nombre.ToLower().Contains(s)) ||
                    (c.InspectorObj != null && c.InspectorObj.Nombre.ToLower().Contains(s)) ||
                    c.FDesde.ToString("dd/MM/yyyy").Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "barco":
                    campanias = asc
                        ? campanias.OrderBy(c => c.BarcoObj != null ? c.BarcoObj.Nombre : "").ToList()
                        : campanias.OrderByDescending(c => c.BarcoObj != null ? c.BarcoObj.Nombre : "").ToList();
                    break;
                case "origen":
                    campanias = asc
                        ? campanias.OrderBy(c => c.LugarOrigenObj != null ? c.LugarOrigenObj.Nombre : "").ToList()
                        : campanias.OrderByDescending(c => c.LugarOrigenObj != null ? c.LugarOrigenObj.Nombre : "").ToList();
                    break;
                case "destino":
                    campanias = asc
                        ? campanias.OrderBy(c => c.LugarDestinoObj != null ? c.LugarDestinoObj.Nombre : "").ToList()
                        : campanias.OrderByDescending(c => c.LugarDestinoObj != null ? c.LugarDestinoObj.Nombre : "").ToList();
                    break;
                case "fdesde":
                    campanias = asc
                        ? campanias.OrderBy(c => c.FDesde).ToList()
                        : campanias.OrderByDescending(c => c.FDesde).ToList();
                    break;
                default:
                    campanias = campanias.OrderByDescending(c => c.FDesde).ToList();
                    break;
            }

            int total = campanias.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = campanias
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => ToViewList(c)).ToList();

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Campania/ExportarListado
        public ActionResult ExportarListado(string search, string sortField, string sortDir)
        {
            var campanias = Campania.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                campanias = campanias.Where(c =>
                    (c.BarcoObj != null && c.BarcoObj.Nombre.ToLower().Contains(s)) ||
                    (c.LugarOrigenObj != null && c.LugarOrigenObj.Nombre.ToLower().Contains(s)) ||
                    (c.LugarDestinoObj != null && c.LugarDestinoObj.Nombre.ToLower().Contains(s)) ||
                    (c.InspectorObj != null && c.InspectorObj.Nombre.ToLower().Contains(s))
                ).ToList();
            }

            campanias = campanias.OrderByDescending(c => c.FDesde).ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo;Barco;Puerto Salida;Puerto Llegada;Inspector;F.Inicio;F.Fin Est.;F.Finaliza;Cj.Langostino;Cj.Merluza");
            foreach (var c in campanias)
            {
                csv.AppendFormat("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9}\r\n",
                    c.Codigo,
                    EscapeCsv(c.BarcoObj != null ? c.BarcoObj.Nombre : ""),
                    EscapeCsv(c.LugarOrigenObj != null ? c.LugarOrigenObj.Nombre : ""),
                    EscapeCsv(c.LugarDestinoObj != null ? c.LugarDestinoObj.Nombre : ""),
                    EscapeCsv(c.InspectorObj != null ? c.InspectorObj.Nombre : ""),
                    c.FDesde.ToString("dd/MM/yyyy"),
                    c.FHasta.ToString("dd/MM/yyyy"),
                    c.FFinaliza.ToString("dd/MM/yyyy"),
                    c.CantCjEsp1,
                    c.CantCjEsp2);
            }

            return File(
                System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8",
                "campanias.csv");
        }

        private static CampaniaModelViewList ToViewList(Campania c)
        {
            return new CampaniaModelViewList
            {
                Codigo = c.Codigo,
                Barco = c.BarcoObj != null ? c.BarcoObj.Nombre : "",
                LugarOrigen = c.LugarOrigenObj != null ? c.LugarOrigenObj.Nombre : "",
                LugarDestino = c.LugarDestinoObj != null ? c.LugarDestinoObj.Nombre : "",
                Inspector = c.InspectorObj != null ? c.InspectorObj.Nombre : "",
                FDesde = c.FDesde.ToString("dd/MM/yyyy"),
                FHasta = c.FHasta.ToString("dd/MM/yyyy"),
                FFinaliza = c.FFinaliza.ToString("dd/MM/yyyy"),
                CantCjEsp1 = c.CantCjEsp1,
                CantCjEsp2 = c.CantCjEsp2
            };
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}