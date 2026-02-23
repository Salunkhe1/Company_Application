using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CompanyApp
{
    public partial class CompanyMaster : System.Web.UI.Page
    {
        string strConnection = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
                return;

            int companyId = InsertCompany(txtName.Text);

            if (fuFiles.HasFiles)
            {
                foreach (var file in fuFiles.PostedFiles)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string path = Server.MapPath("~/Upload/" + fileName);
                    file.SaveAs(path);

                    InsertFile(fileName, companyId);
                }
            }
           

            txtName.Text = "";

          
        }

        private int InsertCompany(string name)
        {
            using (SqlConnection con = new SqlConnection(strConnection))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertCompanys", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", name);

                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }


        private void InsertFile(string fileName, int companyId)
        {
            using (SqlConnection con = new SqlConnection(strConnection))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertFile", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@CompanyId", companyId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("CompanyViewPage.aspx");

        }
    }
}