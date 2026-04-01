using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loja2026.Models;

namespace Loja2026.Controllers
{
    public class HomeController : Controller
    {
        private LojaContext db = new LojaContext();

        public ActionResult Index(string busca, int? categoriaId)
        {
            try
            {
                var produtos = db.Produtos.AsQueryable();

      
                if (categoriaId.HasValue)
                {
                    produtos = produtos.Where(p => p.Categoria_idCategoria == categoriaId);
                    ViewBag.CategoriaAtual = categoriaId;
                }

           
                if (!string.IsNullOrEmpty(busca))
                {
                    produtos = produtos.Where(p => p.nome.Contains(busca) ||
                                                   p.descricao.Contains(busca));
                    ViewBag.BuscaAtual = busca;
                }

                ViewBag.Categorias = db.Categorias.OrderBy(c => c.nome).ToList();

                return View(produtos.OrderBy(p => p.nome).ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar produtos: " + ex.Message;
                return View(new List<Produto>());
            }
        }


        public ActionResult Detalhes(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            try
            {
                Produto produto = db.Produtos.Find(id);

                if (produto == null)
                    return HttpNotFound();

                return View(produto);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar produto: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}