////using biZTrack.Static;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Linq;
//using System.Web;
//using WebApplication1.Database_Layer;
//using EmployeeManagementSystem.Interfaces;
//using EmployeeManagementSystem.Models;
//using WebApplication1.Models;

//namespace EmployeeManagementSystem.DataAccess
//{
//    public class DAEmployee : IEmployee
//    {
//        public Response EmpDetails(EmployeeModel AddEmployees)
//        {

//            Response res = new Response();

//            List<EmployeeModel> EmpList = new List<EmployeeModel>();

//            try
//            {
//                string Query = "INSERT INTO employee " +
//                                    "(service_no, " +
//                                    "fname, " +
//                                    "lname, " +
//                                    "nic, " +
//                                    "gender, " +
//                                    "ai_status, " +
//                                    "dob, " +
//                                    "phone_no, " +
//                                    "address_line1, " +
//                                    "address_line2, " +
//                                    "address_line3, " +
//                                    "designation_id, " +
//                                    "education_id, " +
//                                    "location_id, " +
//                                    "hometown_id, " +
//                                    "division_id, " +
//                                    "department_id) " +
//                       "VALUES('" + AddEmployees.E_service_no + "', " +
//                              "'" + AddEmployees.E_fname + "', " +
//                              "'" + AddEmployees.E_lname + "'," +
//                              "'" + AddEmployees.E_nic + "'," +
//                              "'" + AddEmployees.E_gender + "'," +
//                              "'" + AddEmployees.E_ai_status + "'," +
//                              "'" + AddEmployees.E_dob + "'," +
//                              "'" + AddEmployees.E_phone_no + "'," +
//                              "'" + AddEmployees.E_address_line1 + "'," +
//                              "'" + AddEmployees.E_address_line2 + "'," +
//                              "'" + AddEmployees.E_address_line3 + "'," +
//                              "'" + AddEmployees.E_designation_id + "'," +
//                              "'" + AddEmployees.E_education_id + "'," +
//                              "'" + AddEmployees.E_location_id + "'," +
//                              "'" + AddEmployees.E_hometown_id + "'," +
//                              "'" + AddEmployees.E_division_id + "'," +
//                              "'" + AddEmployees.E_department_id + "')";
//                using (var dbConnect = new DBconnect())
//                {
//                    if (dbConnect.AddEditDel(Query))
//                    {
//                        res.StatusCode = 200;
//                        res.Result = "Success!!";
//                        res.ResultSet = EmpList;
//                    }
//                }
//            }
//            catch (Exception)
//            {
//                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
//                res.StatusCode = 500;
//                res.Result = "Failed!!";
//            }
//            return res;
//        }

//        //GetAll
//        public Response GetAllEmployees()
//        {
//            Response res = new Response();

//            List<EmployeeModel> EmpList = new List<EmployeeModel>();

//            string Query = "SELECT " +
//                                    "service_no, " +
//                                    "fname," +
//                                    "lname, " +
//                                    "nic, " +
//                                    "gender, " +
//                                    "ai_status, " +
//                                    "dob, " +
//                                    "phone_no, " +
//                                    "address_line1, " +
//                                    "address_line2, " +
//                                    "address_line3, " +
//                                    "designation_id, " +
//                                    "education_id, " +
//                                    "location_id, " +
//                                    "hometown_id, " +
//                                    "division_id, " +
//                                    "department_id " +
//                                "FROM " +
//                                    "employee ";

//            //string Query = "SELECT * FROM employee";
//            using (var DBconnect = new DBconnect())
//            {
//                using (SqlDataReader reader = DBconnect.ReadTable(Query))
//                {
//                    while (reader.Read())
//                    {

//                        EmployeeModel Emp = new EmployeeModel();

//                        Emp.E_service_no = reader["service_no"].ToString();
//                        Emp.E_fname = reader["fname"].ToString();
//                        Emp.E_lname = reader["lname"].ToString();
//                        Emp.E_nic = reader["nic"].ToString();
//                        Emp.E_gender = reader["gender"].ToString();
//                        Emp.E_ai_status = reader["ai_status"].ToString();
//                        Emp.E_dob = reader["dob"].ToString();
//                        Emp.E_phone_no = reader["phone_no"].ToString();
//                        Emp.E_address_line1 = reader["address_line1"].ToString();
//                        Emp.E_address_line2 = reader["address_line2"].ToString();
//                        Emp.E_address_line3 = reader["address_line3"].ToString();
//                        Emp.E_designation_id = reader["designation_id"].ToString();
//                        Emp.E_education_id = reader["education_id"].ToString();
//                        Emp.E_location_id = reader["location_id"].ToString();
//                        Emp.E_hometown_id = reader["hometown_id"].ToString();
//                        Emp.E_division_id = reader["division_id"].ToString();
//                        Emp.E_department_id = reader["department_id"].ToString();

