using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1_EF_C_.Model
{
    internal class Departmant
    {
        [Key]
        public int id{ get; set;} 
        public string? name {  get; set;}
        public int  inst_id { get; set;}

        public string? HiringDate { get; set; }

    }
}
