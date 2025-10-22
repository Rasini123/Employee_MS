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
    public class DivisionController : Controller
    {
        private readonly IDivision _Division;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public DivisionController()
        {
            _Division = new DADivision(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public DivisionController(IDivision division)
        {
            _Division = division;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Employee

        [HttpGet]
        public ActionResult GetAllDivision()
        {
            var result = _Division.GetAllDivision();
            return Json(result, JsonRequestBehavior.AllowGet);
        }




        [HttpPost]
        public ActionResult AddDivisionDetails(DivisionModel division)
        {
            var result = _Division.AddDivisionDetails(division);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPut]
        public ActionResult PutdivisionDetails(DivisionModel division)
        {
            var result = _Division.PutdivisionDetails(division);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpDelete]
        public ActionResult DeletedivisionDetails(DivisionModel division)
        {
            var result = _Division.DeletedivisionDetails(division);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }
    }
}