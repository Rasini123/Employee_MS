using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EmployeeManagementSystem.Models;
using WebApplication1.Models;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IHometown
    {
        Response GetAllHometowns();

        Response AddHometownDetails(HometownModel AddHometown);
        Response PuthometownDetails(HometownModel AddHometown);

        Response DeletehometownDetails(HometownModel AddHometown);

    }
}