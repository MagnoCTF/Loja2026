using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;
using Loja2026.Filtros;

namespace Loja2026.Controllers
{
    [FiltroAcesso]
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
            var carrinho = PegarCarrinho();
            return View(carrinho);
        }

        [HttpPost]
        public ActionResult Adicionar(int idProduto, int quantidade)
        {
            try
            {
                var produto = db.Produtos.Find(idProduto);

                if (produto == null)
                    return HttpNotFound();

                var carrinho = PegarCarrinho();
                var itemExistente = carrinho.FirstOrDefault(i => i.idProduto == idProduto);

                // Calcula a quantidade total que ficaria no carrinho
                int quantidadeTotal = quantidade;
                if (itemExistente != null)
                    quantidadeTotal += itemExistente.quantidade;

                // Valida se há estoque suficiente
                if (quantidadeTotal > produto.estoque)
                {
                    TempData["Erro"] = $"Quantidade indisponível. Estoque disponível: {produto.estoque} unidade(s).";
                    return RedirectToAction("Detalhes", "Home", new { id = idProduto });
                }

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
                        imagemUrl = produto.imagemUrl,
                        estoque = produto.estoque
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

        // POST: /Carrinho/AtualizarQuantidade
        [HttpPost]
        public ActionResult AtualizarQuantidade(int idProduto, int quantidade)
        {
            try
            {
                var carrinho = PegarCarrinho();
                var item = carrinho.FirstOrDefault(i => i.idProduto == idProduto);

                if (item != null)
                {
                    if (quantidade <= 0)
                    {
                        carrinho.Remove(item);
                    }
                    else
                    {
                        // Valida se a nova quantidade não ultrapassa o estoque
                        var produto = db.Produtos.Find(idProduto);
                        if (produto != null && quantidade > produto.estoque)
                        {
                            TempData["Erro"] = $"Quantidade indisponível. Estoque disponível: {produto.estoque} unidade(s).";
                            Session["Carrinho"] = carrinho;
                            return RedirectToAction("Index");
                        }

                        item.quantidade = quantidade;
                    }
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

        // GET: /Carrinho/Finalizar
        public ActionResult Finalizar()
        {
            var carrinho = PegarCarrinho();

            if (carrinho.Count == 0)
                return RedirectToAction("Index");

            return View(carrinho);
        }

        // POST: /Carrinho/ConfirmarPedido
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmarPedido(FormaPagamento formaPagamento)
        {
            var carrinho = PegarCarrinho();

            if (carrinho.Count == 0)
                return RedirectToAction("Index");

            try
            {
                // 1. Valida estoque de todos os itens antes de confirmar
                foreach (var item in carrinho)
                {
                    var produto = db.Produtos.Find(item.idProduto);
                    if (produto == null || item.quantidade > produto.estoque)
                    {
                        TempData["Erro"] = $"Produto '{item.nomeProduto}' não tem estoque suficiente. Disponível: {produto?.estoque ?? 0} unidade(s).";
                        return RedirectToAction("Index");
                    }
                }

                // 2. Cria o Pedido
                var pedido = new Pedido
                {
                    data_pedido = DateTime.Now,
                    status = StatusPedido.Pendente,
                    valor_total = carrinho.Sum(i => i.preco * i.quantidade),
                    Usuario_idUsuario = (int)Session["IdUsuario"]
                };

                db.Pedidos.Add(pedido);
                db.SaveChanges();

                // 3. Cria os ItensPedido e decrementa o estoque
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

                    // Decrementa o estoque do produto
                    var produtoDB = db.Produtos.Find(item.idProduto);
                    if (produtoDB != null)
                        produtoDB.estoque -= item.quantidade;
                }

                // 4. Cria o Pagamento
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

                // 5. Limpa o carrinho
                Session["Carrinho"] = null;

                return RedirectToAction("Confirmacao", new { id = pedido.idPedido });
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao confirmar pedido: " + ex.Message;
                return View("Finalizar", carrinho);
            }
        }

        // GET: /Carrinho/Confirmacao
        public ActionResult Confirmacao(int? id)
        {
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
