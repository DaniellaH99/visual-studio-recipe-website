using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Recept.Models
{
    public class recipe
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Ingredients { get; set; }
        public int Min { get; set; }
        public int Servings { get; set; }
    }
}
