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
            string senhaHasheada = Loja2026.Helpers.CriptoHelper.HashSHA256("123");

            context.Usuarios.AddOrUpdate(u => u.email,
                new Loja2026.Models.Usuario
                {
                    nome = "Administrador",
                    email = "admin@loja.com",
                    senha = senhaHasheada,
                    telefone = "11999999999",
                    cpf = "00000000000",
                    nivel_usuario = Loja2026.Models.NivelUsuario.Admin
                }
            );
        }
    }
}
