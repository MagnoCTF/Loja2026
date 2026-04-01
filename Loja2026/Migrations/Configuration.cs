namespace Loja2026.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Loja2026.Models.LojaContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(Loja2026.Models.LojaContext context)
        {
            context.Usuarios.AddOrUpdate(u => u.email,
                new Loja2026.Models.Usuario
                {
                    nome = "Administrador",
                    email = "admin@loja.com",
                    senha = "123",
                    telefone = "(11) 99999-9999",
                    cpf = "000.000.000-00",
                    nivel_usuario = Loja2026.Models.NivelUsuario.Admin
                }
            );
        }
    }
}
