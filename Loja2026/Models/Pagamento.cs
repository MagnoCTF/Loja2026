using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loja2026.Models
{
    public enum FormaPagamento
    {
        Pix = 1,
        Cartao = 2,
        Boleto = 3
    }

    public enum StatusPagamento
    {
        Pendente = 1,
        Aprovado = 2,
        Recusado = 3,
        Estornado = 4
    }

    [Table("Pagamento")]
    public class Pagamento
    {
        [Key]
        [ForeignKey("Pedido")]
        public int idPagamento { get; set; }

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        [Display(Name = "Forma de Pagamento")]
        public FormaPagamento forma_pagamento { get; set; }

        [Required(ErrorMessage = "O status do pagamento é obrigatório.")]
        [Display(Name = "Status do Pagamento")]
        public StatusPagamento status_pagamento { get; set; }

        [Required(ErrorMessage = "A data do pagamento é obrigatória.")]
        [Display(Name = "Data do Pagamento")]
        [DataType(DataType.DateTime)]
        public DateTime data_pagamento { get; set; }

        [Required(ErrorMessage = "O valor é obrigatório.")]
        [Display(Name = "Valor")]
        public decimal valor { get; set; }


        public virtual Pedido Pedido { get; set; }
    }
}
