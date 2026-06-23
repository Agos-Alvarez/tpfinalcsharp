using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class MateriaPController : Controller
    {
        private MateriaPModel CargarListas(MateriaPModel model = null)
        {
            if (model == null) model = new MateriaPModel();
            model.CampaniasList = CampaniaStatic.GetListado();
            return model;
        }

        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = MateriaP.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => ToViewList(m)).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View("~/Views/MateriaPrima/Index.aspx", model);
        }

        public ActionResult Create()
        {
            var model = CargarListas();
            model.IsNew = true;
            return View("~/Views/MateriaPrima/Create.aspx", model);
        }

        [HttpPost]
        public ActionResult Create(MateriaPModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("~/Views/MateriaPrima/Create.aspx", model);

            var mp = new MateriaP
            {
                CodCamp = model.CodCamp,
                CantCaj1 = model.CantCaj1,
                CantCaj2 = model.CantCaj2
            };

            if (mp.SaveObj())
            {
                TempData["Success"] = "Materia prima registrada correctamente.";
                return Redirect("/MateriaP");
            }

            ModelState.AddModelError("", "Error al registrar la materia prima.");
            return View("~/Views/MateriaPrima/Create.aspx", model);
        }

        public ActionResult Show(int codigo)
        {
            var mp = MateriaP.FindByKeyStatic(codigo);
            if (mp == null) return Redirect("/MateriaP");

            var model = CargarListas();
            model.Codigo = mp.Codigo;
            model.CodCamp = mp.CodCamp;
            model.CantCaj1 = mp.CantCaj1;
            model.CantCaj2 = mp.CantCaj2;
            model.IsNew = false;
            return View("~/Views/MateriaPrima/Show.aspx", model);
        }

        [HttpPost]
        public ActionResult Update(MateriaPModel model)
        {
            CargarListas(model);
            if (!ModelState.IsValid)
                return View("~/Views/MateriaPrima/Show.aspx", model);

            var mp = MateriaP.FindByKeyStatic(model.Codigo);
            if (mp == null)
            {
                ModelState.AddModelError("", "Registro no encontrado.");
                return View("~/Views/MateriaPrima/Show.aspx", model);
            }

            mp.CodCamp = model.CodCamp;
            mp.CantCaj1 = model.CantCaj1;
            mp.CantCaj2 = model.CantCaj2;
            mp.SetIsObjFromDB();

            if (mp.SaveObj())
            {
                TempData["Success"] = "Materia prima actualizada correctamente.";
                return Redirect("/MateriaP");
            }

            ModelState.AddModelError("", "Error al actualizar.");
            return View("~/Views/MateriaPrima/Show.aspx", model);
        }

        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var lista = MateriaP.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                lista = lista.Where(m =>
                    (m.CampaniaObj != null && m.CampaniaObj.BarcoObj != null &&
                     m.CampaniaObj.BarcoObj.Nombre.ToLower().Contains(s)) ||
                    m.Codigo.ToString().Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "barco":
                    lista = asc
                        ? lista.OrderBy(m => m.CampaniaObj != null && m.CampaniaObj.BarcoObj != null ? m.CampaniaObj.BarcoObj.Nombre : "").ToList()
                        : lista.OrderByDescending(m => m.CampaniaObj != null && m.CampaniaObj.BarcoObj != null ? m.CampaniaObj.BarcoObj.Nombre : "").ToList();
                    break;
                case "caj1":
                    lista = asc ? lista.OrderBy(m => m.CantCaj1).ToList()
                                : lista.OrderByDescending(m => m.CantCaj1).ToList();
                    break;
                case "caj2":
                    lista = asc ? lista.OrderBy(m => m.CantCaj2).ToList()
                                : lista.OrderByDescending(m => m.CantCaj2).ToList();
                    break;
                default:
                    lista = lista.OrderByDescending(m => m.Codigo).ToList();
                    break;
            }

            int total = lista.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = lista
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => ToViewList(m)).ToList();

            ViewData["Search"] = search;
            ViewData["SortField"] = sortField;
            ViewData["SortDir"] = sortDir;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View("~/Views/MateriaPrima/Listado.aspx", model);
        }

        public ActionResult ExportarListado(string search, string sortField, string sortDir)
        {
            var lista = MateriaP.FindAllStatic().OrderByDescending(m => m.Codigo).ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo;Campana;Barco;Cj.Langostino;Cj.Merluza");
            foreach (var m in lista)
            {
                var barco = m.CampaniaObj != null && m.CampaniaObj.BarcoObj != null
                    ? m.CampaniaObj.BarcoObj.Nombre : "";
                var camp = m.CampaniaObj != null
                    ? "#" + m.CampaniaObj.Codigo : m.CodCamp.ToString();
                csv.AppendFormat("{0};{1};{2};{3};{4}\r\n",
                    m.Codigo,
                    EscapeCsv(camp),
                    EscapeCsv(barco),
                    m.CantCaj1,
                    m.CantCaj2);
            }

            return File(
                System.Text.Encoding.UTF8.GetPreamble()
                    .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8",
                "materia_prima.csv");
        }

        private static MateriaPModelViewList ToViewList(MateriaP m)
        {
            return new MateriaPModelViewList
            {
                Codigo = m.Codigo,
                Campania = m.CampaniaObj != null ? "#" + m.CampaniaObj.Codigo : m.CodCamp.ToString(),
                Barco = m.CampaniaObj != null && m.CampaniaObj.BarcoObj != null
                           ? m.CampaniaObj.BarcoObj.Nombre : "",
                CantCaj1 = m.CantCaj1,
                CantCaj2 = m.CantCaj2
            };
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}