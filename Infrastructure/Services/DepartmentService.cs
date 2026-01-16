using Domain.Models;
namespace Infrastructure.Services
{
    

public class Departmentservice
{
    public List<Department> departments = new();
    public List<Department> GetDepartments()
    {
        return departments;
    }
    public void AddDepartments(Department department)
    {
        departments.Add(department);
    }
    public int CountDepartments()
    {
        int con = departments.Count();
        return con;
    }
}
}