using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class AirlinePhone
    {
        public int AirlinePhoneId { get; set; }
        public string PhoneNumber { get; set; }

        public int AirlineId { get; set; }


        [InverseProperty(nameof(AirLine.AirlinePhones))]
        public AirLine Airline { get; set; }
    }
}
