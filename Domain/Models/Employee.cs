namespace Domain.Models;

public class Employee
{
    public  string FirstName{get;set;}=string.Empty;
    public  string LastName{get;set;}=string.Empty;
public DateTime BirthDate{get;set;}
public decimal Salary{get;set;}
public Department Department{get;set;}
}