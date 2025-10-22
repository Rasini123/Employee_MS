using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EmployeeManagementSystem.DataAccess;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
            private readonly IEmployee _Employee;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public EmployeeController()
        {
            _Employee = new DAEmployee(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public EmployeeController(IEmployee employee)
        {
            _Employee = employee;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Employee

        [HttpGet]
            public ActionResult GetAllEmployees()
            {
                var result = _Employee.GetAllEmployees();
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        [HttpPost]
            public ActionResult AddemployeeDetails(EmployeeModel employee)
            {
            var result = _Employee.AddemployeeDetails(employee);
            return Json(result, JsonRequestBehavior.AllowGet);
            }


        [HttpPut]
        public ActionResult PutemployeeDetails(EmployeeModel employee)
        {
            var result = _Employee.PutemployeeDetails(employee);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpDelete]
        public ActionResult DeleteemployeeDetails(EmployeeModel employee)
        {
            var result = _Employee.DeleteemployeeDetails(employee);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }
    }
}