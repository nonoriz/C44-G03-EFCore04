using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class AirCraft
    {
        public int Id { get; set; }
        public int Capacity { get; set; }
        public string Model { get; set; }
        public string ?Maj_pilot { get; set; }
        public string ?Assistant { get; set; }
        public string ?Host1 { get; set; }
        public string ?Host2 { get; set; }

        public int AirLineId { get; set; }
        public AirLine AirLine { get; set; } = null!;

        
        public ICollection<AssignedRoutes> AssignedRoutes { get; set; } = new HashSet<AssignedRoutes>();

    }
}
