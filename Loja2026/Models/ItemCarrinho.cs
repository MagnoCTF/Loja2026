using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Loja2026.Models
{
    public class ItemCarrinho
    {
        public int idProduto { get; set; }
        public string nomeProduto { get; set; }
        public decimal preco { get; set; }
        public int quantidade { get; set; }
        public string imagemUrl { get; set; }
        public int estoque { get; set; }

        public decimal subtotal
        {
            get { return preco * quantidade; }
        }
    }
}
