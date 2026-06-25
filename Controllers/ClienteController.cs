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
    public class ClienteController : Controller
    {
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            var all = Cliente.FindAllStatic();
            int total = all.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ClienteModelViewList
                {
                    Localidad = e.LocalidadObj != null ? e.LocalidadObj.Nombre : "",
                    RazonSocial = e.RazonSocial,
                    Email = e.Email,
                    Celular = e.Celular,
                    Cuil = e.Cuil,
                    Direccion = e.Direccion,
                    Mayorista = e.Mayorista
                }).ToList();

            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["Total"] = total;
            return View(model);
        }

        public ActionResult Create()
        {
            var model = new ClienteModel();
            model.LocalidadesList = LocalidadStatic.GetListado();
            model.IsNew = true;
            return View(model);
        }

        public ActionResult Show(string cuil)
        {
            var cli = Cliente.FindByKeyStatic(cuil);
            if (cli == null)
                return Redirect("/Cliente");

            var model = new ClienteModel
            {
                Cuil = cli.Cuil,
                RazonSocial = cli.RazonSocial,
                Celular = cli.Celular,
                Direccion = cli.Direccion,
                CodPostal = cli.CodPostal,
                Email = cli.Email,
                Mayorista = cli.Mayorista,
                LocalidadesList = LocalidadStatic.GetListado()
            };

            var facturas = Factura.FindAllStatic("cuil_cliente='" + cuil + "'");
            ViewData["Facturas"] = facturas;
            return View(model);
        }

        [HttpPost]
        public ActionResult Create(ClienteModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View(model);

            Cliente cli = new Cliente
            {
                Cuil = model.Cuil,
                RazonSocial = model.RazonSocial,
                Direccion = model.Direccion,
                CodPostal = model.CodPostal,
                Email = model.Email,
                Mayorista = model.Mayorista,
                Celular = model.Celular
            };

            if (cli.SaveObj())
            {
                TempData["Success"] = "Cliente creado correctamente.";
                return Redirect("/Cliente");
            }

            ModelState.AddModelError("", "Error al crear el cliente.");
            return View(model);
        }

        [HttpPost]
        public ActionResult Update(ClienteModel model)
        {
            model.LocalidadesList = LocalidadStatic.GetListado();
            if (!ModelState.IsValid)
                return View(model);

            Cliente cli = Cliente.FindByKeyStatic(model.Cuil);
            cli.RazonSocial = model.RazonSocial;
            cli.Direccion = model.Direccion;
            cli.CodPostal = model.CodPostal;
            cli.Email = model.Email;
            cli.Mayorista = model.Mayorista;
            cli.Celular = model.Celular;

            if (cli.SaveObj())
            {
                TempData["Success"] = "Cliente actualizado correctamente.";
                return Redirect("/Cliente");
            }

            ModelState.AddModelError("", "Error al actualizar el cliente.");
            return View(model);

        }

            [HttpPost]
            public ActionResult Delete(string cuil)
            {
                Cliente cli = Cliente.FindByKeyStatic(cuil);
                if (cli != null)
                {
                    if (cli.DeleteObj())
                        TempData["Success"] = "Cliente eliminado correctamente.";
                    else
                        TempData["Error"] = "No se puede eliminar el cliente porque tiene facturas asociadas.";
                }
                return Redirect("/Cliente");
            }
        

        public ActionResult ClienteError()
        {
            return View();
        }

        public ActionResult Listado(string search, string sortField, string sortDir,
                                    int page = 1, int pageSize = 10)
        {
            var clientes = Cliente.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search;
                clientes = clientes.Where(c =>
                    (c.Cuil ?? "").Contains(s) ||
                    (c.RazonSocial ?? "").Contains(s) ||
                    (c.Email ?? "").Contains(s) ||
                    (c.Direccion ?? "").Contains(s) ||
                    (c.Celular ?? "").Contains(s) ||
                    (c.LocalidadObj != null && (c.LocalidadObj.Nombre ?? "").Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "cuil": clientes = asc ? clientes.OrderBy(c => c.Cuil).ToList() : clientes.OrderByDescending(c => c.Cuil).ToList(); break;
                case "razonSocial": clientes = asc ? clientes.OrderBy(c => c.RazonSocial).ToList() : clientes.OrderByDescending(c => c.RazonSocial).ToList(); break;
                case "email": clientes = asc ? clientes.OrderBy(c => c.Email).ToList() : clientes.OrderByDescending(c => c.Email).ToList(); break;
                case "direccion": clientes = asc ? clientes.OrderBy(c => c.Direccion).ToList() : clientes.OrderByDescending(c => c.Direccion).ToList(); break;
                case "celular": clientes = asc ? clientes.OrderBy(c => c.Celular).ToList() : clientes.OrderByDescending(c => c.Celular).ToList(); break;
                case "localidad":
                    clientes = asc
                        ? clientes.OrderBy(c => c.LocalidadObj != null ? c.LocalidadObj.Nombre : "").ToList()
                        : clientes.OrderByDescending(c => c.LocalidadObj != null ? c.LocalidadObj.Nombre : "").ToList();
                    break;
                default: clientes = clientes.OrderBy(c => c.RazonSocial).ToList(); break;
            }

            int total = clientes.Count;
            int totalPages = (int)Math.Ceiling((double)total / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var model = clientes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ClienteModelViewList
                {
                    Localidad = e.LocalidadObj != null ? e.LocalidadObj.Nombre : "",
                    RazonSocial = e.RazonSocial,
                    Email = e.Email,
                    Celular = e.Celular,
                    Cuil = e.Cuil,
                    Direccion = e.Direccion,
                    Mayorista = e.Mayorista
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
            var clientes = Cliente.FindAllStatic();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                clientes = clientes.Where(c =>
                    (c.Cuil ?? "").ToLower().Contains(s) ||
                    (c.RazonSocial ?? "").ToLower().Contains(s) ||
                    (c.Email ?? "").ToLower().Contains(s) ||
                    (c.Direccion ?? "").ToLower().Contains(s) ||
                    (c.Celular ?? "").ToLower().Contains(s) ||
                    (c.LocalidadObj != null && (c.LocalidadObj.Nombre ?? "").ToLower().Contains(s))
                ).ToList();
            }

            bool asc = sortDir != "desc";
            switch (sortField)
            {
                case "cuil": clientes = asc ? clientes.OrderBy(c => c.Cuil).ToList() : clientes.OrderByDescending(c => c.Cuil).ToList(); break;
                case "razonSocial": clientes = asc ? clientes.OrderBy(c => c.RazonSocial).ToList() : clientes.OrderByDescending(c => c.RazonSocial).ToList(); break;
                case "email": clientes = asc ? clientes.OrderBy(c => c.Email).ToList() : clientes.OrderByDescending(c => c.Email).ToList(); break;
                case "direccion": clientes = asc ? clientes.OrderBy(c => c.Direccion).ToList() : clientes.OrderByDescending(c => c.Direccion).ToList(); break;
                case "celular": clientes = asc ? clientes.OrderBy(c => c.Celular).ToList() : clientes.OrderByDescending(c => c.Celular).ToList(); break;
                case "localidad":
                    clientes = asc
                        ? clientes.OrderBy(c => c.LocalidadObj != null ? c.LocalidadObj.Nombre : "").ToList()
                        : clientes.OrderByDescending(c => c.LocalidadObj != null ? c.LocalidadObj.Nombre : "").ToList();
                    break;
                default: clientes = clientes.OrderBy(c => c.RazonSocial).ToList(); break;
            }

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Cuil;Razon Social;Email;Direccion;Localidad;Celular;Tipo");
            foreach (var c in clientes)
            {
                csv.AppendFormat("{0};{1};{2};{3};{4};{5};{6}\r\n",
                    EscapeCsv(c.Cuil),
                    EscapeCsv(c.RazonSocial),
                    EscapeCsv(c.Email),
                    EscapeCsv(c.Direccion),
                    EscapeCsv(c.LocalidadObj != null ? c.LocalidadObj.Nombre : ""),
                    EscapeCsv(c.Celular),
                    c.Mayorista ? "Mayorista" : "Minorista");
            }

            return File(System.Text.Encoding.UTF8.GetPreamble()
                .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(),
                "text/csv; charset=utf-8", "clientes.csv");
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        public ActionResult Listar()
        {
            var datatable = new DataTableCliente
            {
                data = Cliente.FindAllStatic().Select(e => new ClienteModelViewList
                {
                    Localidad = e.LocalidadObj != null ? e.LocalidadObj.Nombre : "",
                    RazonSocial = e.RazonSocial,
                    Email = e.Email,
                    Celular = e.Celular,
                    Cuil = e.Cuil,
                    Direccion = e.Direccion,
                    Mayorista = e.Mayorista
                }).ToList()
            };
            return Content(JsonConvert.SerializeObject(datatable));
        }
    }
}