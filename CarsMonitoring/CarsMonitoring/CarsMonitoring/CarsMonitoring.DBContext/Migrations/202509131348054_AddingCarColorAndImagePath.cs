namespace CarsMonitoring.DBContext.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddingCarColorAndImagePath : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Cars", "CarColor", c => c.String());
            AddColumn("dbo.Cars", "CarImage", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Cars", "CarImage");
            DropColumn("dbo.Cars", "CarColor");
        }
    }
}
