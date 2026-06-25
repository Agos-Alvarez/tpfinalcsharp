using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class BancoController : Controller
    {
        // GET /Banco/
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Banco.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BancoModelViewList
                {
                    Codigo = b.Codigo,
                    Nombre = b.Nombre,
                    Direccion = b.Direccion,
                    Telefono = b.Telefono
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        // GET /Banco/Create
        public ActionResult Create()
        {
            var model = new BancoModel { IsNew = true };
            return View(model);
        }

        // POST /Banco/Create
        [HttpPost]
        public ActionResult Create(BancoModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var banco = new Banco();
            banco.Nombre = model.Nombre;
            banco.Direccion = model.Direccion ?? "";
            banco.Telefono = model.Telefono ?? "";

            if (banco.SaveObj())
            {
                TempData["Success"] = "Banco creado correctamente.";
                return Redirect("/Banco");
            }

            ModelState.AddModelError("", "Error al crear el banco.");
            return View(model);
        }

        // GET /Banco/Show/5
        public ActionResult Show(int id)
        {
            var banco = Banco.FindByKeyStatic(id);
            if (banco == null)
                return Redirect("/Banco");

            var model = new BancoModel
            {
                Codigo = banco.Codigo,
                Nombre = banco.Nombre,
                Direccion = banco.Direccion,
                Telefono = banco.Telefono,
                IsNew = false
            };
            return View(model);
        }

        // POST /Banco/Update
        [HttpPost]
        public ActionResult Update(BancoModel model)
        {
            if (!ModelState.IsValid)
                return View("Show", model);

            var banco = Banco.FindByKeyStatic(model.Codigo);
            banco.Nombre = model.Nombre;
            banco.Direccion = model.Direccion ?? "";
            banco.Telefono = model.Telefono ?? "";
            banco.SetIsObjFromDB();

            if (banco.SaveObj())
            {
                TempData["Success"] = "Banco actualizado correctamente.";
                return Redirect("/Banco");
            }

            ModelState.AddModelError("", "Error al actualizar el banco.");
            return View("Show", model);
        }
        // POST /Banco/Eliminar
        [HttpPost]
        public ActionResult Delete(int codigo)
        {
            var banco = Banco.FindByKeyStatic(codigo);
            if (banco != null)
            {
                if (banco.DeleteObj())
                    TempData["Success"] = "Banco eliminado correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar el banco porque tiene registros asociados.";
            }
            return Redirect("/Banco");
        }

        // GET /Banco/Listado
        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var bancos = Banco.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                bancos = bancos.Where(b =>
                    (b.Nombre ?? "").Contains(s) ||
                    (b.Direccion ?? "").Contains(s) ||
                    (b.Telefono ?? "").Contains(s)
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "codigo": bancos = asc ? bancos.OrderBy(b => b.Codigo).ToList() : bancos.OrderByDescending(b => b.Codigo).ToList(); break;
                case "direccion": bancos = asc ? bancos.OrderBy(b => b.Direccion).ToList() : bancos.OrderByDescending(b => b.Direccion).ToList(); break;
                case "telefono": bancos = asc ? bancos.OrderBy(b => b.Telefono).ToList() : bancos.OrderByDescending(b => b.Telefono).ToList(); break;
                default: bancos = bancos.OrderBy(b => b.Nombre).ToList(); break;
            }

            int total = bancos.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = bancos
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BancoModelViewList
                {
                    Codigo = b.Codigo,
                    Nombre = b.Nombre,
                    Direccion = b.Direccion,
                    Telefono = b.Telefono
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

        // GET /Banco/ExportarListado
        public ActionResult ExportarListado()
        {
            var bancos = Banco.FindAllStatic();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Codigo,Nombre,Direccion,Telefono");
            foreach (var b in bancos)
            {
                csv.AppendFormat("{0},{1},{2},{3}\r\n",
                    b.Codigo,
                    EscapeCsv(b.Nombre),
                    EscapeCsv(b.Direccion),
                    EscapeCsv(b.Telefono));
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                        .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                        "text/csv; charset=utf-8", "bancos.csv");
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