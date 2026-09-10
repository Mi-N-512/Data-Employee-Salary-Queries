using System;
using System.Collections.Generic;
using System.Linq;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
}

class Program
{
    static void Main()
    {
        //list of Employee objects with sample data.

        var employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Alice", Age = 30, Department = "HR", Salary = 50000m },
            new Employee { Id = 2, Name = "Bob", Age = 25, Department = "IT", Salary = 60000m },
            new Employee { Id = 3, Name = "Charlie", Age = 35, Department = "IT", Salary = 70000m },
            new Employee { Id = 4, Name = "Diana", Age = 28, Department = "Finance", Salary = 75000m },
            new Employee { Id = 5, Name = "Eve", Age = 40, Department = "HR", Salary = 75000m },
        };
        //all employees in the "IT" department
        var itEmployees = from employee in employees
                          where employee.Department == "IT"
                          select employee;

        Console.WriteLine("IT Department Employees:");
        foreach (var emp in itEmployees)
        {
            Console.WriteLine($"{emp.Name} - ${emp.Salary}");
        }
        //employees who earn more than $55,000, and project their names and salaries.
        var highEarners = from employee in employees
                          where employee.Salary>55000
                          select employee;

        Console.WriteLine("\nHigh Earners:");
        foreach (var emp in highEarners)
        {
            Console.WriteLine($"{emp.Name} - ${emp.Salary}");
        }

        //Order employees by salary in descending order.

        var sortedBySalary = employees.OrderByDescending(e => e.Salary);

        Console.WriteLine("\nEmployees Sorted by Salary:");
        foreach (var emp in sortedBySalary)
        {
            Console.WriteLine($"{emp.Name} - ${emp.Salary}");
        }
        //Group employees by their department and count the number of employees in each department.
        var departmentGroups = from employee in employees
                               group employee by employee.Department into deptGroup
                               select new
                               {
                                   Department = deptGroup.Key,
                                   Count = deptGroup.Count()
                               };

        Console.WriteLine("\nEmployee Count by Department:");
        foreach (var group in departmentGroups)
        {
            Console.WriteLine($"{group.Department}: {group.Count} employees");
        }
        //Find the average salary of employees in the "HR" department.

        var averageSalaryHr = employees.Where(e => e.Department == "HR")
                                       .Average(e => e.Salary);

        Console.WriteLine($"\nAverage Salary in HR Department: ${averageSalaryHr}");

        //Check if there is any employee older than 35.

        bool hasOlderThan35 = employees.Any(e => e.Age > 35);

        Console.WriteLine($"\nIs there any employee older than 35? {hasOlderThan35}");

        //Find the employee with the highest salary.
        var highestPaidEmployee = employees.OrderByDescending(e => e.Salary).FirstOrDefault();

        if (highestPaidEmployee != null)
        {
            Console.WriteLine($"\nHighest Paid Employee: {highestPaidEmployee.Name} - ${highestPaidEmployee.Salary}");
        }
    }
}

