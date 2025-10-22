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
    public class DAHometown : IHometown
    {
        public Response HomeDetails(HometownModel AddHometown)
        {

            Response res = new Response();

            List<HometownModel> HomeList = new List<HometownModel>();

            try
            {
                string Query = "INSERT INTO hometown " +
                                    "(hometown_id, " +
                                    "hometown_name) " +
                       "VALUES('" + AddHometown.H_hometown_id + "', " +
                              "'" + AddHometown.H_hometown_name + "')";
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


        public Response GetAllHometowns()
        {
            Response res = new Response();

            List<HometownModel> HomeList = new List<HometownModel>();

            string Query = "SELECT " +
                                    "hometown_id, " +
                                    "hometown_name " +
                                "FROM " +
                                    "hometown ";

            //string Query = "SELECT * FROM employee";
            using (var DBconnect = new DBconnect())
            {
                using (SqlDataReader reader = DBconnect.ReadTable(Query))
                {
                    while (reader.Read())
                    {

                        HometownModel Home = new HometownModel();

                        Home.H_hometown_id = reader["hometown_id"].ToString();
                        Home.H_hometown_name = reader["hometown_name"].ToString();

                        HomeList.Add(Home);
                    }
                }
            }
            res.StatusCode = 200;
            res.ResultSet = HomeList;
            return res;
        }




        //Update

        public Response AddHometownDetails(HometownModel AddHometown)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string Query = "INSERT INTO hometown " +
                                    "(hometown_id, " +
                                    "hometown_name) " +
                       "VALUES('" + AddHometown.H_hometown_id + "', " +
                              "'" + AddHometown.H_hometown_name + "')";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(Query))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddHometown;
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
        public Response PuthometownDetails(HometownModel AddHometown)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE hometown 
                                        SET hometown_name = '" + AddHometown.H_hometown_name + @"'
                                        WHERE hometown_id = '" + AddHometown.H_hometown_id + @"'";
                using (var dbConnect = new DBconnect())
                {
                    if (dbConnect.AddEditDel(updateQuery))
                    {
                        res.StatusCode = 200;
                        res.Result = "Success!!";
                        res.ResultSet = AddHometown;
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
        public Response DeletehometownDetails(HometownModel AddHometown)
        {
            Response res = new Response();
            DBconnect DBconnect = new DBconnect();
            try
            {
                string updateQuery = @" UPDATE hometown
                                        SET Status = 'I'
                                        WHERE hometown_id = '" + AddHometown.H_hometown_id + @"'";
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
