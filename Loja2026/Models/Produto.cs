using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loja2026.Models
{
    [Table("Produto")]
    public class Produto
    {
        [Key]
        public int idProduto { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(45)]
        [Display(Name = "Nome")]
        public string nome { get; set; }

        [StringLength(45)]
        [Display(Name = "Descrição")]
        public string descricao { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Display(Name = "Preço")]
        public decimal preco { get; set; }

        [Required(ErrorMessage = "O estoque é obrigatório.")]
        [Display(Name = "Estoque")]
        public int estoque { get; set; }

        [StringLength(255)]
        [Display(Name = "Imagem")]
        public string imagemUrl { get; set; }

        [ForeignKey("Categoria")]
        public int Categoria_idCategoria { get; set; }

        public virtual Categoria Categoria { get; set; }
        public virtual ICollection<ItemPedido> ItensPedido { get; set; }
    }
}