namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCategoriesAndNewsArticles : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.NewsArticles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Content = c.String(),
                        PublishDate = c.DateTime(nullable: false),
                        CategoryId = c.Int(nullable: false),
                        SourceId = c.Int(nullable: false),
                        NewsSource_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.NewsSources", t => t.NewsSource_Id)
                .Index(t => t.CategoryId)
                .Index(t => t.NewsSource_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.NewsArticles", "NewsSource_Id", "dbo.NewsSources");
            DropForeignKey("dbo.NewsArticles", "CategoryId", "dbo.Categories");
            DropIndex("dbo.NewsArticles", new[] { "NewsSource_Id" });
            DropIndex("dbo.NewsArticles", new[] { "CategoryId" });
            DropTable("dbo.NewsArticles");
            DropTable("dbo.Categories");
        }
    }
}
