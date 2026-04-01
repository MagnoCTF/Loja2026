using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;

namespace Loja2026.Controllers
{
    public class CarrinhoController : Controller
    {
        private LojaContext db = new LojaContext();

        
        private List<ItemCarrinho> PegarCarrinho()
        {
            if (Session["Carrinho"] == null)
                Session["Carrinho"] = new List<ItemCarrinho>();

            return (List<ItemCarrinho>)Session["Carrinho"];
        }

  
        public ActionResult Index()
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            var carrinho = PegarCarrinho();
            return View(carrinho);
        }

    
        [HttpPost]
        public ActionResult Adicionar(int idProduto, int quantidade)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                var produto = db.Produtos.Find(idProduto);

                if (produto == null)
                    return HttpNotFound();

                var carrinho = PegarCarrinho();

               
                var itemExistente = carrinho.FirstOrDefault(i => i.idProduto == idProduto);

                if (itemExistente != null)
                {
              
                    itemExistente.quantidade += quantidade;
                }
                else
                {
                  
                    carrinho.Add(new ItemCarrinho
                    {
                        idProduto = produto.idProduto,
                        nomeProduto = produto.nome,
                        preco = produto.preco,
                        quantidade = quantidade,
                        imagemUrl = produto.imagemUrl
                    });
                }

                Session["Carrinho"] = carrinho;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao adicionar produto: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

 
        [HttpPost]
        public ActionResult Remover(int idProduto)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                var carrinho = PegarCarrinho();
                var item = carrinho.FirstOrDefault(i => i.idProduto == idProduto);

                if (item != null)
                    carrinho.Remove(item);

                Session["Carrinho"] = carrinho;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao remover produto: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

  
        [HttpPost]
        public ActionResult AtualizarQuantidade(int idProduto, int quantidade)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                var carrinho = PegarCarrinho();
                var item = carrinho.FirstOrDefault(i => i.idProduto == idProduto);

                if (item != null)
                {
                    if (quantidade <= 0)
                        carrinho.Remove(item);
                    else
                        item.quantidade = quantidade;
                }

                Session["Carrinho"] = carrinho;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao atualizar quantidade: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

    
        public ActionResult Finalizar()
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            var carrinho = PegarCarrinho();

            if (carrinho.Count == 0)
                return RedirectToAction("Index");

            return View(carrinho);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmarPedido(FormaPagamento formaPagamento)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            var carrinho = PegarCarrinho();

            if (carrinho.Count == 0)
                return RedirectToAction("Index");

            try
            {
              
                var pedido = new Pedido
                {
                    data_pedido = DateTime.Now,
                    status = StatusPedido.Pendente,
                    valor_total = carrinho.Sum(i => i.preco * i.quantidade),
                    Usuario_idUsuario = (int)Session["IdUsuario"]
                };

                db.Pedidos.Add(pedido);
                db.SaveChanges();

           
                foreach (var item in carrinho)
                {
                    var itemPedido = new ItemPedido
                    {
                        Pedido_idPedido = pedido.idPedido,
                        Produto_idProduto = item.idProduto,
                        quantidade = item.quantidade,
                        preco_unitario = item.preco
                    };

                    db.ItensPedido.Add(itemPedido);
                }

                var pagamento = new Pagamento
                {
                    idPagamento = pedido.idPedido,
                    forma_pagamento = formaPagamento,
                    status_pagamento = StatusPagamento.Pendente,
                    data_pagamento = DateTime.Now,
                    valor = pedido.valor_total
                };

                db.Pagamentos.Add(pagamento);
                db.SaveChanges();

            
                Session["Carrinho"] = null;

                return RedirectToAction("Confirmacao", new { id = pedido.idPedido });
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao confirmar pedido: " + ex.Message;
                return View("Finalizar", carrinho);
            }
        }


        public ActionResult Confirmacao(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if (id == null)
                return RedirectToAction("Index", "Home");

            try
            {
                var pedido = db.Pedidos.Find(id);

                if (pedido == null)
                    return HttpNotFound();

                return View(pedido);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar confirmação: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }
    }
}