using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class AirLine
    {
        
        public int Id { get; set; }

        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Address { get; set; }


        public ICollection<AirlinePhone> AirlinePhones { get; set; }=new HashSet<AirlinePhone>();

        public ICollection<Employee> Employees { get; set; }=new HashSet<Employee>();
        public ICollection<Transaction> Transactions { get; set; }=new HashSet<Transaction>();

        public ICollection<AirCraft> AirCrafts { get; set; }=new HashSet<AirCraft>();

    }
}
