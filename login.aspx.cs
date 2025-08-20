using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace BirthRegSystem
{
    public partial class login : System.Web.UI.Page
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string sql, unme, ups, uid,userst;
        protected void Page_Load(object sender, EventArgs e)
        {
            Label3.Text = "";
            string con = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
            conn = new SqlConnection(con);

        }

        protected void lgin()
        {
            try
            {
                unme = TextBox1.Text.Trim();
                ups = TextBox2.Text.Trim();
                string ust = RadioButton1.Checked ? "admin" : "user";

                conn.Open();
                sql = "SELECT * FROM admin WHERE uname=@uname AND upass=@upass";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uname", unme);
                cmd.Parameters.AddWithValue("@upass", ups);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read(); // 🔑 Must call this before accessing columns

                    uid = reader["uid"].ToString();
                    userst = reader["ust"].ToString(); // Make sure it matches DB column

                    reader.Close();

                    if (ust == userst)
                    {
                        HttpCookie co = new HttpCookie(ust == "admin" ? "AdminDetails" : "UserDetails");
                        co.Value = uid;
                        co.Expires = DateTime.Now.AddDays(1);
                        Response.Cookies.Add(co);

                        string redirectPage = ust == "admin" ? "admin_home.aspx" : "user_home.aspx";
                        Response.Redirect(redirectPage + "?uname=" + unme);
                    }
                    else
                    {
                        Label3.Text = "<b style='color:red;'>User type mismatch!</b>";
                    }
                }
                else
                {
                    Label3.Text = "<b style='color:red;'>Invalid username or password.</b>";
                }
            }
            catch (Exception x)
            {
                Label3.Text = "<b style='color:red;'>Something went wrong!<br/>" + x.Message + "</b>";
            }
            finally
            {
                conn.Close();
            }
        }



        protected void clear()
        {
            TextBox1.Text = "";
            TextBox1.Focus();
            TextBox2.Text = "";
            Label3.Text = "";
        }

        protected string fetchUid()
        {
            da = new SqlDataAdapter(sql, conn);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                uid = ds.Tables[0].Rows[0][2].ToString();
            }
            else
            {
                uid = "";
            }
            return uid;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            lgin();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}