using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EmployeeManagementSystem.Models;
using WebApplication1.Models;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IDesignation
    {
        Response GetAllDesignation();

        Response AddDesignationDetails(DesignationModel AddDesignation);
        Response PutdesignationDetails(DesignationModel AddDesignationt);
        Response DeletedesignationDetails(DesignationModel AddDesignationt);
    }

}