using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nautilus.db;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    public class ProductoController : Controller
    {
        //
        // GET: /Producto/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Listado()
        {
            var all = Producto.FindAllStatic();
            var model = all.Select(p => new ProductoModelViewList { Codigo = p.Codigo, Descripcion = p.Descripcion }).ToList(); 
            return View(model);
        }

    }
}
