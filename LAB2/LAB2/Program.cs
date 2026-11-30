namespace LAB2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var courses = new List<Course>();
            List<Employee> employees = new List<Employee>();
            int option;
            do
            {
                Menu();
                option = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                switch (option)
                {
                    case 1:
                        SetUpData(courses, employees);
                        PrintData(courses, employees);
                        break;
                    case 2:
                        AddNewCourse(courses);
                        break;
                    case 3:
                        List<Employee> result6mth = new List<Employee>();
                        result6mth = NoRecentCompletion(employees);
                        foreach(Employee e in result6mth)
                        {
                            Console.WriteLine($"{e.FirstName} {e.Surname}");

                            Console.WriteLine(); 
                        }
                        break;
                    case 4:
                        Dictionary<Course, List<Employee>> resultEC = new Dictionary<Course, List<Employee>>();
                        resultEC = EmployeesbyCompletion(courses, employees);
                        foreach (KeyValuePair<Course, List<Employee>> KVP in resultEC)
                        {
                            Console.WriteLine($"Course Code: {KVP.Key.CourseCode} Description {KVP.Key.Description}");
                            foreach (Employee e in KVP.Value)
                            {
                                Console.WriteLine($"{e.FirstName} {e.Surname},");
                            }

                            Console.WriteLine(); Console.WriteLine();
                        }
                        break;
                    case 5:
                        List<Employee> resultAnd = new List<Employee>();
                        resultAnd = EmployeesByCompletionAndOrNo(employees, new HashSet<string> { "C101", "C103" }, "AND");
                        Console.WriteLine("Employees that have completed C101 AND C103 ");
                        foreach (Employee e in resultAnd) { e.Print(); }

                        Console.WriteLine(); Console.WriteLine();

                        break;
                    case 6:
                        List<Employee> resultOr = new List<Employee>();
                        resultOr = EmployeesByCompletionAndOrNo(employees, new HashSet<string> { "C101", "C103" }, "OR");
                        Console.WriteLine("Employees that have completed C101 OR C103 ");
                        foreach (Employee e in resultOr) { e.Print(); }

                        Console.WriteLine(); Console.WriteLine();

                        break;
                    case 7:
                        List<Employee> resultNot = new List<Employee>();
                        resultNot = EmployeesByCompletionAndOrNo(employees, new HashSet<string> { "C106" }, "NOT");
                        Console.WriteLine("Employees that have not completed C106 ");
                        foreach (Employee e in resultNot) { e.Print(); }

                        Console.WriteLine(); Console.WriteLine();

                        break;
                    case 8:
                        SkillBreakdownReport(courses, employees);
                        break;
                    case 9:
                        Console.WriteLine("Exiting system...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number from 1 to 9.\n");
                        break;
                }
            }
            while (option != 9);
        }

        static void Menu()
        {
            Console.WriteLine("1: Display All employees records and courses");
            Console.WriteLine("2: Add a new course");
            Console.WriteLine("3: No Recent ");
            Console.WriteLine("4: List Employees by course completion ");
            Console.WriteLine("5: Search by course completed (AND)");
            Console.WriteLine("6: Search by course completed (OR)");
            Console.WriteLine("7: Search by course completed (NOT)");
            Console.WriteLine("8: Skills breakdown report");
            Console.WriteLine("9: Exit");
            Console.WriteLine("Enter Option:");
        }
        private static void SetUpData(List<Course> courses, List<Employee> employees)
        {
            courses.Add(new Course("C101", "Project Management", 3));
            courses.Add(new Course { CourseCode = "C102", Description = "Advanced C# Programming", Credits = 4 });
            courses.Add(new Course { CourseCode = "C103", Description = "Data Structures", Credits = 3 });
            courses.Add(new Course { CourseCode = "C104", Description = "Web Development", Credits = 4 });
            courses.Add(new Course { CourseCode = "C105", Description = "Database Design", Credits = 3 });
            courses.Add(new Course { CourseCode = "C106", Description = "Software Testing", Credits = 3 });

            // Create Employees and their Course Completions

            employees.Add(new Employee { EmployeeNum = 1001, FirstName = "Alice", Surname = "Johnson" });
            employees.Add(new Employee { EmployeeNum = 1002, FirstName = "Bob", Surname = "Smith" });
            employees.Add(new Employee { EmployeeNum = 1003, FirstName = "Carol", Surname = "White" });
            employees.Add(new Employee { EmployeeNum = 1004, FirstName = "David", Surname = "Green" });
            employees.Add(new Employee { EmployeeNum = 1005, FirstName = "Eve", Surname = "Black" });
            employees.Add(new Employee { EmployeeNum = 1006, FirstName = "Frank", Surname = "Brown" });
            employees.Add(new Employee { EmployeeNum = 1007, FirstName = "Grace", Surname = "Taylor" });
            employees.Add(new Employee { EmployeeNum = 1008, FirstName = "Henry", Surname = "Wilson" });
            employees.Add(new Employee { EmployeeNum = 1009, FirstName = "Irene", Surname = "Martinez" });
            employees.Add(new Employee { EmployeeNum = 1010, FirstName = "Jack", Surname = "Anderson" });


            // Assign courses to employees with completion dates
            employees[0].AddCourse(courses[0], new DateTime(2026, 1, 15));
            employees[0].AddCourse(courses[2], new DateTime(2026, 6, 10));

            employees[1].AddCourse(courses[1], new DateTime(2026, 5, 20));
            employees[1].AddCourse(courses[3], new DateTime(2026, 2, 5));
            employees[1].AddCourse(courses[5], new DateTime(2026, 7, 20));

            employees[2].AddCourse(courses[4], new DateTime(2025, 6, 18));
            employees[2].AddCourse(courses[2], new DateTime(2026, 11, 13));

            employees[3].AddCourse(courses[0], new DateTime(2025, 12, 15));
            employees[3].AddCourse(courses[5], new DateTime(2026, 5, 10));

            employees[4].AddCourse(courses[3], new DateTime(2026, 6, 12));

            employees[5].AddCourse(courses[4], new DateTime(2026, 3, 25));
            employees[5].AddCourse(courses[5], new DateTime(2026, 7, 5));

            employees[6].AddCourse(courses[0], new DateTime(2025, 11, 20));
            employees[6].AddCourse(courses[1], new DateTime(2026, 6, 25));

            employees[7].AddCourse(courses[2], new DateTime(2025, 12, 30));
            employees[7].AddCourse(courses[3], new DateTime(2026, 4, 5));

            employees[8].AddCourse(courses[4], new DateTime(2026, 5, 25));

            employees[9].AddCourse(courses[5], new DateTime(2026, 1, 18));
            employees[9].AddCourse(courses[1], new DateTime(2026, 7, 2));

        }
        private static void PrintData(List<Course> courses, List<Employee> employees)
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine("--------------------------------------------------------------------");
                employee.Print();
                Console.WriteLine("--------------------------------------------------------------------");
            }
        }
        static void AddNewCourse(List<Course> courses)
        {
            Console.WriteLine("Add New Course\n");

            Console.WriteLine("Enter Course code: ");
            string code = Console.ReadLine();
            Console.WriteLine("Enter Course description: ");
            string description = Console.ReadLine();
            Console.WriteLine("Enter Course credits: ");
            int credits = Convert.ToInt32(Console.ReadLine());
            courses.Add(new Course(code, description, credits));
            Console.WriteLine("\nCourse was added succesfully");
        }

        static List<Employee> NoRecentCompletion(List<Employee> employees)
        {
            List<Employee> result6mth = new List<Employee>();

            DateTime TodaysDate = new DateTime(2026, 11, 02);

            foreach (Employee e in employees)
            {
                HashSet<DateTime> RecentCourseCode = new HashSet<DateTime>();
                foreach (var completion in e.CompletedCourse)
                {
                    if(completion.CompletionDate >= TodaysDate.AddMonths(-6))
                    {
                        RecentCourseCode.Add(completion.CompletionDate);
                    }
                }

                if(RecentCourseCode.Count == 0)
                {
                    result6mth.Add(e);
                }
            }
            return result6mth;
        }

        static Dictionary<Course, List<Employee>> EmployeesbyCompletion(List<Course> courses, List<Employee> employees)
        {
            Dictionary<Course, List<Employee>> result = new Dictionary<Course, List<Employee>>();

            foreach (var c in courses)
            {
                result[c] = new List<Employee>();
            }

            foreach (var employee in employees)
            {
                foreach (var completion in employee.CompletedCourse)
                {
                    if (result.ContainsKey(completion.Course))
                    {
                        result[completion.Course].Add(employee);
                    }
                }
            }
            return result;
        }
        static List<Employee> EmployeesByCompletionAndOrNo(List<Employee> employees, HashSet<string> requiredCourseSet, string operation)
        {
            List<Employee> result = new List<Employee>();
            foreach (var employee in employees)
            {
                HashSet<string> employeeCourseCodes = new HashSet<string>();
                List<EmployeeCourse> employeeCC = employee.CompletedCourse;

                foreach (EmployeeCourse course in employeeCC)
                {
                    employeeCourseCodes.Add(course.Course.CourseCode);
                }

                if (operation.Equals("AND"))
                {
                    if (employeeCourseCodes.IsSupersetOf(requiredCourseSet))
                    {
                        result.Add(employee);
                    }
                }
                else if (operation.Equals("OR"))
                {
                    employeeCourseCodes.IntersectWith(requiredCourseSet);
                    if (employeeCourseCodes.Count > 0)
                    {
                        result.Add(employee);
                    }
                }
                else if (operation.Equals("NOT"))
                {
                    employeeCourseCodes.IntersectWith(requiredCourseSet);
                    if (employeeCourseCodes.Count == 0)
                    {
                        result.Add(employee);
                    }
                }  
            }
            return result;
        }

        static void SkillBreakdownReport(List<Course> courses, List<Employee> employees)
        {
            Dictionary<string, List<int>> resultR = new Dictionary<string, List<int>>();

            foreach (Course c in courses)
            {
                resultR.Add(c.CourseCode, new List<int>());
            }

            foreach(Employee e in employees)
            {
                foreach(EmployeeCourse empC in e.CompletedCourse  )
                {
                    resultR[empC.Course.CourseCode].Add(e.EmployeeNum);
                }
            }

            foreach(KeyValuePair<string, List<int>> kvp in resultR)
            {
                string key = kvp.Key;
                int numOfEmployees = kvp.Value.Count;
                double perOfEmp = (double)kvp.Value.Count/employees.Count * 100;
                Console.WriteLine($"Course {key} number of employees {numOfEmployees} percent {perOfEmp}%");
            }
        }
    }
}


