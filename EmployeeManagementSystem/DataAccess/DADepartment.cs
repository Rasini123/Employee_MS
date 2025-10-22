//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Linq;
//using System.Web;
//using EmployeeManagementSystem.Interfaces;
//using EmployeeManagementSystem.Models;
//using WebApplication1.Models;
//using WebApplication1.Database_Layer;

//namespace EmployeeManagementSystem.DataAccess
//{
//    public class DADepartment : IDepartment
//    {
//        public Response DepDetails()
//        {
//            Response res = new Response();
//            List<DepartmentModel> DepList = new List<DepartmentModel>();

//            string Query = "SELECT " +
//                                "department_id, " +
//                                "department_name, " +
//                                "department_status," +
//                                "division_id " +
//                            "FROM " +
//                                "department ";

//            using (var DBconnect = new DBconnect())
//            {
//                using (SqlDataReader reader = DBconnect.ReadTable(Query))
//                {
//                    while (reader.Read())
//                    {

//                        DepartmentModel Dep = new DepartmentModel();

//                        Dep.department_id = reader["department_id"].ToString();
//                        Dep.department_name = reader["department_name"].ToString();
//                        Dep.department_status = reader["department_status"].ToString();
//                        Dep.division_id = reader["division_id"].ToString();

//                        DepList.Add(Dep);
//                    }
//                }
//            }
//            res.StatusCode = 200;
//            res.ResultSet = DepList;
//            return res;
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
    public class DADepartment : IDepartment
    {
        public Response DepDetails(DepartmentModel AddDepartment)
        {

            Response res = new Response();

            List<DepartmentModel> DepList = new List<DepartmentModel>();

            try
            {
                string Query = "INSERT INTO department " +
                                    "(department_id, " +
                                    "department_name, " +
                                    "department_status, " +
                                    "division_id) " +
                       "VALUES('" + AddDepartment.D_department_id + "', " +
                              "'" + AddDepartment.D_department_name + "', " +
                              "'" + AddDepartment.D_department_status + "'," +
                              "'" + AddDepartment.D_division_id + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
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


        //GetAll
        public Response GetAllDepartment()
        {
            Response res = new Response();

            List<DepartmentModel> DepList = new List<DepartmentModel>();

            string Query = "SELECT " +
                                    "department_id, " +
                                    "department_name," +
                                    "department_status, " +
                                    "division_id " +
                                "FROM " +
                                    "department ";

            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        DepartmentModel Dep = new DepartmentModel();

                        Dep.D_department_id = reader["department_id"].ToString();
                        Dep.D_department_name = reader["department_name"].ToString();
                        Dep.D_department_status = reader["department_status"].ToString();
                        Dep.D_division_id = reader["division_id"].ToString();

                        DepList.Add(Dep);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = DepList;
            return res;
        }



        //Update

        public Response AdddepartmentDetails(DepartmentModel AddDepartment)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string Query = "INSERT INTO department " +
                                            "(department_id, " +
                                            "department_name, " +
                                            "department_status, " +
                                            "division_id) " +
                               "VALUES('" + AddDepartment.D_department_id + "', " +
                                      "'" + AddDepartment.D_department_name + "', " +
                                      "'" + AddDepartment.D_department_status + "'," +
                                      "'" + AddDepartment.D_division_id + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddDepartment;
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
        public Response PutdepartmentDetails(DepartmentModel AddDepartment)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE department 
                                        SET department_name = '" + AddDepartment.D_department_name + @"',
                                            department_status = '" + AddDepartment.D_department_status + @"',
                                            division_id = '" + AddDepartment.D_division_id + @"'
                                        WHERE department_id = '" + AddDepartment.D_department_id + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddDepartment;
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
        public Response DeletedepartmentDetails(DepartmentModel AddDepartment)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE department
                                SET department_status = 'I'
                                WHERE department_id = '" + AddDepartment.D_department_id + @"'";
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


        