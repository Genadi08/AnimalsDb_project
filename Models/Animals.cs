using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsDb.Models
{
    public class Animals
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Age { get; set; }

        // M:1
        public int AnimalTypeId { get; set; } // FK

        public AnimalType AnimalType { get; set; } 
    }
}

