using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1_EF_C_.Model
{
    internal class Instructor
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public int  Bouns { get; set; }

        public int salary{ get; set; }

        public string Address { get; set; }

        public DateTime HoursRate { get; set; }

        public int dept_id { get; set; }
    }
}
