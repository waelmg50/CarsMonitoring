namespace CarsMonitoring.DBContext.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InstallDB : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Cars",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CardNo = c.String(),
                        ProjectName = c.String(),
                        CarNo = c.String(),
                        ExecutingCompany = c.String(),
                        TransportContractor = c.String(),
                        DriverName = c.String(),
                        PayLoad = c.Int(),
                        ContractBeginDate = c.DateTime(),
                        ContractEndDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CarActions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CarId = c.Int(),
                        CardNo = c.String(),
                        CarNo = c.String(),
                        SourceLocationId = c.Int(),
                        SourceActionDate = c.DateTime(),
                        TargetLocationId = c.Int(),
                        TargetActionDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Locations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LocationName = c.String(),
                        LocationTypeId = c.Int(nullable: false),
                        BoardIPAddress = c.String(),
                        BoardSerialPortNumber = c.Int(nullable: false),
                        SerailNumber = c.Int(nullable: false),
                        DomainName = c.String(),
                        ComminucationPassword = c.String(),
                        NoOfGates = c.Byte(nullable: false),
                        CameraIPAddress = c.String(),
                        CameraUserName = c.String(),
                        CameraPassword = c.String(),
                        CameraUrl = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Locations");
            DropTable("dbo.CarActions");
            DropTable("dbo.Cars");
        }
    }
}
