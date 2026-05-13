using Employee_Management_API.DTOs;
using Employee_Management_API.Interface;
using Employee_Management_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
    {
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService employeeservice)
    {
        _service = employeeservice;
    }

    [HttpGet ("Get-All-Employees")]
    public IActionResult GetAllEmployees()
    {
        var employees = _service.GetAllEmployees();
        return Ok(employees);
    }

    [HttpGet("Get-By-Id: {id}")]
    public IActionResult GetById(int id)
    {
        var employee = _service.GetById(id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost ("Create-Employee")]
    public IActionResult CreateEmployee(CreateEmployeeDto dto)
    {
        var employee = _service.CreateEmployee(dto);
        return Ok(employee);
    }

    [HttpPut("Update-Employee: {id}")]
    public IActionResult Update(int id, UpdateEmployeeDto request)
    {
        var updated = _service.UpdateEmployee(id, request);

        if (!updated)
            return NotFound();

        return Ok("Employee updated successfully");
    }

    [HttpDelete("Delete-Employee: {id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);

        if (!deleted)
            return NotFound();

        return Ok("Employee deleted successfully");
    }

    [HttpGet("Get-By -Department: {department}")]
    public IActionResult GetByDepartment(string department)
    {
        return Ok(_service.GetByDepartment(department));
    }

    [HttpGet("salary/{amount}")]
    public IActionResult GetSalaryAbove(decimal amount)
    {
        return Ok(_service.GetSalaryAbove(amount));
    }

    [HttpGet("count")]
    public IActionResult GetTotalEmployees()
    {
        return Ok(_service.GetTotalEmployees());
    }

}