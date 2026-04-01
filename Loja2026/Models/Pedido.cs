using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loja2026.Models
{
    public enum StatusPedido
    {
        Pendente = 1,
        Confirmado = 2,
        EmTransporte = 3,
        Entregue = 4,
        Cancelado = 5
    }

    [Table("Pedido")]
    public class Pedido
    {
        [Key]
        public int idPedido { get; set; }

        [Required(ErrorMessage = "A data do pedido é obrigatória.")]
        [Display(Name = "Data do Pedido")]
        [DataType(DataType.DateTime)]
        public DateTime data_pedido { get; set; }

        [Required(ErrorMessage = "O status é obrigatório.")]
        [Display(Name = "Status")]
        public StatusPedido status { get; set; }

        [Required(ErrorMessage = "O valor total é obrigatório.")]
        [Display(Name = "Valor Total")]
        public decimal valor_total { get; set; }


        [ForeignKey("Usuario")]
        public int Usuario_idUsuario { get; set; }


        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<ItemPedido> ItensPedido { get; set; }
        public virtual Pagamento Pagamento { get; set; }
    }
}