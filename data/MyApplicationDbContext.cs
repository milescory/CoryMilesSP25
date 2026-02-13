using CoryMilesSP25.data.entities;
using Microsoft.EntityFrameworkCore;

namespace CoryMilesSP25.data
{


    public class MyApplicationDbContext : DbContext
    {
        public MyApplicationDbContext(DbContextOptions<MyApplicationDbContext> options) : base(options)
        {

        }

        //every table created in the database needs a C# class to mimic, you need a Dbset command to connect the 2 together

        public DbSet<Product> Product {  get; set; }

        public DbSet<ClothingColor> ClothingColor { get; set; }

        public DbSet<ClothingSize> ClothingSize { get; set; }

        public DbSet<ClothingType> ClothingType { get; set; }

        public DbSet<viewProduct> viewProduct { get; set; }
    }
}
