using assignment_1_EF_C_.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1_EF_C_.context
{
    internal class iti :DbContext
    {
        public iti():base()
        {
           
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server= DESKTOP-61H16NC\\SQLEXPRESS;Database =iti; Trusted_Connection=True ;Trust Server Certificate =True ;");
        }
        public DbSet<Student>Students {  get; set; }

        public DbSet<Course>Courses { get; set; }

        public DbSet<Topic>Topics { get; set; }

        public DbSet<Course_inst>course_Insts { get; set; }

        public DbSet<Stud_Course> Stud_Courses { get; set; }

        public DbSet<Departmant>departmants { get; set; }

        public DbSet<Instructor> instructors { get; set; }
    }
}
