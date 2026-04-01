namespace Loja2026.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AlterarCPF : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Usuario", "cpf", c => c.String(maxLength: 14));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Usuario", "cpf", c => c.String(maxLength: 20));
        }
    }
}
