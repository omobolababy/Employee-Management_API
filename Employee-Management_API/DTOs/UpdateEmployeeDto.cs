namespace Employee_Management_API.DTOs;

public class UpdateEmployeeDto
{
    public string FullName { get; set; }
    public string Department { get; set; } 
    public decimal Salary { get; set; }
}