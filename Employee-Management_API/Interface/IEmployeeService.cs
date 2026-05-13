using Employee_Management_API.DTOs;
using Employee_Management_API.Models;

namespace Employee_Management_API.Interface;

public interface IEmployeeService
{
    List<Employee> GetAllEmployees();

    Employee? GetById(int id);

    Employee CreateEmployee(CreateEmployeeDto dto);

    bool UpdateEmployee(int id, UpdateEmployeeDto request);

    bool Delete(int id);

    List<Employee> GetByDepartment(string department);
    List<Employee> GetSalaryAbove(decimal amount);
    int GetTotalEmployees();
}