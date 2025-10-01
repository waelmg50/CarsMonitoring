namespace CarsMonitoring.DBContext.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddingImagesPahts : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CarActions", "SourceImage", c => c.String());
            AddColumn("dbo.CarActions", "TargetImage", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.CarActions", "TargetImage");
            DropColumn("dbo.CarActions", "SourceImage");
        }
    }
}
