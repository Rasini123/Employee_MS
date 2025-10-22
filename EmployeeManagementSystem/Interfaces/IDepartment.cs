using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EmployeeManagementSystem.Models;
using WebApplication1.Models;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IDepartment
    {
        Response GetAllDepartment();

        Response AdddepartmentDetails(DepartmentModel AddDepartment);
        Response PutdepartmentDetails(DepartmentModel AddDepartment);

        Response DeletedepartmentDetails(DepartmentModel AddDepartment);
    }
}