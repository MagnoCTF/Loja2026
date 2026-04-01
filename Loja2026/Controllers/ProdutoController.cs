using Loja2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace Loja2026.Controllers
{
    public class ProdutoController : Controller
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
                var produtos = db.Produtos.AsQueryable();

                if (!string.IsNullOrEmpty(busca))
                {
                    produtos = produtos.Where(p => p.nome.Contains(busca) ||
                                                  p.descricao.Contains(busca));
                    ViewBag.BuscaAtual = busca;
                }

                return View(produtos.OrderBy(p => p.nome).ToList());
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar produtos: " + ex.Message;
                return View(new List<Produto>());
            }
        }

        public ActionResult Create()
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if ((NivelUsuario)Session["NivelUsuario"] == NivelUsuario.Cliente)
                return RedirectToAction("Index", "Home");

            try
            {
                ViewBag.Categorias = db.Categorias.OrderBy(c => c.nome).ToList();
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar categorias: " + ex.Message;
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Produto produto, HttpPostedFileBase fotoUpload)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                if (ModelState.IsValid)
                {
                    if (fotoUpload != null && fotoUpload.ContentLength > 0)
                    {
                        string nomeArquivo = System.IO.Path.GetFileName(fotoUpload.FileName);
                        string caminhoServidor = System.IO.Path.Combine(
                            Server.MapPath("~/Content/images"), nomeArquivo);
                        fotoUpload.SaveAs(caminhoServidor);
                        produto.imagemUrl = "~/Content/images/" + nomeArquivo;
                    }
                    else
                    {
                        produto.imagemUrl = "~/Content/images/default.jpg";
                    }

                    db.Produtos.Add(produto);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao salvar produto: " + ex.Message;
            }

            ViewBag.Categorias = db.Categorias.OrderBy(c => c.nome).ToList();
            return View(produto);
        }


        public ActionResult Edit(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            try
            {
                Produto produto = db.Produtos.Find(id);

                if (produto == null)
                    return HttpNotFound();

                ViewBag.Categorias = db.Categorias.OrderBy(c => c.nome).ToList();
                return View("Create", produto);
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao carregar produto: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Produto produto, HttpPostedFileBase fotoUpload)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            ModelState.Remove("imagemUrl");

            try
            {
                if (ModelState.IsValid)
                {
                    var produtoOriginal = db.Produtos.Find(produto.idProduto);

                    produtoOriginal.nome = produto.nome;
                    produtoOriginal.descricao = produto.descricao;
                    produtoOriginal.preco = produto.preco;
                    produtoOriginal.estoque = produto.estoque;
                    produtoOriginal.Categoria_idCategoria = produto.Categoria_idCategoria;

                    if (fotoUpload != null && fotoUpload.ContentLength > 0)
                    {
                        string nomeArquivo = System.IO.Path.GetFileName(fotoUpload.FileName);
                        string caminhoServidor = System.IO.Path.Combine(
                            Server.MapPath("~/Content/images"), nomeArquivo);
                        fotoUpload.SaveAs(caminhoServidor);
                        produtoOriginal.imagemUrl = "~/Content/images/" + nomeArquivo;
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao atualizar produto: " + ex.Message;
            }

            ViewBag.Categorias = db.Categorias.OrderBy(c => c.nome).ToList();
            return View("Create", produto);
        }


        public ActionResult Delete(int? id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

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

    
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["UsuarioLogado"] == null)
                return RedirectToAction("Login", "Admin");

            try
            {
                Produto produto = db.Produtos.Find(id);

                if (!string.IsNullOrEmpty(produto.imagemUrl) &&
                    produto.imagemUrl != "~/Content/images/default.jpg")
                {
                    string caminhoFisico = Server.MapPath(produto.imagemUrl);
                    if (System.IO.File.Exists(caminhoFisico))
                        System.IO.File.Delete(caminhoFisico);
                }

                db.Produtos.Remove(produto);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao excluir produto: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
