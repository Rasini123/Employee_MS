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
    public class EducationController : Controller
    {
        private readonly IEducation _Education;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public EducationController()
        {
            _Education = new DAEducation(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public EducationController(IEducation education)
        {
            _Education = education;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Employee

        [HttpGet]
        public ActionResult GetAllEducations()
        {
            var result = _Education.GetAllEducations();
            return Json(result, JsonRequestBehavior.AllowGet);
        }




        [HttpPost]
        public ActionResult AddEducationDetails(EducationModel education)
        {
            var result = _Education.AddEducationDetails(education);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        [HttpPut]
        public ActionResult PuteducationDetails(EducationModel education)
        {
            var result = _Education.PuteducationDetails(education);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpDelete]
        public ActionResult DeleteeducationDetails(EducationModel education)
        {
            var result = _Education.DeleteeducationDetails(education);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }
    }
}