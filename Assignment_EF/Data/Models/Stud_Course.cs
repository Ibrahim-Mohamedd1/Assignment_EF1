using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EF.Data.Models
{
    internal class Stud_Course
    {
        public int Stud_ID { get; set; }
        public int Course_ID { get; set; }
        public decimal Grade { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
