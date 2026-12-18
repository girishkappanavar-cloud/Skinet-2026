// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
using Core.Entities;
using Infrastructure.Config;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class StoreContext(DbContextOptions options) : DbContext(options)
  {

      // public StoreContext(DbContextOptions options) : base(options)
      // { this is contructor 
         
      // }
        public DbSet<Product> Products { get; set; }   // Products is used as table name
    // public DbSet<Address> Addresses { get; set; }
    // public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
    // public DbSet<Order> Orders { get; set; }
    // public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly);
    }
  }
}



