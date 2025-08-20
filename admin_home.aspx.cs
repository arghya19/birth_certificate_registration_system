using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;

namespace BirthRegSystem
{
    public partial class home : System.Web.UI.Page
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            TextBox4.Enabled = false;
            Label21.Text = "";
            Label10.Text = "";
            Label19.Text = "";
            string con = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
            conn = new SqlConnection(con);
            setid();
            showall();
            disable();
        }
        protected void showall()
        {

            try
            {
                conn.Open();
                sql = "select * from records";
                da = new SqlDataAdapter(sql, conn);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();
                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                    Label21.Text = "<b>No records found!</b>";
                }
            }
            catch
            {
                Label21.Text = "<b>Something went wrong!</b>";
            }
            finally
            {
                conn.Close();
            }

        }

        protected void disable()
        {
            TextBox7.Enabled = true;
            TextBox8.Enabled = false;
            TextBox9.Enabled = false;
            TextBox10.Enabled = false;
            RadioButton3.Enabled = false;
            RadioButton4.Enabled = false;
            TextBox13.Enabled = false;
            TextBox11.Enabled = false;
            TextBox12.Enabled = false;
            TextBox16.Enabled = false;
            Button3.Enabled = false;
            Button4.Enabled = false;
            Button5.Enabled = false;
            Button6.Enabled = true;
        }
        protected void enable()
        {
            TextBox7.Enabled = false;
            TextBox8.Enabled = true;
            TextBox9.Enabled = true;
            TextBox10.Enabled = true;
            RadioButton3.Enabled = true;
            RadioButton4.Enabled = true;
            TextBox13.Enabled = true;
            TextBox11.Enabled = true;
            TextBox12.Enabled = true;
            TextBox16.Enabled = true;
            Button3.Enabled = true;
            Button4.Enabled = true;
            Button5.Enabled= true;
            Button6.Enabled = false;
        }
        protected void insertClr()
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox14.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox15.Text = "";
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            insertClr();
        }
        string autoid()
        {
            string res = "";
            conn.Open();
            sql = "select max(reg_id) from records";
            da = new SqlDataAdapter(sql, conn);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                res = ds.Tables[0].Rows[0][0].ToString();
            }
            else
            {
                res = "";
            }
            conn.Close();
            return res;

        }
        void setid()
        {
            string oid = "";
            oid = autoid().ToString();
            if (oid == "")
            {
                TextBox4.Text = "R" + DateTime.Now.Year.ToString() + "0001";
            }
            else
            {
                if (oid.Substring(1, 4).ToString() == DateTime.Now.Year.ToString())
                {
                    string ocid = oid.Substring(0, 1).ToString();
                    string nid = oid.Substring(1);
                    long vid = Convert.ToInt64(nid) + 1;
                    TextBox4.Text = ocid + vid.ToString();
                    

                }
            }

        }
        int check(string uid)
        {
            conn.Open();
            sql = "select * from admin where uid=@uid";
            cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid",uid);

            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            conn.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                return 1;
                
            }
            else
            {
                return 0;
            }
        }
        protected void insert()
        {
            try
            {
                string regid = TextBox4.Text, c_name, f_name, m_name, c_gen, addrs, dob, tob,uid;
                c_name = TextBox1.Text.Trim().ToLower();
                f_name = TextBox2.Text.Trim().ToLower();
                m_name = TextBox3.Text.Trim().ToLower();
                if (RadioButton1.Checked)
                {
                    c_gen = "male";
                }
                else
                {
                    c_gen = "female";
                }
                addrs = TextBox14.Text.Trim().ToLower();
                dob = TextBox5.Text.Trim();
                tob = TextBox6.Text.Trim();
                uid = TextBox15.Text.Trim();
                int chk = check(uid);
                if (chk != 0)
                {
                    if (String.IsNullOrEmpty(regid) || String.IsNullOrEmpty(c_name) || String.IsNullOrEmpty(f_name) || String.IsNullOrEmpty(m_name) || String.IsNullOrEmpty(c_gen) || String.IsNullOrEmpty(addrs) || String.IsNullOrEmpty(dob) || String.IsNullOrEmpty(tob) || String.IsNullOrEmpty(uid))
                    {
                        Label10.Text = "<b>Please fill all the required fields!</b>";
                    }
                    else
                    {

                        conn.Open();
                        sql = "insert into records values(@v1,@v2,@v3,@v4,@v5,@v6,@v7,@v8,@v9)";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@v1", regid);
                        cmd.Parameters.AddWithValue("@v2", c_name);
                        cmd.Parameters.AddWithValue("@v3", f_name);
                        cmd.Parameters.AddWithValue("@v4", m_name);
                        cmd.Parameters.AddWithValue("@v5", c_gen);
                        cmd.Parameters.AddWithValue("@v6", addrs);
                        cmd.Parameters.AddWithValue("@v7", dob);
                        cmd.Parameters.AddWithValue("@v8", tob);
                        cmd.Parameters.AddWithValue("@v9", uid);
                        int res = cmd.ExecuteNonQuery();
                        conn.Close();
                        if (res > 0)
                        {
                            //Response.Redirect(Request.RawUrl);
                            Label10.Text = "<b>Record Inserted</b>";
                            setid();
                            insertClr();

                        }
                        else
                        {
                            Label10.Text = "<b>Record Not Inserted</b>";
                        }
                    }
                }
                else
                {
                    Label10.Text = "<b>User not existed!</b>";
                }    

            }
            catch
            {
                Label10.Text = "<b>Something went wrong!</b>";
            }
            finally
            {
                conn.Close();
               
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            insert();
        }

        protected void user_search()
        {
            try
            {
                string regid = TextBox7.Text.Trim();
                string c_name, f_name, m_name, c_gen, addrs, dob, tob,uid;
                if (string.IsNullOrEmpty(regid))
                {
                    Label19.Text = "<b>Please enter a registration number.</b>";
                    return;
                }
                conn.Open();
                sql = "select * from records where reg_id = @regid";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@regid", regid);

                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    enable();

                    c_name = ds.Tables[0].Rows[0][1].ToString();
                    f_name = ds.Tables[0].Rows[0][2].ToString();
                    m_name = ds.Tables[0].Rows[0][3].ToString();
                    c_gen = ds.Tables[0].Rows[0][4].ToString();
                    addrs = ds.Tables[0].Rows[0][5].ToString();
                    dob = ds.Tables[0].Rows[0][6].ToString();
                    tob = ds.Tables[0].Rows[0][7].ToString();
                    uid = ds.Tables[0].Rows[0][8].ToString();

                    TextBox8.Text = c_name;
                    TextBox9.Text = f_name;
                    TextBox10.Text = m_name;

                    if (c_gen != "female")
                        RadioButton3.Checked = true;
                    else
                        RadioButton4.Checked = true;

                    TextBox13.Text = addrs;
                    TextBox11.Text = dob;
                    TextBox12.Text = tob;
                    TextBox16.Text = uid;
                }
                else
                {
                    Label19.Text = "<b style='color:red;'>User not found</b>";
                    TextBox7.Focus();
                }
            }
            catch
            {
                Label19.Text = "<b style='color:red;'>Something went wrong!</b>";
            }
            finally
            {
                conn.Close();
            }
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            user_search();
        }

        protected void clr()
        {
            disable();
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox10.Text = "";
            RadioButton3.Checked = false;
            RadioButton4.Checked= false;
            TextBox11.Text = "";
            TextBox12.Text = "";
            TextBox13.Text = "";
            TextBox16.Text = "";
            TextBox7.Text = "";
            TextBox7.Focus();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            clr();
        }

        protected void user_delete()
        {
            try
            {
                string regid = TextBox7.Text.Trim();

                conn.Open();
                sql = "DELETE FROM records WHERE reg_id = @regid";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@regid", regid);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Label19.Text = "<b>User deleted successfully!</b>";
                    clr();
                    TextBox7.Text = "";
                    TextBox7.Focus();
                    
                }
                else
                {
                    Label19.Text = "<b>User not found!</b>";
                }
            }
            catch
            {
                Label19.Text = "<b>Something went wrong!</b><br>";
            }
            finally
            {
                conn.Close();
                //Response.Redirect(Request.RawUrl);
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            user_delete();
        }

        protected void user_update()
        {
            try
            {
                string regid = TextBox7.Text, c_name, f_name, m_name, c_gen, addrs, dob, tob,uid;
                c_name = TextBox8.Text.Trim().ToLower();
                f_name = TextBox9.Text.Trim().ToLower();
                m_name = TextBox10.Text.Trim().ToLower();
                if (RadioButton3.Checked)
                {
                    c_gen = "male";
                }
                else
                {
                    c_gen = "female";
                }
                addrs = TextBox13.Text.Trim().ToLower();
                dob = TextBox11.Text.Trim();
                tob = TextBox12.Text.Trim();
                uid = TextBox16.Text.Trim();

                if (String.IsNullOrEmpty(regid) || String.IsNullOrEmpty(c_name) || String.IsNullOrEmpty(f_name) || String.IsNullOrEmpty(m_name) || String.IsNullOrEmpty(c_gen) || String.IsNullOrEmpty(addrs) || String.IsNullOrEmpty(dob) || String.IsNullOrEmpty(tob) || String.IsNullOrEmpty(uid))
                {
                    Label10.Text = "<b>Please fill all the required fields!</b>";
                }
                else
                {
                    conn.Open();
                    string sql = "UPDATE records SET cname = @v2, fname = @v3, mname = @v4, gen = @v5, adrs = @v6, dob = @v7, tob = @v8, uid = @v9 WHERE reg_id = @v1";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@v1", regid);
                    cmd.Parameters.AddWithValue("@v2", c_name);
                    cmd.Parameters.AddWithValue("@v3", f_name);
                    cmd.Parameters.AddWithValue("@v4", m_name);
                    cmd.Parameters.AddWithValue("@v5", c_gen);
                    cmd.Parameters.AddWithValue("@v6", addrs);
                    cmd.Parameters.AddWithValue("@v7", dob);
                    cmd.Parameters.AddWithValue("@v8", tob);
                    cmd.Parameters.AddWithValue("@v9", uid);

                    int res = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (res > 0)
                    {
                        Label19.Text = "<b>Record Updated</b>";
                        clr();
                        TextBox7.Text = "";
                        TextBox7.Focus();
                    }
                    else
                    {
                        Label19.Text = "<b>Record Not Updated</b>";
                    }

                }
            }
            catch
            {

            }
            finally
            {
                conn.Close();
                //Response.Redirect(Request.RawUrl);
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            user_update();
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}