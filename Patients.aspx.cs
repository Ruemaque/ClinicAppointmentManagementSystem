using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace ClinicApp
{
    public partial class Patients : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["ClinicDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPatients();
            }
        }

        bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email)
                   && !email.Contains(" ")
                   && email.Contains("@")
                   && email.Contains(".");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string name = txtName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "All patient fields must be filled.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.Text = "Please enter a valid email address. Example: name@example.com";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (ddlGender.SelectedIndex == 0)
            {
                lblMessage.Text = "Please select a gender.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Patients (Name, Surname, Phone, Email, Gender) VALUES (@Name, @Surname, @Phone, @Email, @Gender)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Surname", surname);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            txtName.Text = "";
            txtSurname.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            ddlGender.SelectedIndex = 0;

            lblMessage.Text = "Patient saved successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadPatients();
        }

        void LoadPatients()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Patients";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvPatients.DataSource = dt;
                gvPatients.DataBind();
            }
        }

        protected void gvPatients_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lblMessage.Text = "";

            int patientId = Convert.ToInt32(gvPatients.DataKeys[e.RowIndex].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM Patients WHERE PatientId = @PatientId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PatientId", patientId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Patient deleted successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            catch (SqlException)
            {
                lblMessage.Text = "This patient cannot be deleted because they have one or more appointments.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }

            LoadPatients();
        }

        protected void gvPatients_RowEditing(object sender, GridViewEditEventArgs e)
        {
            lblMessage.Text = "";
            gvPatients.EditIndex = e.NewEditIndex;
            LoadPatients();
        }

        protected void gvPatients_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            lblMessage.Text = "";
            gvPatients.EditIndex = -1;
            LoadPatients();
        }

        protected void gvPatients_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblMessage.Text = "";

            int patientId = Convert.ToInt32(gvPatients.DataKeys[e.RowIndex].Value);

            string name = ((TextBox)gvPatients.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
            string surname = ((TextBox)gvPatients.Rows[e.RowIndex].Cells[2].Controls[0]).Text.Trim();
            string phone = ((TextBox)gvPatients.Rows[e.RowIndex].Cells[3].Controls[0]).Text.Trim();
            string email = ((TextBox)gvPatients.Rows[e.RowIndex].Cells[4].Controls[0]).Text.Trim();

            DropDownList ddlGenderEdit = (DropDownList)gvPatients.Rows[e.RowIndex].FindControl("ddlGenderEdit");
            string gender = ddlGenderEdit.SelectedValue;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "All patient fields must be filled.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.Text = "Please enter a valid email address without spaces.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                lblMessage.Text = "Please select a gender.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"UPDATE Patients 
                                 SET Name=@Name, Surname=@Surname, Phone=@Phone, Email=@Email, Gender=@Gender 
                                 WHERE PatientId=@PatientId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Surname", surname);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@PatientId", patientId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            gvPatients.EditIndex = -1;

            lblMessage.Text = "Patient updated successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadPatients();
        }

        protected void gvPatients_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlGenderEdit");
                string gender = DataBinder.Eval(e.Row.DataItem, "Gender").ToString();

                if (ddl != null)
                {
                    ddl.SelectedValue = gender;
                }
            }
        }
    }
}