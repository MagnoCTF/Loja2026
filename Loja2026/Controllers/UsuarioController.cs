using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;

namespace Loja2026.Controllers
{
    public class UsuarioController : Controller
    {
        private LojaContext db = new LojaContext();

       
        public ActionResult Index(string busca)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] != NivelUsuario.Admin)
                return RedirectToAction("Index", "Home");

            try
            {
                var usuarios = db.Usuarios.AsQueryable();

                if (!string.IsNullOrEmpty(busca))
                {
                    usuarios = usuarios.Where(u => u.nome.Contains(busca) ||
                                                   u.email.Contains(busca));
                    ViewBag.BuscaAtual = busca;
                }

                return View(usuarios.OrderBy(u => u.nome).ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar usuários: " + ex.Message;
                return View(new List<Usuario>());
            }
        }


        public ActionResult Cadastro()
        {
            if (Session["UsuarioLogado"] != null)
                return RedirectToAction("Dashboard", "Admin");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cadastro(Usuario usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var emailExiste = db.Usuarios.Any(u => u.email == usuario.email);
                    if (emailExiste)
                    {
                        ViewBag.Erro = "Este e-mail já está cadastrado!";
                        return View(usuario);
                    }

                    usuario.nivel_usuario = NivelUsuario.Cliente;

                    db.Usuarios.Add(usuario);
                    db.SaveChanges();

                    Session["UsuarioLogado"] = usuario.nome;
                    Session["NivelUsuario"] = usuario.nivel_usuario;
                    Session["IdUsuario"] = usuario.idUsuario;

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao cadastrar usuário: " + ex.Message;
            }

            return View(usuario);
        }


        public ActionResult Create()
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] != NivelUsuario.Admin)
                return RedirectToAction("Index", "Home");

            return View();
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario usuario)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                if (ModelState.IsValid)
                {
                    var emailExiste = db.Usuarios.Any(u => u.email == usuario.email);
                    if (emailExiste)
                    {
                        ViewBag.Erro = "Este e-mail já está cadastrado!";
                        return View(usuario);
                    }

                    db.Usuarios.Add(usuario);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao salvar usuário: " + ex.Message;
            }

            return View(usuario);
        }

    
        public ActionResult Edit(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] != NivelUsuario.Admin)
                return RedirectToAction("Index", "Home");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            try
            {
                Usuario usuario = db.Usuarios.Find(id);

                if (usuario == null)
                    return HttpNotFound();

                return View("Create", usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar usuário: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Usuario usuario)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                if (ModelState.IsValid)
                {
                    var usuarioOriginal = db.Usuarios.Find(usuario.idUsuario);

                    usuarioOriginal.nome = usuario.nome;
                    usuarioOriginal.email = usuario.email;
                    usuarioOriginal.telefone = usuario.telefone;
                    usuarioOriginal.cpf = usuario.cpf;
                    usuarioOriginal.nivel_usuario = usuario.nivel_usuario;

                    if (!string.IsNullOrEmpty(usuario.senha))
                        usuarioOriginal.senha = usuario.senha;

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao atualizar usuário: " + ex.Message;
            }

            return View("Create", usuario);
        }


        public ActionResult Delete(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] != NivelUsuario.Admin)
                return RedirectToAction("Index", "Home");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            try
            {
                Usuario usuario = db.Usuarios.Find(id);

                if (usuario == null)
                    return HttpNotFound();

                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar usuário: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                Usuario usuario = db.Usuarios.Find(id);
                db.Usuarios.Remove(usuario);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao excluir usuário: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}