//                        EmpList.Add(Emp);
//                    }
//                }
//            }
//            res.StatusCode = 200;
//            res.ResultSet = EmpList;
//            return res;
//        }

//        //Create
//        public Response AddemployeeDetails(EmployeeModel AddEmployees)
//        {
//            Response res = new Response();
//            DBconnect DBconnect = new DBconnect();
//            try
//            {

//                string Query = "INSERT INTO employee " +
//                                           //"(service_no, " +          this is new changes 
//                                           "(fname, " +
//                                           "lname, " +
//                                           "nic, " +
//                                           "gender, " +
//                                           "ai_status, " +
//                                           "dob, " +
//                                           "phone_no, " +
//                                           "address_line1, " +
//                                           "address_line2, " +
//                                           "address_line3, " +
//                                           "designation_id, " +
//                                           "education_id, " +
//                                           "location_id, " +
//                                           "hometown_id, " +
//                                           "division_id, " +
//                                           "department_id) " +
//                                //"VALUES('" + AddEmployees.E_service_no + "', " +           this is new changes 
//                                "VALUES('" + AddEmployees.E_fname + "', " +
//                                     "'" + AddEmployees.E_lname + "'," +
//                                     "'" + AddEmployees.E_nic + "'," +
//                                     "'" + AddEmployees.E_gender + "'," +
//                                     "'" + AddEmployees.E_ai_status + "'," +
//                                     "'" + AddEmployees.E_dob + "'," +
//                                     "'" + AddEmployees.E_phone_no + "'," +
//                                     "'" + AddEmployees.E_address_line1 + "'," +
//                                     "'" + AddEmployees.E_address_line2 + "'," +
//                                     "'" + AddEmployees.E_address_line3 + "'," +
//                                     "'" + AddEmployees.E_designation_id + "'," +
//                                     "'" + AddEmployees.E_education_id + "'," +
//                                     "'" + AddEmployees.E_location_id + "'," +
//                                     "'" + AddEmployees.E_hometown_id + "'," +
//                                     "'" + AddEmployees.E_division_id + "'," +
//                                     "'" + AddEmployees.E_department_id + "')";
//                using (var dbConnect = new DBconnect())
//                {
//                    if (dbConnect.AddEditDel(Query))
//                    {
//                        res.StatusCode = 200;
//                        res.Result = "Success!!";
//                        res.ResultSet = AddEmployees;
//                    }
//                }
//            }
//            catch (Exception)
//            {
//                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
//                res.StatusCode = 500;
//                res.Result = "Failed!!";
//            }
//            return res;
//        }



//        //Update
//        public Response PutemployeeDetails(EmployeeModel AddEmployees)
//        {
//            Response res = new Response();
//            DBconnect DBconnect = new DBconnect();
//            try
//            {
//                string updateQuery = @" UPDATE employee 
//                                        SET fname = '" + AddEmployees.E_fname + @"',
//                                            lname = '" + AddEmployees.E_lname + @"',
//                                            nic = '" + AddEmployees.E_nic + @"',
//                                            gender = '" + AddEmployees.E_gender + @"',
//                                            ai_status = '" + AddEmployees.E_ai_status + @"',
//                                            dob = '" + AddEmployees.E_dob + @"',
//                                            phone_no = '" + AddEmployees.E_phone_no + @"',
//                                            address_line1 = '" + AddEmployees.E_address_line1 + @"',
//                                            address_line2 = '" + AddEmployees.E_address_line2 + @"',
//                                            address_line3 = '" + AddEmployees.E_address_line3 + @"',
//                                            designation_id = '" + AddEmployees.E_designation_id + @"',
//                                            education_id = '" + AddEmployees.E_education_id + @"',
//                                            location_id = '" + AddEmployees.E_location_id + @"',
//                                            hometown_id = '" + AddEmployees.E_hometown_id + @"',
//                                            division_id = '" + AddEmployees.E_division_id + @"',
//                                            department_id = '" + AddEmployees.E_department_id + @"'
//                                        WHERE service_no = '" + AddEmployees.E_service_no + @"'";
//                using (var dbConnect = new DBconnect())
//                {
//                    if (dbConnect.AddEditDel(updateQuery))
//                    {
//                        res.StatusCode = 200;
//                        res.Result = "Success!!";
//                        res.ResultSet = AddEmployees;
//                    }
//                }
//            }
//            catch (Exception)
//            {
//                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
//                res.StatusCode = 500;
//                res.Result = "Failed!!";
//            }
//            return res;
//        }


