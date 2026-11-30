using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB2
{
    internal class Employee
    {
        public int EmployeeNum { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public List<EmployeeCourse> CompletedCourse { get; set;} = new List<EmployeeCourse>();
        
        public void AddCourse(Course course, DateTime completionDate) 
        {
            CompletedCourse.Add(new EmployeeCourse { Course = course, CompletionDate = completionDate });
        }

        public List<EmployeeCourse> GetCourse()
        {
            return CompletedCourse;
        }

        public void Print()
        {
            Console.WriteLine($"Employee: {FirstName} {Surname} (EmployeeNum: {EmployeeNum}) ");
            Console.WriteLine("Course Completed");

            foreach (var courseCompletion in CompletedCourse) 
            {
                Console.WriteLine($"  - {courseCompletion.Course.CourseCode}: {courseCompletion.Course.Description}, " +
                    $"" + $"Completed on {courseCompletion.CompletionDate.ToShortDateString()}");
            }
        }
    }
}
