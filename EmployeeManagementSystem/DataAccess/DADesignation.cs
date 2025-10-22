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
    public class DADesignation : IDesignation
    {
        public Response DesiDetails(DesignationModel AddDesignationt)
        {

            Response res = new Response();

            List<DesignationModel> DesiList = new List<DesignationModel>();

            try
            {
                string Query = "INSERT INTO designation " +
                                    "(designation_id, " +
                                    "designation_name, " +
                                    "designation_Status) " +
                       "VALUES('" + AddDesignationt.D_designation_id + "', " +
                              "'" + AddDesignationt.D_designation_name + "', " +
                              "'" + AddDesignationt.D_designation_Status + "')";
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


        public Response GetAllDesignation()
        {
            Response res = new Response();

            List<DesignationModel> DesiList = new List<DesignationModel>();

            string Query = "SELECT " +
                                    "designation_id, " +
                                    "designation_name," +
                                    "designation_Status " +
                                "FROM " +
                                    "designation ";


            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        DesignationModel Desi = new DesignationModel();

                        Desi.D_designation_id = reader["designation_id"].ToString();
                        Desi.D_designation_name = reader["designation_name"].ToString();
                        Desi.D_designation_Status = reader["designation_Status"].ToString();

                        DesiList.Add(Desi);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = DesiList;
            return res;
        }




        //Update

        public Response AddDesignationDetails(DesignationModel AddDesignation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string Query = "INSERT INTO designation " +
                                    "(designation_id, " +
                                    "designation_name, " +
                                    "designation_Status) " +
                       "VALUES('" + AddDesignation.D_designation_id + "', " +
                              "'" + AddDesignation.D_designation_name + "', " +
                              "'" + AddDesignation.D_designation_Status + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddDesignation;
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
        public Response PutdesignationDetails(DesignationModel AddDesignationt)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE designation 
                                        SET designation_name = '" + AddDesignationt.D_designation_name + @"',
                                            designation_Status = '" + AddDesignationt.D_designation_Status + @"'
                                        WHERE designation_id = '" + AddDesignationt.D_designation_id + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddDesignationt;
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
        public Response DeletedesignationDetails(DesignationModel AddDesignationt)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE designation
                                SET designation_Status = 'I'
                                WHERE designation_id = '" + AddDesignationt.D_designation_id + @"'";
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
