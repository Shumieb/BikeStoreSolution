using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BikeStore.Models;

namespace BikeStore.Data
{
    public class BikeStoreContext : DbContext
    {
        public BikeStoreContext (DbContextOptions<BikeStoreContext> options)
            : base(options)
        {
        }

        public DbSet<BikeStore.Models.Bike> Bike { get; set; } = default!;
    }
}
