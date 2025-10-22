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
    public class HometownController : Controller
    {
        private readonly IHometown _Hometown;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public HometownController()
        {
            _Hometown = new DAHometown(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public HometownController(IHometown hometown)
        {
            _Hometown = hometown;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Department

        [HttpGet]
        public ActionResult GetAllHometowns()
        {
            var result = _Hometown.GetAllHometowns();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddHometownDetails(HometownModel hometown)
        {
            var result = _Hometown.AddHometownDetails(hometown);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPut]
        public ActionResult PuthometownDetails(HometownModel hometown)
        {
            var result = _Hometown.PuthometownDetails(hometown);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        [HttpDelete]
        public ActionResult DeletehometownDetails(HometownModel hometown)
        {
            var result = _Hometown.DeletehometownDetails(hometown);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // GET: Department
        public ActionResult Index()
        {
            return View();
        }
    }
}