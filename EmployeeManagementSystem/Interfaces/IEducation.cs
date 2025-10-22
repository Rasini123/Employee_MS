using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EmployeeManagementSystem.Models;
using WebApplication1.Models;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IEducation
    {
        Response GetAllEducations();

        Response AddEducationDetails(EducationModel AddEducation);
        Response PuteducationDetails(EducationModel AddEducation);
        Response DeleteeducationDetails(EducationModel AddEducation);

    }
}