//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using EmployeeManagementSystem.Interfaces;
//using WebApplication1.Models;
//using WebApplication1.Database_Layer;
//using EmployeeManagementSystem.Models;
//using System.Data.SqlClient;

//namespace EmployeeManagementSystem.DataAccess
//{
//    public class DADivision : IDivision
//    {
//        public Response DivDetails()
//        {
//            Response res = new Response();
//            List<DivisionModel> DivList = new List<DivisionModel>();

//            string Query = "SELECT " +
//                                "division_id, " +
//                                "division_name, " +
//                                "division_Status" +
//                            "FROM " +
//                                "division ";

//            using (var DBconnect = new DBconnect())
//            {
//                using (SqlDataReader reader = DBconnect.ReadTable(Query))
//                {
//                    while (reader.Read())
//                    {

//                        DivisionModel Div = new DivisionModel();

//                        Div.division_id = reader["division_id"].ToString();
//                        Div.division_name = reader["division_name"].ToString();
//                        Div.division_Status = reader["division_Status"].ToString();

//                        DivList.Add(Div);
//                    }
//                }
//            }
//            res.StatusCode = 200;
//            res.ResultSet = DivList;
//            return res;
//        }
//    }
//}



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
    public class DADivision : IDivision
    {
        public Response DivDetails(DivisionModel AddDivision)
        {

            Response res = new Response();

            List<DivisionModel> DivList = new List<DivisionModel>();

            try
            {
                string Query = "INSERT INTO division " +
                                    "(division_id, " +
                                    "division_name, " +
                                    "division_Status) " +
                       "VALUES('" + AddDivision.D_division_id + "', " +
                              "'" + AddDivision.D_division_name + "', " +
                              "'" + AddDivision.D_division_Status + "')";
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


        public Response GetAllDivision()
        {
            Response res = new Response();

            List<DivisionModel> DivList = new List<DivisionModel>();

            string Query = "SELECT " +
                                    "division_id, " +
                                    "division_name," +
                                    "division_Status " +
                                "FROM " +
                                    "division ";

            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        DivisionModel Div = new DivisionModel();

                        Div.D_division_id = reader["division_id"].ToString();
                        Div.D_division_name = reader["division_name"].ToString();
                        Div.D_division_Status = reader["division_Status"].ToString();

                        DivList.Add(Div);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = DivList;
            return res;
        }



        //Update

        public Response AddDivisionDetails(DivisionModel AddDivision)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string Query = "INSERT INTO division " +
                                    "(division_id, " +
                                    "division_name, " +
                                    "division_Status) " +
                       "VALUES('" + AddDivision.D_division_id + "', " +
                              "'" + AddDivision.D_division_name + "', " +
                              "'" + AddDivision.D_division_Status + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddDivision;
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
        public Response PutdivisionDetails(DivisionModel AddDivision)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE division 
                                        SET division_name = '" + AddDivision.D_division_name + @"',
                                            division_Status = '" + AddDivision.D_division_Status + @"'
                                        WHERE division_id = '" + AddDivision.D_division_id + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddDivision;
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
        public Response DeletedivisionDetails(DivisionModel AddDivision)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE division
                                 SET division_Status = 'I'
                                 WHERE division_id = '" + AddDivision.D_division_id + @"'";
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

        public Response GetDivisionsByDivisionId(string division_id)
        {
            throw new NotImplementedException();
        }
    }
}
