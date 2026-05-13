using Employee_Management_API.Data;
using Employee_Management_API.DTOs;
using Employee_Management_API.Interface;
using Employee_Management_API.Models;

namespace Employee_Management_API.Services;

public class EmployeeService : IEmployeeService
{
    public List<Employee> GetAllEmployees()
    {
        return EmployeeData.Employees;
    }

    public Employee GetById(int id)
    {
        return EmployeeData.Employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee CreateEmployee(CreateEmployeeDto dto)
    {
        int newId = EmployeeData.Employees.Max(e => e.Id) + 1;

        var employee = new Employee
        {
            Id = newId,
            FullName = dto.FullName,
            Department = dto.Department,
            Salary = dto.Salary
        };

        EmployeeData.Employees.Add(employee);

        return employee;
    }

    public bool UpdateEmployee(int id, UpdateEmployeeDto request)
    {
        var employee = EmployeeData.Employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
            return false;

        employee.FullName = request.FullName;
        employee.Department = request.Department;
        employee.Salary = request.Salary;

        return true;
    }
    
    public bool Delete(int id)
    {
        var employee = EmployeeData.Employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
            return false;

        EmployeeData.Employees.Remove(employee);

        return true;
    }

    public List<Employee> GetByDepartment(string department)
    {
        return EmployeeData.Employees
            .Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Employee> GetSalaryAbove(decimal amount)
    {
        return EmployeeData.Employees
            .Where(e => e.Salary > amount)
            .ToList();
    }

    public int GetTotalEmployees()
    {
        return EmployeeData.Employees.Count;
    }
}