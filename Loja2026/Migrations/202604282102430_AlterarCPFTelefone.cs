namespace Loja2026.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AlterarCPFTelefone : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Usuario", "telefone", c => c.String(maxLength: 11));
            AlterColumn("dbo.Usuario", "cpf", c => c.String(maxLength: 11));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Usuario", "cpf", c => c.String(maxLength: 14));
            AlterColumn("dbo.Usuario", "telefone", c => c.String(maxLength: 15));
        }
    }
}
