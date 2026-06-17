using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsDb.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext() : base("AnimalsDb")
        {

        }

        public DbSet<Animals> Animals { get; set; }

        public DbSet<AnimalType> AnimalTypes { get; set; }
    }
}
