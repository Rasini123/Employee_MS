using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeManagementSystem.Models
{
    public class EmployeeModel
    {
        public string E_service_no { get; set; }
        public string E_fname { get; set; }
        public string E_lname { get; set; }
        public string E_nic { get; set; }
        public string E_gender { get; set; }
        public string E_ai_status { get; set; }
        public string E_dob { get; set; } 
        public string E_phone_no { get; set; }
        public string E_address_line1 { get; set; }
        public string E_address_line2 { get; set; }
        public string E_address_line3 { get; set; }
        public string E_designation_id { get; set; }
        public string E_education_id { get; set; }
        public string E_location_id { get; set; }
        public string E_hometown_id { get; set; }
        public string E_division_id { get; set; }
        public string E_department_id { get; set; }

        //public EmployeeModel() { }

    }
}