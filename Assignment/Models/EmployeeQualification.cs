using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class EmployeeQualification
    {
        public int Id { get; set; }
        public string Qualification { get; set; }

        public int EmployeeId { get; set; }

        [InverseProperty(nameof(Employee.Qualifications))]
        public Employee Employee { get; set; }
    }
}
