using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;

namespace Loja2026.Controllers
{
    public class CategoriaController : Controller
    {
        private LojaContext db = new LojaContext();


        public ActionResult Index(string busca)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Cliente)
                return RedirectToAction("Index", "Home");

            try
            {
                var categorias = db.Categorias.AsQueryable();

                if (!string.IsNullOrEmpty(busca))
                {
                    categorias = categorias.Where(c => c.nome.Contains(busca) ||
                                                      c.descricao.Contains(busca));
                    ViewBag.BuscaAtual = busca;
                }

                return View(categorias.OrderBy(c => c.nome).ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar categorias: " + ex.Message;
                return View(new List<Categoria>());
            }
        }

        public ActionResult Create()
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Cliente)
                return RedirectToAction("Index", "Home");

            return View();
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Categoria categoria)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                if (ModelState.IsValid)
                {
                    db.Categorias.Add(categoria);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao salvar categoria: " + ex.Message;
            }

            return View(categoria);
        }


        public ActionResult Edit(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            try
            {
                Categoria categoria = db.Categorias.Find(id);

                if (categoria == null)
                    return HttpNotFound();

                return View("Create", categoria);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar categoria: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Categoria categoria)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                if (ModelState.IsValid)
                {
                    var categoriaOriginal = db.Categorias.Find(categoria.idCategoria);

                    categoriaOriginal.nome = categoria.nome;
                    categoriaOriginal.descricao = categoria.descricao;

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao atualizar categoria: " + ex.Message;
            }

            return View("Create", categoria);
        }

     
        public ActionResult Delete(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            try
            {
                Categoria categoria = db.Categorias.Find(id);

                if (categoria == null)
                    return HttpNotFound();

                return View(categoria);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar categoria: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: /Categoria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                Categoria categoria = db.Categorias.Find(id);
                db.Categorias.Remove(categoria);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao excluir categoria: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}