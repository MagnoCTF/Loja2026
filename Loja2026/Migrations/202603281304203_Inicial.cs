namespace Loja2026.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categoria",
                c => new
                    {
                        idCategoria = c.Int(nullable: false, identity: true),
                        nome = c.String(nullable: false, maxLength: 45),
                        descricao = c.String(maxLength: 45),
                    })
                .PrimaryKey(t => t.idCategoria);
            
            CreateTable(
                "dbo.Produto",
                c => new
                    {
                        idProduto = c.Int(nullable: false, identity: true),
                        nome = c.String(nullable: false, maxLength: 45),
                        descricao = c.String(maxLength: 45),
                        preco = c.Decimal(nullable: false, precision: 18, scale: 2),
                        estoque = c.Int(nullable: false),
                        imagemUrl = c.String(maxLength: 255),
                        Categoria_idCategoria = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.idProduto)
                .ForeignKey("dbo.Categoria", t => t.Categoria_idCategoria, cascadeDelete: true)
                .Index(t => t.Categoria_idCategoria);
            
            CreateTable(
                "dbo.ItemPedido",
                c => new
                    {
                        idItemPedido = c.Int(nullable: false, identity: true),
                        quantidade = c.Int(nullable: false),
                        preco_unitario = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Pedido_idPedido = c.Int(nullable: false),
                        Produto_idProduto = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.idItemPedido)
                .ForeignKey("dbo.Pedido", t => t.Pedido_idPedido, cascadeDelete: true)
                .ForeignKey("dbo.Produto", t => t.Produto_idProduto, cascadeDelete: true)
                .Index(t => t.Pedido_idPedido)
                .Index(t => t.Produto_idProduto);
            
            CreateTable(
                "dbo.Pedido",
                c => new
                    {
                        idPedido = c.Int(nullable: false, identity: true),
                        data_pedido = c.DateTime(nullable: false),
                        status = c.Int(nullable: false),
                        valor_total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Usuario_idUsuario = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.idPedido)
                .ForeignKey("dbo.Usuario", t => t.Usuario_idUsuario, cascadeDelete: true)
                .Index(t => t.Usuario_idUsuario);
            
            CreateTable(
                "dbo.Pagamento",
                c => new
                    {
                        idPagamento = c.Int(nullable: false),
                        forma_pagamento = c.Int(nullable: false),
                        status_pagamento = c.Int(nullable: false),
                        data_pagamento = c.DateTime(nullable: false),
                        valor = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.idPagamento)
                .ForeignKey("dbo.Pedido", t => t.idPagamento)
                .Index(t => t.idPagamento);
            
            CreateTable(
                "dbo.Usuario",
                c => new
                    {
                        idUsuario = c.Int(nullable: false, identity: true),
                        nome = c.String(nullable: false, maxLength: 45),
                        email = c.String(nullable: false, maxLength: 45),
                        senha = c.String(nullable: false, maxLength: 72),
                        telefone = c.String(maxLength: 45),
                        cpf = c.String(maxLength: 20),
                        nivel_usuario = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.idUsuario);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ItemPedido", "Produto_idProduto", "dbo.Produto");
            DropForeignKey("dbo.ItemPedido", "Pedido_idPedido", "dbo.Pedido");
            DropForeignKey("dbo.Pedido", "Usuario_idUsuario", "dbo.Usuario");
            DropForeignKey("dbo.Pagamento", "idPagamento", "dbo.Pedido");
            DropForeignKey("dbo.Produto", "Categoria_idCategoria", "dbo.Categoria");
            DropIndex("dbo.Pagamento", new[] { "idPagamento" });
            DropIndex("dbo.Pedido", new[] { "Usuario_idUsuario" });
            DropIndex("dbo.ItemPedido", new[] { "Produto_idProduto" });
            DropIndex("dbo.ItemPedido", new[] { "Pedido_idPedido" });
            DropIndex("dbo.Produto", new[] { "Categoria_idCategoria" });
            DropTable("dbo.Usuario");
            DropTable("dbo.Pagamento");
            DropTable("dbo.Pedido");
            DropTable("dbo.ItemPedido");
            DropTable("dbo.Produto");
            DropTable("dbo.Categoria");
        }
    }
}
