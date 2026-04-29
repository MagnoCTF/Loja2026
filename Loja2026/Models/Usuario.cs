using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loja2026.Models
{
    public enum NivelUsuario
    {
        Admin = 1,
        Cliente = 2,
        Funcionario = 3
    }

    [Table("Usuario")]
    public class Usuario
    {
        [Key]
        public int idUsuario { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(45)]
        [Display(Name = "Nome")]
        public string nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [StringLength(45)]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [Display(Name = "E-mail")]
        public string email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(72)]
        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string senha { get; set; }

        [StringLength(11)]
        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "Telefone inválido. Digite apenas os 11 números. Ex: 11999999999")]
        [Display(Name = "Telefone")]
        public string telefone { get; set; }

        [StringLength(11)]
        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "CPF inválido. Digite apenas os 11 números. Ex: 12345678901")]
        [Display(Name = "CPF")]
        public string cpf { get; set; }

        [Required(ErrorMessage = "O nível do usuário é obrigatório.")]
        [Display(Name = "Nível")]
        public NivelUsuario nivel_usuario { get; set; }


        public virtual ICollection<Pedido> Pedidos { get; set; }
    }
}