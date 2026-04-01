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

        [StringLength(15)]
        [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$",
            ErrorMessage = "Telefone inválido. Use o formato (11) 99999-9999")]
        [Display(Name = "Telefone")]
        public string telefone { get; set; }

        [StringLength(14)]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$",
            ErrorMessage = "CPF inválido. Use o formato 000.000.000-00")]
        [Display(Name = "CPF")]
        public string cpf { get; set; }

        [Required(ErrorMessage = "O nível do usuário é obrigatório.")]
        [Display(Name = "Nível")]
        public NivelUsuario nivel_usuario { get; set; }

      
        public virtual ICollection<Pedido> Pedidos { get; set; }
    }
}
