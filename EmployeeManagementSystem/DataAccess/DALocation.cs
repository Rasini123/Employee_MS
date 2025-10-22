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
    public class DALocation : ILocation
    {
        public Response LocDetails(LocationModel AddLocation)
        {

            Response res = new Response();

            List<LocationModel> LocList = new List<LocationModel>();

            try
            {
                string Query = "INSERT INTO c_location " +
                                    "(location_id, " +
                                    "location_name, " +
                                    "department_id) " +
                       "VALUES('" + AddLocation.L_location_id + "', " +
                              "'" + AddLocation.L_location_name + "', " +
                              "'" + AddLocation.L_department_id + "')";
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


        public Response GetAllLocations()
        {
            Response res = new Response();

            List<LocationModel> LocList = new List<LocationModel>();

            string Query = "SELECT " +
                                    "location_id, " +
                                    "location_name," +
                                    "department_id " +
                                "FROM " +
                                    "c_location ";

            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        LocationModel Loc = new LocationModel();

                        Loc.L_location_id = reader["location_id"].ToString();
                        Loc.L_location_name = reader["location_name"].ToString();
                        Loc.L_department_id = reader["department_id"].ToString();

                        LocList.Add(Loc);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = LocList;
            return res;
        }



        //Update

        public Response AddLocationDetails(LocationModel AddLocation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string Query = "INSERT INTO c_location " +
                                    "(location_id, " +
                                    "location_name, " +
                                    "department_id) " +
                       "VALUES('" + AddLocation.L_location_id + "', " +
                              "'" + AddLocation.L_location_name + "', " +
                              "'" + AddLocation.L_department_id + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddLocation;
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
        public Response PutlocationDetails(LocationModel AddLocation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE c_location 
                                        SET location_name = '" + AddLocation.L_location_name + @"',
                                            department_id = '" + AddLocation.L_department_id + @"'
                                        WHERE location_id = '" + AddLocation.L_location_id + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddLocation;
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
        public Response DeletelocationDetails(LocationModel AddLocation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE c_location
                                SET Status = 'I'
                                WHERE location_id = '" + AddLocation.L_location_id + @"'";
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
