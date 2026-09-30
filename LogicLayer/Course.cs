using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class Course : BloodGrouP
    {
        public List<String> CourseList {  get; set; }
        public string CourseName { get; set; }
        public string TotalCource { get; set; }
        public string CourseId { get; set; }
        public string CourseDuration { get; set; }
         //Total Course
        public void GetTotalCourse()
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection sqlConnection = null;

            try
            {
                sqlConnection = new SqlConnection(cs);

                SqlCommand cmd = new SqlCommand("spTotalCourses", sqlConnection);
                cmd.CommandType = CommandType.StoredProcedure;

                sqlConnection.Open();

                TotalCource = Convert.ToString(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
               
            }
            finally
            {
                if (sqlConnection != null)
                {
                    sqlConnection.Close();
                }
            }
        }

        public DataTable GetCourse(string id)
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection connection = null;



            try
            {
                connection = new SqlConnection(cs);
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("spGetCourse", connection);
                sqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@CourseId", id);
                


                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);

                DataTable dataTable = dataSet.Tables[0];

                DataRowCollection dataRowCollection = dataTable.Rows;

                CourseList = new List<string>();
                foreach (DataRow row in dataRowCollection)
                {
                    string data = row["CourseName"].ToString();
                    CourseList.Add(data);
                }

                return dataTable;

            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }

        public void GetCourseIdByName()
        {
            string CS = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

            try
            {
                using (SqlConnection connection = new SqlConnection(CS))
                {
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("spGetCourseIdByName", connection);
                    sqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@CourseName", CourseName);

                    DataSet dataSet = new DataSet();
                    sqlDataAdapter.Fill(dataSet);

                    
                        DataRow row = dataSet.Tables[0].Rows[0];

                          CourseId = row["CourseId"].ToString();
                        
                    
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {

            }
        }

        public string GetMaxCourseID()
        {

            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection sqlConnection = null;

            try
            {
                sqlConnection = new SqlConnection(cs);

                SqlCommand cmd = new SqlCommand("spGetMaxCourseId", sqlConnection);
                cmd.CommandType = CommandType.StoredProcedure;

                sqlConnection.Open();

              string Cource = Convert.ToString(cmd.ExecuteScalar());
                return Cource;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                if (sqlConnection != null)
                {
                    sqlConnection.Close();
                }
            }
        }
        public String AddCourse(string DepartmentId)
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                SqlCommand cmd = new SqlCommand("spAddCourse", connection);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@CourseName", CourseName);
                cmd.Parameters.AddWithValue("@Duration", CourseDuration);
                cmd.Parameters.AddWithValue("@DepartmentId", Convert.ToInt16(DepartmentId));

                connection.Open();

                return (cmd.ExecuteNonQuery().ToString());
                
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }



        public DataTable GetCourseInfoBySearch(string input)
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection connection = null;



            try
            {
                connection = new SqlConnection(cs);
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("spSearchCourseInformation", connection);
                sqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


                sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", input);

                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);

                DataTable dataTable = dataSet.Tables[0];

                //DataRowCollection dataRowCollection = dataTable.Rows;



                return dataTable;

            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }



        public string EditCourse(/*int courseId, string courseName, string duration, */string departmentId)
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(cs);
                SqlCommand cmd = new SqlCommand("spEditCourse", connection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CourseId", Convert.ToInt32(CourseId));
                cmd.Parameters.AddWithValue("@CourseName", CourseName);
                cmd.Parameters.AddWithValue("@Duration", Convert.ToInt32(CourseDuration));
                cmd.Parameters.AddWithValue("@DepartmentId", Convert.ToInt32(departmentId));

                connection.Open();

                // return rows affected as string
                return (cmd.ExecuteNonQuery().ToString());
            }
            catch (Exception ex)
            {
                // log ex.Message if needed
                return null;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }
    }
}
//Coded By Partha P Jana