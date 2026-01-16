namespace Infrastructure.Services.emp;
using Domain.Models;
public  class EmployeeService{
public List<Employee>employees=new ();
public List<Employee> GetEmployees()
    {
        return employees;
    }
    public void AddEmployees(Employee employee)
    {
      employees.Add(employee);
    }
    public int CountEmployees()
    {
        return employees.Count();
    }
}