using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;
using System.Data.SqlClient;
namespace CoreApi.Model
{
    public class EmployeeDB
    {
        SqlConnection con = new SqlConnection(@"data source=LAPTOP-93A161T4\SQLEXPRESS;initial catalog=ASPCORE;integrated security=true;");
        public string InsertDB(employee_table objcls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_employeeInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@na", objcls.Emp_Name);
                cmd.Parameters.AddWithValue("@addr", objcls.Emp_Address);
                cmd.Parameters.AddWithValue("@sal", objcls.Emp_Salary);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return "Inserted Successfully";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }
        public List<employee_table>SelectAll()
        {
            try
            {
                var list = new List<employee_table>();
                SqlCommand cmd = new SqlCommand("sp_selectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    var o = new employee_table
                    {
                        Emp_Id = Convert.ToInt32(dr["Emp_Id"]),
                        Emp_Name = dr["Emp_Name"].ToString(),
                        Emp_Address = dr["Emp_Address"].ToString(),
                        Emp_Salary = dr["Emp_Salary"].ToString()
                    };
                    list.Add(o);
                }
                con.Close();
                return list;
            }
            catch(Exception)
            {
                if (con.State==ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public string DeleteDB(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("OK...");
            }
            catch(Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return (ex.Message.ToString()); 
            }
        }
        public string UpdateDB(int id, employee_table objCls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_profileUpdate", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@addr", objCls.Emp_Address);
                cmd.Parameters.AddWithValue("@sal", objCls.Emp_Salary);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("OK...");
            }
            catch(Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return (ex.Message.ToString());
            }
        }
    }
}