//        //Delete
//        public Response DeleteemployeeDetails(EmployeeModel AddEmployees)
//        {
//            Response res = new Response();
//            DBconnect DBconnect = new DBconnect();
//            try
//            {
//                string updateQuery = @" UPDATE employee
//                                        SET ai_status = 'I'
//                                        WHERE service_no = '" + AddEmployees.E_service_no + @"'";
//                using (var dbConnect = new DBconnect())
//                {
//                    if (dbConnect.AddEditDel(updateQuery))
//                    {
//                        res.StatusCode = 200;
//                        res.Result = "Success!!";
//                    }
//                }
//            }
//            catch (Exception)
//            {
//                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
//                res.StatusCode = 500;
//                res.Result = "Failed!!";
//            }
//            return res;
//        }



//        public Response GetSuppliersBySupplierId(string service_no)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}


//using biZTrack.Static;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WebApplication1.Database_Layer;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using WebApplication1.Models;

namespace EmployeeManagementSystem.DataAccess
{
    public class DAEmployee : IEmployee
    {
        public Response EmpDetails(EmployeeModel AddEmployees)
        {

            Response res = new Response();

            List<EmployeeModel> EmpList = new List<EmployeeModel>();

            try
            {
                string Query = "INSERT INTO employee " +
                                    "(service_no, " +
                                    "fname, " +
                                    "lname, " +
                                    "nic, " +
                                    "gender, " +
                                    "ai_status, " +
                                    "dob, " +
                                    "phone_no, " +
                                    "address_line1, " +
                                    "address_line2, " +
                                    "address_line3, " +
                                    "designation_id, " +
                                    "education_id, " +
                                    "location_id, " +
                                    "hometown_id, " +
                                    "division_id, " +
                                    "department_id) " +
                       "VALUES('" + AddEmployees.E_service_no + "', " +
                              "'" + AddEmployees.E_fname + "', " +
                              "'" + AddEmployees.E_lname + "'," +
                              "'" + AddEmployees.E_nic + "'," +
                              "'" + AddEmployees.E_gender + "'," +
                              "'" + AddEmployees.E_ai_status + "'," +
                              "'" + AddEmployees.E_dob + "'," +
                              "'" + AddEmployees.E_phone_no + "'," +
                              "'" + AddEmployees.E_address_line1 + "'," +
                              "'" + AddEmployees.E_address_line2 + "'," +
                              "'" + AddEmployees.E_address_line3 + "'," +
                              "'" + AddEmployees.E_designation_id + "'," +
                              "'" + AddEmployees.E_education_id + "'," +
                              "'" + AddEmployees.E_location_id + "'," +
                              "'" + AddEmployees.E_hometown_id + "'," +
                              "'" + AddEmployees.E_division_id + "'," +
                              "'" + AddEmployees.E_department_id + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = EmpList;
                    }
                }
            }
            catch (Exception)
            {
                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
                res.StatusCode = 500;
                res.Result = "Failed!!";
            }
            return res;
        }

        //GetAll
        public Response GetAllEmployees()
        {
            Response res = new Response();

            List<EmployeeModel> EmpList = new List<EmployeeModel>();

            string Query = "SELECT " +
                                    "service_no, " +
                                    "fname," +
                                    "lname, " +
                                    "nic, " +
                                    "gender, " +
                                    "ai_status, " +
                                    "dob, " +
                                    "phone_no, " +
                                    "address_line1, " +
                                    "address_line2, " +
                                    "address_line3, " +
                                    "designation_id, " +
                                    "education_id, " +
                                    "location_id, " +
                                    "hometown_id, " +
                                    "division_id, " +
                                    "department_id " +
                                "FROM " +
                                    "employee ";

            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        EmployeeModel Emp = new EmployeeModel();

                        Emp.E_service_no = reader["service_no"].ToString();
                        Emp.E_fname = reader["fname"].ToString();
                        Emp.E_lname = reader["lname"].ToString();
                        Emp.E_nic = reader["nic"].ToString();
                        Emp.E_gender = reader["gender"].ToString();
                        Emp.E_ai_status = reader["ai_status"].ToString();
                        Emp.E_dob = reader["dob"].ToString();
                        Emp.E_phone_no = reader["phone_no"].ToString();
                        Emp.E_address_line1 = reader["address_line1"].ToString();
                        Emp.E_address_line2 = reader["address_line2"].ToString();
                        Emp.E_address_line3 = reader["address_line3"].ToString();
                        Emp.E_designation_id = reader["designation_id"].ToString();
                        Emp.E_education_id = reader["education_id"].ToString();
                        Emp.E_location_id = reader["location_id"].ToString();
                        Emp.E_hometown_id = reader["hometown_id"].ToString();
                        Emp.E_division_id = reader["division_id"].ToString();
                        Emp.E_department_id = reader["department_id"].ToString();

                        EmpList.Add(Emp);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = EmpList;
            return res;
        }

        //Create
        public Response AddemployeeDetails(EmployeeModel AddEmployees)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {

                string Query = "INSERT INTO employee " +
                                           //"(service_no, " +          this is new changes 
                                           "(fname, " +
                                           "lname, " +
                                           "nic, " +
                                           "gender, " +
                                           "ai_status, " +
                                           "dob, " +
                                           "phone_no, " +
                                           "address_line1, " +
                                           "address_line2, " +
                                           "address_line3, " +
                                           "designation_id, " +
                                           "education_id, " +
                                           "location_id, " +
                                           "hometown_id, " +
                                           "division_id, " +
                                           "department_id) " +
                                //"VALUES('" + AddEmployees.E_service_no + "', " +           this is new changes 
                                "VALUES('" + AddEmployees.E_fname + "', " +
                                     "'" + AddEmployees.E_lname + "'," +
                                     "'" + AddEmployees.E_nic + "'," +
                                     "'" + AddEmployees.E_gender + "'," +
                                     "'" + AddEmployees.E_ai_status + "'," +
                                     "'" + AddEmployees.E_dob + "'," +
                                     "'" + AddEmployees.E_phone_no + "'," +
                                     "'" + AddEmployees.E_address_line1 + "'," +
                                     "'" + AddEmployees.E_address_line2 + "'," +
                                     "'" + AddEmployees.E_address_line3 + "'," +
                                     "'" + AddEmployees.E_designation_id + "'," +
                                     "'" + AddEmployees.E_education_id + "'," +
                                     "'" + AddEmployees.E_location_id + "'," +
                                     "'" + AddEmployees.E_hometown_id + "'," +
                                     "'" + AddEmployees.E_division_id + "'," +
                                     "'" + AddEmployees.E_department_id + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddEmployees;
                    }
                }
            }
            catch (Exception)
            {
                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
                res.StatusCode = 500;
                res.Result = "Failed!!";
            }
            return res;
        }



        //Update
        public Response PutemployeeDetails(EmployeeModel AddEmployees)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE employee 
                                        SET fname = '" + AddEmployees.E_fname + @"',
                                            lname = '" + AddEmployees.E_lname + @"',
                                            nic = '" + AddEmployees.E_nic + @"',
                                            gender = '" + AddEmployees.E_gender + @"',
                                            ai_status = '" + AddEmployees.E_ai_status + @"',
                                            dob = '" + AddEmployees.E_dob + @"',
                                            phone_no = '" + AddEmployees.E_phone_no + @"',
                                            address_line1 = '" + AddEmployees.E_address_line1 + @"',
                                            address_line2 = '" + AddEmployees.E_address_line2 + @"',
                                            address_line3 = '" + AddEmployees.E_address_line3 + @"',
                                            designation_id = '" + AddEmployees.E_designation_id + @"',
                                            education_id = '" + AddEmployees.E_education_id + @"',
                                            location_id = '" + AddEmployees.E_location_id + @"',
                                            hometown_id = '" + AddEmployees.E_hometown_id + @"',
                                            division_id = '" + AddEmployees.E_division_id + @"',
                                            department_id = '" + AddEmployees.E_department_id + @"'
                                        WHERE service_no = '" + AddEmployees.E_service_no + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddEmployees;
                    }
                }
            }
            catch (Exception)
            {
                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
                res.StatusCode = 500;
                res.Result = "Failed!!";
            }
            return res;
        }


        //Delete
        public Response DeleteemployeeDetails(EmployeeModel AddEmployees)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE employee
                                        SET ai_status = 'I'
                                        WHERE service_no = '" + AddEmployees.E_service_no + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                    }
                }
            }
            catch (Exception)
            {
                //LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
                res.StatusCode = 500;
                res.Result = "Failed!!";
            }
            return res;
        }



        public Response GetSuppliersBySupplierId(string service_no)
        {
            throw new NotImplementedException();
        }
    }
}