namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSourceIdFromNewsArticles : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.NewsArticles", "SourceId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.NewsArticles", "SourceId", c => c.Int(nullable: false));
        }
    }
}
