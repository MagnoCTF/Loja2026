using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loja2026.Models
{
    [Table("Categoria")]
    public class Categoria
    {
        [Key]
        public int idCategoria { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(45)]
        [Display(Name = "Nome")]
        public string nome { get; set; }

        [StringLength(45)]
        [Display(Name = "Descrição")]
        public string descricao { get; set; }

        public virtual ICollection<Produto> Produtos { get; set; }
    }
}