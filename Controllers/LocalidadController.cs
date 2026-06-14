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
    public class LocalidadController : Controller
    {
        public ActionResult Index()
        {
            var localidades = Localidad.FindAllStatic();            
            return View(localidades);
        }

        public ActionResult Create()
        {
            var model = new LocalidadModel { IsNew = true };
            return View(model);
        }
                
        [HttpPost]
        public ActionResult Create(LocalidadModel model)
        {
            model.IsNew = true;
            if (!ModelState.IsValid)
                return View(model);
                
            Localidad loc = new Localidad { Codigo = model.CodigoPostal, Nombre = model.Nombre };

            if (loc.SaveObj())
            {
                TempData["Success"] = "Localidad creada correctamente.";
                return Redirect("/Localidad");
            }

            ModelState.AddModelError("", "Error al crear la localidad.");
            return View(model);            
        }

        public ActionResult Show(int codigo)
        {
            var loc = Localidad.FindByKeyStatic(codigo);
            if (loc == null)
                return Redirect("/Localidad");
            var model = new LocalidadModel { CodigoPostal = loc.Codigo, Nombre = loc.Nombre, IsNew = false };
            return View(model);
        }

        [HttpPost]
        public ActionResult Update(LocalidadModel model)
        {
            if (!ModelState.IsValid)
                return View("Show", model);

            Localidad loc = Localidad.FindByKeyStatic(model.CodigoPostal);
            if (loc == null)
                return Redirect("/Localidad");

            loc.Nombre = model.Nombre;

            if (loc.SaveObj())
            {
                TempData["Success"] = "Localidad actualizada correctamente.";
                return Redirect("/Localidad");
            }

            ModelState.AddModelError("", "Error al actualizar la localidad.");
            return View("Show", model);
        }

        [HttpPost]
        public ActionResult Delete(int codigo)
        {
            Localidad loc = Localidad.FindByKeyStatic(codigo);
            if (loc != null)
            {
                if (loc.DeleteObj())
                    TempData["Success"] = "Localidad eliminada correctamente.";
                else
                    TempData["Error"] = "No se puede eliminar la localidad porque esta siendo utilizada por otros registros.";
            }
            return Redirect("/Localidad");
        }
        
        public ActionResult Listar()
        {
            var datatable = new DataTableLocalidad { data = Localidad.FindAllStatic().Select(e => new LocalidadModel { CodigoPostal = e.Codigo, Nombre = e.Nombre }).ToList() };
            return Content(JsonConvert.SerializeObject(datatable));
        }
        
    }
}
