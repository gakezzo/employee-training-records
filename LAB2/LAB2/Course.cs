using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB2
{
    public class Course
    {
        public string CourseCode { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }

        public Course() { }

    public Course(string coursecode, string description, int credits)
    {
        CourseCode = coursecode;

        Description = description;

        Credits = credits;
    }
    public void Print()
        {
            Console.WriteLine("Course Code " + CourseCode);
            Console.WriteLine("Description " + Description);
            Console.WriteLine("Course Code " + Credits);
        }
    }
}
