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
//    public class DAEducation : IEducation
//    {
//        public Response EduDetails()
//        {
//            Response res = new Response();
//            List<EducationModel> EduList = new List<EducationModel>();

//            string Query = "SELECT " +
//                                "education_id, " +
//                                "ed_level " +
//                            "FROM " +
//                                "education ";

//            using (var DBconnect = new DBconnect())
//            {
//                using (SqlDataReader reader = DBconnect.ReadTable(Query))
//                {
//                    while (reader.Read())
//                    {

//                        EducationModel Edu = new EducationModel();

//                        Edu.education_id = reader["education_id"].ToString();
//                        Edu.ed_level = reader["ed_level"].ToString();

//                        EduList.Add(Edu);
//                    }
//                }
//            }
//            res.StatusCode = 200;
//            res.ResultSet = EduList;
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
    public class DAEducation : IEducation
    {
        public Response EduDetails(EducationModel AddEducation)
        {

            Response res = new Response();

            List<EducationModel> EduList = new List<EducationModel>();

            try
            {
                string Query = "INSERT INTO education " +
                                    "(education_id, " +
                                    "ed_level) " +
                       "VALUES('" + AddEducation.E_education_id + "', " +
                              "'" + AddEducation.E_ed_level + "')";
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


        public Response GetAllEducations()
        {
            Response res = new Response();

            List<EducationModel> EduList = new List<EducationModel>();

            string Query = "SELECT " +
                                    "education_id, " +
                                    "ed_level " +
                                "FROM " +
                                    "education ";

            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        EducationModel Edu = new EducationModel();

                        Edu.E_education_id = reader["education_id"].ToString();
                        Edu.E_ed_level = reader["ed_level"].ToString();

                        EduList.Add(Edu);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = EduList;
            return res;
        }



        //Update

        public Response AddEducationDetails(EducationModel AddEducation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string Query = "INSERT INTO education " +
                                    "(education_id, " +
                                    "ed_level) " +
                       "VALUES('" + AddEducation.E_education_id + "', " +
                              "'" + AddEducation.E_ed_level + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddEducation;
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
        public Response PuteducationDetails(EducationModel AddEducation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE education 
                                        SET ed_level = '" + AddEducation.E_ed_level + @"'
                                        WHERE education_id = '" + AddEducation.E_education_id + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddEducation;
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
        public Response DeleteeducationDetails(EducationModel AddEducation)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE education
                                SET Status = 'I'
                                WHERE education_id = '" + AddEducation.E_education_id + @"'";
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
