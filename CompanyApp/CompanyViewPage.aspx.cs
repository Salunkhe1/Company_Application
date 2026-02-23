using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace CompanyApp
{
    public partial class CompanyViewPage : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindGrid();
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetCompanies", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    gvCompanies.DataSource = cmd.ExecuteReader();
                    gvCompanies.DataBind();
                }
            }
        }

        protected void gvCompanies_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int companyId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ShowFiles")
            {
                LoadFiles(companyId);

                string script = @"
            var myModal = new bootstrap.Modal(document.getElementById('filesModal'));
            myModal.show();";

                ScriptManager.RegisterStartupScript(this, GetType(), "ShowFilesModal", script, true);
            }
            else if (e.CommandName == "ChangeStatus")
            {
                // Set HiddenField so server side Approve/Disapprove knows which company
                hfCompanyId.Value = companyId.ToString();

                string script = @"
            var statusModal = new bootstrap.Modal(document.getElementById('statusModal'));
            statusModal.show();";

                ScriptManager.RegisterStartupScript(this, GetType(), "ShowStatusModal", script, true);
            }
        }

        private void LoadFiles(int companyId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetFilesByCompany", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CompanyId", companyId);

                    con.Open();
                    rptFiles.DataSource = cmd.ExecuteReader();
                    rptFiles.DataBind();
                }
            }
        }

        protected void btnApproveYes_Click(object sender, EventArgs e)
        {
            UpdateStatus(Convert.ToInt32(hfCompanyId.Value), true);
            BindGrid();
        }

        protected void btnDisapprove_Click(object sender, EventArgs e)
        {
            UpdateStatus(Convert.ToInt32(hfCompanyId.Value), false);
            BindGrid();
        }

        private void UpdateStatus(int id, bool status)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateCompanyStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CompanyId", id);
                    cmd.Parameters.AddWithValue("@Status", status);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        protected void gvCompanies_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                object status = DataBinder.Eval(e.Row.DataItem, "Status");

                
                if (status != DBNull.Value && Convert.ToBoolean(status) == false)
                {
                    e.Row.Enabled = false;
                    e.Row.Style["opacity"] = "0.6"; 
                }
            }
        }


        protected void btnAddCompany_Click(object sender, EventArgs e)
        {
            Response.Redirect("CompanyMaster.aspx");
        }
    }
}