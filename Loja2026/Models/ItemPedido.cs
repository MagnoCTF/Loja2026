using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loja2026.Models
{
    [Table("ItemPedido")]
    public class ItemPedido
    {
        [Key]
        public int idItemPedido { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Display(Name = "Quantidade")]
        public int quantidade { get; set; }

        [Required(ErrorMessage = "O preço unitário é obrigatório.")]
        [Display(Name = "Preço Unitário")]
        public decimal preco_unitario { get; set; }


        [ForeignKey("Pedido")]
        public int Pedido_idPedido { get; set; }

        [ForeignKey("Produto")]
        public int Produto_idProduto { get; set; }

        public virtual Pedido Pedido { get; set; }
        public virtual Produto Produto { get; set; }
    }
}