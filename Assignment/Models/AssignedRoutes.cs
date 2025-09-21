using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class AssignedRoutes
    {
        public int Num_og_passengers { get; set; }
        public decimal  Price { get; set; }

        public DateTime Arrival { get; set; }

        public DateTime Deprature { get; set; }

        public int Duration { get; set; }

        public int AirCraftId { get; set; }
        public AirCraft AirCraft { get; set; }=null!;

        public int RouteId { get; set; }
        
        public Route Route { get; set; }=null!;


    }
}
