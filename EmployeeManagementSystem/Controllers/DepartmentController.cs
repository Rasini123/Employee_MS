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
    public class DepartmentController : Controller
    {
        private readonly IDepartment _Department;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public DepartmentController()
        {
            _Department = new DADepartment(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public DepartmentController(IDepartment department)
        {
            _Department = department;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Department

        [HttpGet]
        public ActionResult GetAllDepartment()
        {
            var result = _Department.GetAllDepartment();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AdddepartmentDetails(DepartmentModel department)
        {
            var result = _Department.AdddepartmentDetails(department);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPut]
        public ActionResult PutdepartmentDetails(DepartmentModel department)
        {
            var result = _Department.PutdepartmentDetails(department);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpDelete]
        public ActionResult DeletedepartmentDetails(DepartmentModel department)
        {
            var result = _Department.DeletedepartmentDetails(department);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        // GET: Department
        public ActionResult Index()
        {
            return View();
        }
    }
}