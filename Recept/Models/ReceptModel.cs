using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Recept.Models
{
    public class ReceptModel : DbContext
    {
        public ReceptModel()
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=recept.db");
        }
        public DbSet<recipe> Recipes { get; set; }
    }
}
