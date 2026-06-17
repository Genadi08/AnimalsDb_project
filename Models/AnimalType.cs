using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsDb.Models
{
    public class AnimalType
    {
        public int Id { get; set; }

        public string Name { get; set; }

        // 1:M
        public ICollection<Animals> Animals { get; set; }
    }
}

