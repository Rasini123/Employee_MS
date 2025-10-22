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
    public class DesignationController : Controller
    {
        private readonly IDesignation _Designation;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public DesignationController()
        {
            _Designation = new DADesignation(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public DesignationController(IDesignation designation)
        {
            _Designation = designation;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Employee

        [HttpGet]
        public ActionResult GetAllDesignation()
        {
            var result = _Designation.GetAllDesignation();
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult AddDesignationDetails(DesignationModel designation)
        {
            var result = _Designation.AddDesignationDetails(designation);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        [HttpPut]
        public ActionResult PutdesignationDetails(DesignationModel designation)
        {
            var result = _Designation.PutdesignationDetails(designation);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpDelete]
        public ActionResult DeletedesignationDetails(DesignationModel designation)
        {
            var result = _Designation.DeletedesignationDetails(designation);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }
    }
}