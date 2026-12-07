using proyWatchlist.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace proyWatchlist.Controllers
{
    public class WatchlistController : Controller
    {
        List<Estado> pa_listarEstados()
        {
            var lista = new List<Estado>();
            SqlDataReader lector =
                DBHelper.RetornaReader("pa_listarEstados");
            
            while (lector.Read())
            {
                lista.Add(
                    new Estado
                    {
                        IdEstado = lector.GetString(0),
                        Nombre = lector.GetString(1)
                    });
            }
            
            lector.Close();
            return lista;
        }

        List<Tipo> pa_listarTipos()
        {
            var lista = new List<Tipo>();
            SqlDataReader lector =
                DBHelper.RetornaReader("pa_listarTipos");

            while (lector.Read())
            {
                lista.Add(
                    new Tipo
                    {
                        IdTipo = lector.GetString(0),
                        Nombre = lector.GetString(1)
                    });
            }
    
            lector.Close();
            return lista;
        }

        List<Contenido> pa_listarCont()
        {
            var tipos = pa_listarTipos().ToDictionary(t => t.IdTipo.Trim(), t => t.Nombre);
            var estados = pa_listarEstados().ToDictionary(e => e.IdEstado.Trim(), e => e.Nombre);
            var lista = new List<Contenido>();
            SqlDataReader lector =
                DBHelper.RetornaReader("pa_listarCont");

            while (lector.Read())
            {
                string idTipo = lector.GetString(2).Trim();
                string idEstado = lector.GetString(3).Trim();
                lista.Add(
                    new Contenido
                    {
                        IdCont = lector.GetInt32(0),
                        Titulo = lector.GetString(1),
                        IdTipo = idTipo,
                        IdEstado = idEstado,
                        NombreTipo = tipos.ContainsKey(idTipo) ? tipos[idTipo] : idTipo,
                        NombreEstado = estados.ContainsKey(idEstado) ? estados[idEstado] : idEstado,
                        Calificacion = lector.IsDBNull(4) ? 0 : lector.GetInt32(4),
                        Comentarios = lector.IsDBNull(5) ? "" : lector.GetString(5),
                        Foto = lector.IsDBNull(6) ? null : lector.GetString(6)
                    });
            }
    
            lector.Close();
            return lista;
        }

 
        // GET: Watchlist
        public ActionResult IndexWatchlist()
        {
            return View(pa_listarCont());
        }

        //GET : Watchlist/Create
        public ActionResult Create()
        {
            ViewBag.ListaEstados = new SelectList(pa_listarEstados(), "IdEstado", "Nombre");
            ViewBag.ListaTipos = new SelectList(pa_listarTipos(), "IdTipo", "Nombre");
            return View(new Contenido());
        }


        //POST : Watchlist/Create
        [HttpPost]
        public ActionResult Create(Contenido cont, HttpPostedFileBase f)
        {
            ViewBag.ListaEstados = new SelectList(pa_listarEstados(), "IdEstado", "Nombre");
            ViewBag.ListaTipos = new SelectList(pa_listarTipos(), "IdTipo", "Nombre");

            try
            {

                if (f == null)
                {
                    ViewBag.mensaje = "Debes seleccionar una Imagen";
                    return View(cont);
                }

                if (Path.GetExtension(f.FileName).ToLower() != ".jpg")
                {
                    ViewBag.mensaje = "Debe ser una imagen JPG";
                    return View(cont);
                }
                if (ModelState.IsValid)
                {
                    string nombreArchivo = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLower();
                    cont.Foto = "~/Fotos/" + nombreArchivo;

                    DBHelper.EjecutaMantenimiento("pa_crearCont",
                        cont.Titulo, cont.IdTipo, cont.IdEstado, cont.Calificacion, cont.Comentarios, cont.Foto);

                    f.SaveAs(Path.Combine(Server.MapPath("~/Fotos/"), nombreArchivo));

                    TempData["mensaje"] =
                        $"Se registró correctamente al Contenido: {cont.Titulo}";

                    return RedirectToAction("IndexWatchlist");
                }
            }
            catch (SqlException ex)
            {
                ViewBag.mensaje = ex.Message;
            }
            return View(cont);
        }

        //GET : Watchlist/Details/5
        public ActionResult Details(int id)
        {
            Contenido obj = pa_listarCont().FirstOrDefault(x => x.IdCont == id);
            return View(obj);
        }

        //GET : Watchlist/Edit/5
        public ActionResult Edit(int id)
        {
            Contenido obj = pa_listarCont().FirstOrDefault(x => x.IdCont == id);
            ViewBag.ListaEstados = new SelectList(pa_listarEstados(), "IdEstado", "Nombre", obj.IdEstado);
            ViewBag.ListaTipos = new SelectList(pa_listarTipos(), "IdTipo", "Nombre", obj.IdTipo);
            return View(obj);
        }



        //POST : Watchlist/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, Contenido cont, HttpPostedFileBase f)
        {
            ViewBag.ListaEstados = new SelectList(pa_listarEstados(), "IdEstado", "Nombre");
            ViewBag.ListaTipos = new SelectList(pa_listarTipos(), "IdTipo", "Nombre");

            try
            {
                if (f != null && Path.GetExtension(f.FileName).ToLower() != ".jpg")
                {
                    ViewBag.mensaje = "Debe ser una imagen JPG";
                    return View(cont);
                }

                if (ModelState.IsValid)
                {
                    if (f != null)
                    {
                        string nombreArchivo = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLower();
                        cont.Foto = "~/Fotos/" + nombreArchivo;
                        f.SaveAs(Path.Combine(Server.MapPath("~/Fotos/"), nombreArchivo));
                    }

                    DBHelper.EjecutaMantenimiento("pa_actualizarCont",
                        cont.IdCont, cont.Titulo, cont.IdTipo, cont.IdEstado,
                        cont.Calificacion, cont.Comentarios, cont.Foto);

                    TempData["mensaje"] =
                        $"Se actualizó correctamente al Contenido: {cont.Titulo}";

                    return RedirectToAction("IndexWatchlist");
                }
            }
            catch (SqlException ex)
            {
                ViewBag.mensaje = ex.Message;
            }
            return View(cont);
        }

        //GET : Watchlist/Delete/5
        public ActionResult Delete(int id)
        {
            Contenido obj = pa_listarCont().FirstOrDefault(x => x.IdCont == id);
            return View(obj);
        }

        //POST : Watchlist/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            Contenido obj = pa_listarCont().FirstOrDefault(x => x.IdCont == id);
            try
            {
       
                DBHelper.EjecutaMantenimiento("pa_eliminarCont",
                        obj.IdCont);
               
                TempData["mensaje"] =
                    $"Se eliminó correctamente el Contenido: {obj.Titulo}";
                
                return RedirectToAction("IndexWatchlist");
            }
            catch (SqlException ex)
            {
                ViewBag.mensaje = ex.Message;
            }
            return View(obj);
        }
    }
}