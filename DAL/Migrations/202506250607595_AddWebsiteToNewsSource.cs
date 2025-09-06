namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddWebsiteToNewsSource : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.NewsSources", "Website", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.NewsSources", "Website");
        }
    }
}
