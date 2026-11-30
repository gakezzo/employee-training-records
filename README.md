# employee-training-records
A C# console application that tracks which training courses employees have completed. It lets you search and report on the data using `List`, `Dictionary` and `HashSet` collections.

Built in Visual Studio as a lab project for the Object-Oriented Theory and Programming module at Technological University of the Shannon.

## Features

| Option | What it does |
|--------|--------------|
| 1 | Loads the sample data and displays all employees with their completed courses |
| 2 | Adds a new course (code, description, credits) |
| 3 | Lists employees who have not completed any course in the last 6 months |
| 4 | Lists employees grouped by course |
| 5 | Finds employees who completed C101 **AND** C103 |
| 6 | Finds employees who completed C101 **OR** C103 |
| 7 | Finds employees who have **NOT** completed C106 |
| 8 | Skills breakdown report: number and percentage of employees who completed each course |
| 9 | Exits the program |

## Project structure

- `Program.cs` – menu and the search and report logic
- `Employee.cs` – employee details and their list of completed courses
- `Course.cs` – course code, description and credits
- `EmployeeCourse.cs` – links an employee to a course with the completion date

## Concepts used

- Classes and properties, with constructors and object initialisers
- `List<T>` to store courses, employees and completions
- `Dictionary<Course, List<Employee>>` to group employees by course
- `HashSet<string>` with `IsSupersetOf` and `IntersectWith` for the AND, OR and NOT searches
- `DateTime` calculations for the "no recent completion" search

## How to run

1. Install [Visual Studio](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload.
2. Clone this repository or download it as a ZIP.
3. Open the `.sln` file in Visual Studio.
4. Press **F5** (or click **Start**) to run.
5. **Choose option 1 first.** The sample data is only loaded when you select it, so the other options need it.

## Sample data

The program includes 6 courses (C101 to C106, such as Project Management, Data Structures and Software Testing) and 10 employees with completion dates between 2025 and 2026.

Example: with the sample data, option 7 (not completed C106) returns Alice Johnson, Carol White, Eve Black, Grace Taylor, Henry Wilson and Irene Martinez.

## Notes

- For option 3, the "today" date is fixed in the code (2 November 2026) so the results stay the same on every run. With the sample data, only Henry Wilson has no completion in the previous 6 months.
- The AND, OR and NOT searches use fixed course codes (C101, C103 and C106) to demonstrate the logic.

## Possible improvements

- Validate menu input so that non-numeric entries don't crash the program
- Use the real current date in option 3
- Let the user choose the course codes for the AND, OR and NOT searches

## Author

Ihor Husev, Software Development student, Technological University of the Shannon
