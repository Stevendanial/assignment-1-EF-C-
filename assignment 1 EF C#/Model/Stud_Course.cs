using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1_EF_C_.Model
{
    internal class Stud_Course
    {
        [Key]
        public int stud_ID {  get; set; }

        public int Course_ID { get; set; }

        public int Grade {  get; set; }




    }
}
