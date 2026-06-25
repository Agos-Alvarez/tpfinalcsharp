using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class LoteProdController : Controller
    {
        private LoteProdModel CargarListas(LoteProdModel model = null)
        {
            if (model == null) model = new LoteProdModel();
            model.MateriaPList = MateriaPStatic.GetListado();
            return model;
        }

        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = LoteProd.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => ToViewList(l)).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View("~/Views/LotesProduccion/Index.aspx", model);
        }

        public ActionResult Create()
        {
            var model = CargarListas();
            model.IsNew = true;
            model.Fecha = DateTime.Today;
            return View("~/Views/LotesProduccion/Create.aspx", model);
        }

        [HttpPost]
        public ActionResult Create(LoteProdModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("~/Views/LotesProduccion/Create.aspx", model);

            var l = new LoteProd
            {
                Fecha = model.Fecha,
                CodMateria = model.CodMateria
            };

            if (l.SaveObj())
            {
                TempData["Success"] = "Lote de produccion creado correctamente.";
                return Redirect("/LoteProd");
            }

            ModelState.AddModelError("", "Error al crear el lote.");
            return View("~/Views/LotesProduccion/Create.aspx", model);
        }

        public ActionResult Show(int codigo)
        {
            var l = LoteProd.FindByKeyStatic(codigo);
            if (l == null) return Redirect("/LoteProd");

            var model = CargarListas();
            model.Codigo = l.Codigo;
            model.Fecha = l.Fecha;
            model.CodMateria = l.CodMateria;
            model.IsNew = false;
            return View("~/Views/LotesProduccion/Show.aspx", model);
        }

        [HttpPost]
        public ActionResult Update(LoteProdModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("~/Views/LotesProduccion/Show.aspx", model);

            var l = LoteProd.FindByKeyStatic(model.Codigo);
            if (l == null)
            {
                ModelState.AddModelError("", "Lote no encontrado.");
                return View("~/Views/LotesProduccion/Show.aspx", model);
            }

            l.Fecha = model.Fecha;
            l.CodMateria = model.CodMateria;
            l.SetIsObjFromDB();

            if (l.SaveObj())
            {
                TempData["Success"] = "Lote actualizado correctamente.";
                return Redirect("/LoteProd");
            }

            ModelState.AddModelError("", "Error al actualizar el lote.");
            return View("~/Views/LotesProduccion/Show.aspx", model);
        }

        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var lista = LoteProd.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                lista = lista.Where(l =>
                    l.Fecha.ToString("dd/MM/yyyy").Contains(s) ||
                    (l.MateriaPObj != null && l.MateriaPObj.CampaniaObj != null
                     && l.MateriaPObj.CampaniaObj.BarcoObj != null
                     && l.MateriaPObj.CampaniaObj.BarcoObj.Nombre.ToLower().Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "fecha":
                    lista = asc ? lista.OrderBy(l => l.Fecha).ToList()
                                : lista.OrderByDescending(l => l.Fecha).ToList();
                    break;
                case "barco":
                    lista = asc
                        ? lista.OrderBy(l => l.MateriaPObj != null && l.MateriaPObj.CampaniaObj != null
                            && l.MateriaPObj.CampaniaObj.BarcoObj != null
                            ? l.MateriaPObj.CampaniaObj.BarcoObj.Nombre : "").ToList()
                        : lista.OrderByDescending(l => l.MateriaPObj != null && l.MateriaPObj.CampaniaObj != null
                            && l.MateriaPObj.CampaniaObj.BarcoObj != null
                            ? l.MateriaPObj.CampaniaObj.BarcoObj.Nombre : "").ToList();
                    break;
                default:
                    lista = lista.OrderByDescending(l => l.Fecha).ToList();
                    break;
            }

            int total = lista.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = lista
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => ToViewList(l)).ToList();

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View("~/Views/LotesProduccion/Listado.aspx", model);
        }

        [HttpPost]
        public ActionResult Delete(int codigo)
        {
            var obj = LoteProd.FindByKeyStatic(codigo);  // cambiar Banco por la clase correspondiente
            if (obj != null)
            {
                if (obj.DeleteObj())
                    TempData["Success"] = "Eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar porque tiene registros asociados.";
            }
            return Redirect("/LoteProd");  
        }
        public ActionResult ExportarListado(string search, string sortField, string sortDir)
        {
            var lista = LoteProd.FindAllStatic().OrderByDescending(l => l.Fecha).ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo;Fecha;Materia Prima;Barco");
            foreach (var l in lista)
            {
                var barco = l.MateriaPObj != null && l.MateriaPObj.CampaniaObj != null
                    && l.MateriaPObj.CampaniaObj.BarcoObj != null
                    ? l.MateriaPObj.CampaniaObj.BarcoObj.Nombre : "";
                csv.AppendFormat("{0};{1};{2};{3}\r\n",
                    l.Codigo,
                    l.Fecha.ToString("dd/MM/yyyy"),
                    EscapeCsv("MP #" + l.CodMateria),
                    EscapeCsv(barco));
            }

            return File(
                System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8",
                "lotes_produccion.csv");
        }

        private static LoteProdModelViewList ToViewList(LoteProd l)
        {
            var barco = l.MateriaPObj != null && l.MateriaPObj.CampaniaObj != null
                && l.MateriaPObj.CampaniaObj.BarcoObj != null
                ? l.MateriaPObj.CampaniaObj.BarcoObj.Nombre : "";
            return new LoteProdModelViewList
            {
                Codigo = l.Codigo,
                Fecha = l.Fecha.ToString("dd/MM/yyyy"),
                MateriaP = "MP #" + l.CodMateria,
                Barco = barco
            };
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}