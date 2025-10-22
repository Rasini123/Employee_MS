using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EmployeeManagementSystem.Models;
using WebApplication1.Models;

namespace EmployeeManagementSystem.Interfaces
{
    public interface ILocation
    {
        Response GetAllLocations();

        Response AddLocationDetails(LocationModel AddLocation);
        Response PutlocationDetails(LocationModel AddLocation);
        Response DeletelocationDetails(LocationModel AddLocation);

    }
}