using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Asn1.X509;

namespace BirthRegSystem
{
    public partial class user_home : System.Web.UI.Page
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string sql;
        string regid, c_name, f_name, m_name, c_gen, addrs, dob, tob;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string con = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
                conn = new SqlConnection(con);
                string u_id = fetchuid().ToString();
                if (string.IsNullOrEmpty(u_id))
                {
                    Label16.Text = "<b>Record Not Found!</b>";
                }
                else
                {
                    conn.Open();
                    sql = "select * from records where uid=@uid";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@uid", u_id);

                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        Label17.Text = ds.Tables[0].Rows[0][0].ToString();
                        Label3.Text = ds.Tables[0].Rows[0][1].ToString();
                        Label5.Text = ds.Tables[0].Rows[0][2].ToString();
                        Label7.Text = ds.Tables[0].Rows[0][3].ToString();
                        Label9.Text = ds.Tables[0].Rows[0][4].ToString();
                        Label11.Text = ds.Tables[0].Rows[0][5].ToString();
                        Label13.Text = ds.Tables[0].Rows[0][6].ToString();
                        Label15.Text = ds.Tables[0].Rows[0][7].ToString();
                        Label16.Text = "";
                        regid = ds.Tables[0].Rows[0][0].ToString();
                        c_name = ds.Tables[0].Rows[0][1].ToString();
                        f_name = ds.Tables[0].Rows[0][2].ToString();
                        m_name = ds.Tables[0].Rows[0][3].ToString();
                        c_gen = ds.Tables[0].Rows[0][4].ToString();
                        addrs = ds.Tables[0].Rows[0][5].ToString();
                        dob = ds.Tables[0].Rows[0][6].ToString();
                        tob = ds.Tables[0].Rows[0][7].ToString();
                    }
                    else
                    {
                        Label16.Text = "<b>Record Not Found!</b>";
                        clr();
                    }
                }

            }
            catch
            {
                Label16.Text = "<b>Record Not Found!</b>";
                clr();
            }
        }
        protected void clr()
        {
            Label17.Text = "";
            Label3.Text = "";
            Label5.Text = "";
            Label7.Text = "";
            Label9.Text = "";
            Label11.Text = "";
            Label13.Text = "";
            Label15.Text = "";
        }

        string fetchuid()
        {
            string uid = "";
            string uname = Request.QueryString["uname"];

            conn.Open();
            sql = "select * from admin where uname=@uname";
            cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uname", uname);

            da = new SqlDataAdapter(cmd);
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
            conn.Close();
            return uid;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if(Label16.Text != "<b>Record Not Found!</b>")
            {
                Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                using (MemoryStream ms = new MemoryStream())
                {
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);
                    pdfDoc.Open();

                    // Add Title
                    var titleFont = FontFactory.GetFont("Arial", 16, Font.BOLD);
                    pdfDoc.Add(new Paragraph("Birth Certificate", titleFont));
                    pdfDoc.Add(new Paragraph("\n"));

                    // Add content
                    pdfDoc.Add(new Paragraph($"Registration ID: {regid}"));
                    pdfDoc.Add(new Paragraph($"Child's Name: {c_name}"));
                    pdfDoc.Add(new Paragraph($"Father's Name: {f_name}"));
                    pdfDoc.Add(new Paragraph($"Mother's Name: {m_name}"));
                    pdfDoc.Add(new Paragraph($"Gender: {c_gen}"));
                    pdfDoc.Add(new Paragraph($"Address: {addrs}"));
                    pdfDoc.Add(new Paragraph($"Date of Birth: {dob}"));
                    pdfDoc.Add(new Paragraph($"Time of Birth: {tob}"));

                    pdfDoc.Close();

                    // Set file name
                    string filename = "Birth_Certificate.pdf";

                    // Send PDF as response to browser
                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", $"attachment; filename={filename}");
                    Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
                    Response.OutputStream.Flush();
                    Response.End();
                }
            }
            else
            {
                Label16.Text = "<b>Record Not Found!</b>";
            }
            
        }
    }
}