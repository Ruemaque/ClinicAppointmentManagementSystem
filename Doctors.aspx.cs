using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace ClinicApp
{
    public partial class Doctors : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["ClinicDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadDoctors();
            }
        }

        bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email)
                   && !email.Contains(" ")
                   && email.Contains("@")
                   && email.Contains(".");
        }

        void LoadDepartments()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT DepartmentId, DepartmentName FROM Departments";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlDepartment.DataSource = dt;
                ddlDepartment.DataTextField = "DepartmentName";
                ddlDepartment.DataValueField = "DepartmentId";
                ddlDepartment.DataBind();

                ddlDepartment.Items.Insert(0, new ListItem("Select Department", ""));
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string name = txtName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "Doctor name, surname and email cannot be empty.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.Text = "Please enter a valid email address. Example: name@example.com";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlDepartment.SelectedValue))
            {
                lblMessage.Text = "Please select a department.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Doctors (Name, Surname, Email, DepartmentId) VALUES (@Name, @Surname, @Email, @DepartmentId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Surname", surname);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@DepartmentId", ddlDepartment.SelectedValue);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            txtName.Text = "";
            txtSurname.Text = "";
            txtEmail.Text = "";
            ddlDepartment.SelectedIndex = 0;

            lblMessage.Text = "Doctor saved successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadDoctors();
        }

        void LoadDoctors()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT d.DoctorId, d.Name, d.Surname, d.Email, d.DepartmentId, dep.DepartmentName
                    FROM Doctors d
                    INNER JOIN Departments dep ON d.DepartmentId = dep.DepartmentId";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDoctors.DataSource = dt;
                gvDoctors.DataBind();
            }
        }

        protected void gvDoctors_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lblMessage.Text = "";

            int doctorId = Convert.ToInt32(gvDoctors.DataKeys[e.RowIndex].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM Doctors WHERE DoctorId = @DoctorId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Doctor deleted successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            catch (SqlException)
            {
                lblMessage.Text = "This doctor cannot be deleted because they have one or more appointments.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }

            LoadDoctors();
        }

        protected void gvDoctors_RowEditing(object sender, GridViewEditEventArgs e)
        {
            lblMessage.Text = "";
            gvDoctors.EditIndex = e.NewEditIndex;
            LoadDoctors();
        }

        protected void gvDoctors_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            lblMessage.Text = "";
            gvDoctors.EditIndex = -1;
            LoadDoctors();
        }

        protected void gvDoctors_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblMessage.Text = "";

            int doctorId = Convert.ToInt32(gvDoctors.DataKeys[e.RowIndex].Value);

            string name = ((TextBox)gvDoctors.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
            string surname = ((TextBox)gvDoctors.Rows[e.RowIndex].Cells[2].Controls[0]).Text.Trim();
            string email = ((TextBox)gvDoctors.Rows[e.RowIndex].Cells[3].Controls[0]).Text.Trim();

            DropDownList ddlDepartmentEdit = (DropDownList)gvDoctors.Rows[e.RowIndex].FindControl("ddlDepartmentEdit");
            string departmentId = ddlDepartmentEdit.SelectedValue;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "Doctor name, surname and email cannot be empty.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.Text = "Please enter a valid email address without spaces.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(departmentId))
            {
                lblMessage.Text = "Please select a department.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Doctors SET Name=@Name, Surname=@Surname, Email=@Email, DepartmentId=@DepartmentId WHERE DoctorId=@DoctorId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Surname", surname);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            gvDoctors.EditIndex = -1;

            lblMessage.Text = "Doctor updated successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadDoctors();
        }

        protected void gvDoctors_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                DropDownList ddlDepartmentEdit = (DropDownList)e.Row.FindControl("ddlDepartmentEdit");

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT DepartmentId, DepartmentName FROM Departments";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlDepartmentEdit.DataSource = dt;
                    ddlDepartmentEdit.DataTextField = "DepartmentName";
                    ddlDepartmentEdit.DataValueField = "DepartmentId";
                    ddlDepartmentEdit.DataBind();

                    ddlDepartmentEdit.Items.Insert(0, new ListItem("Select Department", ""));
                }

                string currentDepartmentId = DataBinder.Eval(e.Row.DataItem, "DepartmentId").ToString();
                ddlDepartmentEdit.SelectedValue = currentDepartmentId;
            }
        }
    }
}