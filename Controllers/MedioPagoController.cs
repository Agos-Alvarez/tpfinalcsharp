using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class MedioPagoController : Controller
    {
        // GET /MedioPago/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = MedioPago.FindAllStatic();
            var bancos = Banco.FindAllStatic().ToDictionary(b => b.Codigo);

            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MedioPagoModelViewList
                {
                    Codigo = m.Codigo,
                    Descripcion = m.Descripcion,
                    Banco = bancos.ContainsKey(m.CodBanco) ? bancos[m.CodBanco].Nombre : ""
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /MedioPago/Create
        public ActionResult Create()
        {
            var model = new MedioPagoModel
            {
                IsNew = true,
                BancosList = BancoStatic.GetListado()
            };
            return View(model);
        }

        // POST /MedioPago/Create
        [HttpPost]
        public ActionResult Create(MedioPagoModel model)
        {
            model.BancosList = BancoStatic.GetListado();
            if (!ModelState.IsValid)
                return View(model);

            var mp = new MedioPago();
            mp.Descripcion = model.Descripcion;
            mp.CodBanco = model.CodBanco;

            if (mp.SaveObj())
            {
                TempData["Success"] = "Medio de pago creado correctamente.";
                return Redirect("/MedioPago");
            }

            ModelState.AddModelError("", "Error al crear el medio de pago.");
            return View(model);
        }

        // GET /MedioPago/Show/5
        public ActionResult Show(int id)
        {
            var mp = MedioPago.FindByKeyStatic(id);
            if (mp == null)
                return Redirect("/MedioPago");

            var model = new MedioPagoModel
            {
                Codigo = mp.Codigo,
                Descripcion = mp.Descripcion,
                CodBanco = mp.CodBanco,
                IsNew = false,
                BancosList = BancoStatic.GetListado()
            };
            return View(model);
        }

        // POST /MedioPago/Update
        [HttpPost]
        public ActionResult Update(MedioPagoModel model)
        {
            model.BancosList = BancoStatic.GetListado();
            if (!ModelState.IsValid)
                return View("Show", model);

            var mp = MedioPago.FindByKeyStatic(model.Codigo);
            mp.Descripcion = model.Descripcion;
            mp.CodBanco = model.CodBanco;
            mp.SetIsObjFromDB();

            if (mp.SaveObj())
            {
                TempData["Success"] = "Medio de pago actualizado correctamente.";
                return Redirect("/MedioPago");
            }

            ModelState.AddModelError("", "Error al actualizar el medio de pago.");
            return View("Show", model);
        }

        //POST /MedioPago/Eliminar
        [HttpPost]
        public ActionResult Delete(int codigo)
        {
            var obj = MedioPago.FindByKeyStatic(codigo);  
            if (obj != null)
            {
                if (obj.DeleteObj())
                    TempData["Success"] = "Eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar porque tiene registros asociados.";
            }
            return Redirect("/MedioPago");  
        }

        // GET /MedioPago/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var medios = MedioPago.FindAllStatic();
            var bancos = Banco.FindAllStatic().ToDictionary(b => b.Codigo);

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                medios = medios.Where(m =>
                    (m.Descripcion ?? "").Contains(s) ||
                    (bancos.ContainsKey(m.CodBanco) && (bancos[m.CodBanco].Nombre ?? "").Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "codigo":
                    medios = asc ? medios.OrderBy(m => m.Codigo).ToList()
                                 : medios.OrderByDescending(m => m.Codigo).ToList();
                    break;
                case "banco":
                    medios = asc
                        ? medios.OrderBy(m => bancos.ContainsKey(m.CodBanco) ? bancos[m.CodBanco].Nombre : "").ToList()
                        : medios.OrderByDescending(m => bancos.ContainsKey(m.CodBanco) ? bancos[m.CodBanco].Nombre : "").ToList();
                    break;
                default:
                    medios = medios.OrderBy(m => m.Descripcion).ToList();
                    break;
            }

            int total = medios.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = medios
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MedioPagoModelViewList
                {
                    Codigo = m.Codigo,
                    Descripcion = m.Descripcion,
                    Banco = bancos.ContainsKey(m.CodBanco) ? bancos[m.CodBanco].Nombre : ""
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

        // GET /MedioPago/ExportarListado
        public ActionResult ExportarListado()
        {
            var medios = MedioPago.FindAllStatic();
            var bancos = Banco.FindAllStatic().ToDictionary(b => b.Codigo);

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo,Descripcion,Banco");
            foreach (var m in medios)
            {
                csv.AppendFormat("{0},{1},{2}\r\n",
                    m.Codigo,
                    EscapeCsv(m.Descripcion),
                    EscapeCsv(bancos.ContainsKey(m.CodBanco) ? bancos[m.CodBanco].Nombre : ""));
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "medios_pago.csv");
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