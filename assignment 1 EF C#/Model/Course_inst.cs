using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1_EF_C_.Model
{
    internal class Course_inst
    {
        [Key]
        public int inst_id {  get; set; }

        public int Course_id { get; set; }

        public string? evaluate { get; set; }


    }
}
