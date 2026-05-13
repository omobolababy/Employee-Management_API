using Employee_Management_API.Models;

namespace Employee_Management_API.Data;

public class EmployeeData
{
      public static List<Employee> Employees = new()
        {
            new Employee { Id = 1, FullName = "Amina Yusuf", Department = "HR", Salary = 120000 },
            new Employee { Id = 2, FullName = "David James", Department = "IT", Salary = 200000 },
            new Employee { Id = 3, FullName = "Tolu Ade", Department = "Finance", Salary = 180000 },
            new Employee { Id = 4, FullName = "Mary Bello", Department = "IT", Salary = 220000 },
            new Employee { Id = 5, FullName = "John Peter", Department = "HR", Salary = 140000 },
            new Employee { Id = 6, FullName = "Kemi Lawal", Department = "Finance", Salary = 170000 },
            new Employee { Id = 7, FullName = "Bola Ahmed", Department = "Marketing", Salary = 150000 },
            new Employee { Id = 8, FullName = "Sarah Obi", Department = "IT", Salary = 250000 },
            new Employee { Id = 9, FullName = "Emeka Paul", Department = "Marketing", Salary = 160000 },
            new Employee { Id = 10, FullName = "Grace Ali", Department = "HR", Salary = 135000 },
            new Employee { Id = 11, FullName = "Victor Dan", Department = "Finance", Salary = 190000 },
            new Employee { Id = 12, FullName = "Ifeoma John", Department = "IT", Salary = 230000 },
            new Employee { Id = 13, FullName = "Abdul Kareem", Department = "Marketing", Salary = 155000 },
            new Employee { Id = 14, FullName = "Hauwa Musa", Department = "HR", Salary = 145000 },
            new Employee { Id = 15, FullName = "Chinedu Eze", Department = "Finance", Salary = 175000 },
            new Employee { Id = 16, FullName = "Tina Cole", Department = "IT", Salary = 260000 },
            new Employee { Id = 17, FullName = "Samuel Ayo", Department = "Marketing", Salary = 165000 },
            new Employee { Id = 18, FullName = "Rita George", Department = "HR", Salary = 150000 },
            new Employee { Id = 19, FullName = "Femi Law", Department = "Finance", Salary = 185000 },
            new Employee { Id = 20, FullName = "Blessing Tom", Department = "IT", Salary = 240000 }
        };
}