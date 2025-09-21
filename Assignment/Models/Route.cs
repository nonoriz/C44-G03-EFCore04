using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Route
    {
     
        public int Id { get; set; }
        public int Distance { get; set; }
       
        public string Destination { get; set; }
        
        public string Origin { get; set; }
        public string? Classification { get; set; }

        
        public ICollection<AssignedRoutes> AssignedRoutes { get; set; } = new HashSet<AssignedRoutes>();
    }
}
