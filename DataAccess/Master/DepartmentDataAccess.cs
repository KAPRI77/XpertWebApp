using XPertWebApp.Models;

namespace XPertWebApp.DataAccess;

public class DepartmentDataAccess
{
    private static List<Department> allDepartments = new List<Department>();
    public static IEnumerable<Department> AllDepartments
    {
        get { return allDepartments; }
    }
    public static void Create(Department department)
    {
        allDepartments.Add(department);
    }
}
