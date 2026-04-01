using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;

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
            var usuario = db.Usuarios.FirstOrDefault(u => u.email == email && u.senha == senha);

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

        public ActionResult Dashboard()
        {

            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login");

            if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Cliente)
                return RedirectToAction("Index", "Home");

            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}