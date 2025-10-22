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
    public class LocationController : Controller
    {
        private readonly ILocation _Location;

        //DATest DATest = new DATest();



        // Parameterless constructor that manually creates the dependency
        public LocationController()
        {
            _Location = new DALocation(); // DAEmployee implements IEmployee
        }

        // This constructor is useful for unit testing (optional)
        public LocationController(ILocation location)
        {
            _Location = location;
        }



        /*public EmployeeController(IEmployee employee)
            {
                _Employee = employee;
            }
            */
        // GET: Department

        [HttpGet]
        public ActionResult GetAllLocations()
        {
            var result = _Location.GetAllLocations();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddLocationDetails(LocationModel location)
        {
            var result = _Location.AddLocationDetails(location);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPut]
        public ActionResult PutlocationDetails(LocationModel location)
        {
            var result = _Location.PutlocationDetails(location);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpDelete]
        public ActionResult DeletelocationDetails(LocationModel location)
        {
            var result = _Location.DeletelocationDetails(location);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // GET: Department
        public ActionResult Index()
        {
            return View();
        }
    }
}