using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;
using Loja2026.Helpers;

namespace Loja2026.Controllers
{
    public class AdminController : Controller
    {
        private LojaContext db = new LojaContext();

  
        public ActionResult Login()
        {
            if (Session["UsuarioLogado"] != null)
            {
                if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Admin ||
                    (NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Funcionario)
                    return RedirectToAction("Dashboard");
                else
                    return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string senha)
        {
            
            string senhaHasheada = CriptoHelper.HashSHA256(senha);

            var usuario = db.Usuarios.FirstOrDefault(u => u.email == email && u.senha == senhaHasheada);

            if (usuario != null)
            {
                Session["UsuarioLogado"] = usuario.nome;
                Session["NivelUsuario"] = usuario.nivel_usuario;
                Session["IdUsuario"] = usuario.idUsuario;

                if (usuario.nivel_usuario == NivelUsuario.Admin ||
                    usuario.nivel_usuario == NivelUsuario.Funcionario)
                    return RedirectToAction("Dashboard");
                else
                    return RedirectToAction("Index", "Home");
            }

            ViewBag.Erro = "E-mail ou senha inválidos!";
            return View();
        }

        [Loja2026.Filtros.FiltroAcesso]
        public ActionResult Dashboard()
        {
            if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Cliente)
                return RedirectToAction("Index", "Home");

            return View();
        }

       
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}