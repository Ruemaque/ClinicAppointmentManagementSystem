using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ClinicApp
{
    public partial class Departments : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["ClinicDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (string.IsNullOrWhiteSpace(txtDepartmentName.Text))
            {
                lblMessage.Text = "Department name cannot be empty.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Departments (DepartmentName) VALUES (@Name)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtDepartmentName.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            txtDepartmentName.Text = "";
            lblMessage.Text = "Department saved successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadDepartments();
        }

        void LoadDepartments()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Departments";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDepartments.DataSource = dt;
                gvDepartments.DataBind();
            }
        }

        protected void gvDepartments_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            lblMessage.Text = "";

            int departmentId = Convert.ToInt32(gvDepartments.DataKeys[e.RowIndex].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM Departments WHERE DepartmentId = @DepartmentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Department deleted successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            catch (SqlException)
            {
                lblMessage.Text = "This department cannot be deleted because it is assigned to one or more doctors.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }

            LoadDepartments();
        }

        protected void gvDepartments_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            lblMessage.Text = "";
            gvDepartments.EditIndex = e.NewEditIndex;
            LoadDepartments();
        }

        protected void gvDepartments_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            lblMessage.Text = "";
            gvDepartments.EditIndex = -1;
            LoadDepartments();
        }

        protected void gvDepartments_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            lblMessage.Text = "";

            int departmentId = Convert.ToInt32(gvDepartments.DataKeys[e.RowIndex].Value);

            string departmentName = ((System.Web.UI.WebControls.TextBox)gvDepartments.Rows[e.RowIndex].Cells[1].Controls[0]).Text;

            if (string.IsNullOrWhiteSpace(departmentName))
            {
                lblMessage.Text = "Department name cannot be empty.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Departments SET DepartmentName = @DepartmentName WHERE DepartmentId = @DepartmentId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DepartmentName", departmentName);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            gvDepartments.EditIndex = -1;

            lblMessage.Text = "Department updated successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadDepartments();
        }
    }
}