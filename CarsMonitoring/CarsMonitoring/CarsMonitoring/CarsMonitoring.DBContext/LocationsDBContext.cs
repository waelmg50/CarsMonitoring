using Locations.Models;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Runtime.Remoting.Contexts;

namespace Locations.DBContext
{
    public class LocationsDBContext : DbContext
    {

        #region Models

        public DbSet<Car> Cars { get; set; }
        public DbSet<CarAction> CarsActions { get; set; }
        public DbSet<Location> Locations { get; set; }

        #endregion

        #region Constructor

        public LocationsDBContext() : base(System.Configuration.ConfigurationManager.ConnectionStrings["DBConnectoin"].ConnectionString)
        {
            //_connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DBConnectoin"].ConnectionString;// "Data Source=.;Initial Catalog=Locations;Integrated Security=True;Encrypt=False;";
        }
        //public LocationsDBContext(DbContextOptions<LocationsDBContext> options, string connectionString) : base(options)
        //{
        //    _connectionString = connectionString;
        //}

        #endregion

        //#region Overrided Methods

        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //}
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    if (!optionsBuilder.IsConfigured)
        //        optionsBuilder.UseSqlServer(_connectionString);
        //}

        //#endregion

    }
}
