using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;

namespace Loja2026.Controllers
{
    public class PedidoController : Controller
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
                var pedidos = db.Pedidos.AsQueryable();

                if (!string.IsNullOrEmpty(busca))
                {
                    pedidos = pedidos.Where(p => p.Usuario.nome.Contains(busca) ||
                                                 p.Usuario.email.Contains(busca));
                    ViewBag.BuscaAtual = busca;
                }

                return View(pedidos.OrderByDescending(p => p.data_pedido).ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar pedidos: " + ex.Message;
                return View(new List<Pedido>());
            }
        }

   
        public ActionResult Detalhes(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Cliente)
                return RedirectToAction("Index", "Home");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            try
            {
                Pedido pedido = db.Pedidos.Find(id);

                if (pedido == null)
                    return HttpNotFound();

                return View(pedido);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar pedido: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AtualizarStatus(int id, int status)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                Pedido pedido = db.Pedidos.Find(id);

                if (pedido == null)
                    return HttpNotFound();

                pedido.status = (StatusPedido)status;
                db.SaveChanges();

                return RedirectToAction("Detalhes", new { id = id });
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao atualizar status: " + ex.Message;
                return RedirectToAction("Detalhes", new { id = id });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AtualizarStatusPagamento(int id, int statusPagamento)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                Pedido pedido = db.Pedidos.Find(id);

                if (pedido == null)
                    return HttpNotFound();

                pedido.Pagamento.status_pagamento = (StatusPagamento)statusPagamento;
                db.SaveChanges();

                return RedirectToAction("Detalhes", new { id = id });
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao atualizar pagamento: " + ex.Message;
                return RedirectToAction("Detalhes", new { id = id });
            }
        }
    }
}