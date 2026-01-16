using Domain.Models;
using Infrastructure.Services;
var departmentService = new DepartmentService();
var employeeService = new EmployeeService();

var pro = new Department
{
 Name = "Program",
 Description = "Program"
};

departmentService.AddDepartments(pro);

var emp = new Employee
{
 Firstname = "Miran",
 Lastname = "Saidov",
 BirthDate = new DateTime(2008, 13, 10),
 Salary = 1500,
 Department = pro
};

employeeService.AddEmployees(emp);

Console.WriteLine($"Employees count: {employeeService.CountEmployees()}");
Console.WriteLine($"Departments count: {departmentService.CountDepartments()}");
