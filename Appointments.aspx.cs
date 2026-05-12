using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace ClinicApp
{
    public partial class Appointments : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["ClinicDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPatients();
                LoadDoctors();
                LoadHourDropdown(ddlHour);
                LoadMinuteDropdown(ddlMinute);
                LoadAppointments();
            }
        }

        void LoadPatients()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT PatientId, Name + ' ' + Surname AS FullName FROM Patients";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlPatient.DataSource = dt;
                ddlPatient.DataTextField = "FullName";
                ddlPatient.DataValueField = "PatientId";
                ddlPatient.DataBind();

                ddlPatient.Items.Insert(0, new ListItem("Select Patient", ""));
            }
        }

        void LoadDoctors()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT DoctorId, Name + ' ' + Surname AS FullName FROM Doctors";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlDoctor.DataSource = dt;
                ddlDoctor.DataTextField = "FullName";
                ddlDoctor.DataValueField = "DoctorId";
                ddlDoctor.DataBind();

                ddlDoctor.Items.Insert(0, new ListItem("Select Doctor", ""));
            }
        }

        void LoadHourDropdown(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("Select Hour", ""));

            for (int i = 9; i <= 17; i++)
            {
                ddl.Items.Add(new ListItem(i.ToString("D2"), i.ToString("D2")));
            }
        }

        void LoadMinuteDropdown(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("Select Minute", ""));

            for (int i = 0; i <= 59; i++)
            {
                ddl.Items.Add(new ListItem(i.ToString("D2"), i.ToString("D2")));
            }
        }

        void LoadAppointments()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT 
                        a.AppointmentId,
                        a.PatientId,
                        a.DoctorId,
                        p.Name + ' ' + p.Surname AS PatientName,
                        d.Name + ' ' + d.Surname AS DoctorName,
                        dep.DepartmentName,
                        CONVERT(VARCHAR(10), a.AppointmentDate, 23) AS AppointmentDate,
                        LEFT(CONVERT(VARCHAR(8), a.AppointmentTime), 2) AS HourPart,
                        SUBSTRING(CONVERT(VARCHAR(8), a.AppointmentTime), 4, 2) AS MinutePart
                    FROM Appointments a
                    INNER JOIN Patients p ON a.PatientId = p.PatientId
                    INNER JOIN Doctors d ON a.DoctorId = d.DoctorId
                    INNER JOIN Departments dep ON d.DepartmentId = dep.DepartmentId";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvAppointments.DataSource = dt;
                gvAppointments.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = "";

            if (string.IsNullOrEmpty(ddlPatient.SelectedValue) || string.IsNullOrEmpty(ddlDoctor.SelectedValue))
            {
                lblMessage.Text = "Please select both patient and doctor.";
                return;
            }

            if (string.IsNullOrEmpty(ddlHour.SelectedValue) || string.IsNullOrEmpty(ddlMinute.SelectedValue))
            {
                lblMessage.Text = "Please select both hour and minute.";
                return;
            }

            DateTime appointmentDate;
            if (!DateTime.TryParse(txtAppointmentDate.Text, out appointmentDate))
            {
                lblMessage.Text = "Please enter a valid date.";
                return;
            }

            if (appointmentDate.Date < DateTime.Today)
            {
                lblMessage.Text = "Past dates are not allowed.";
                return;
            }

            string fullTime = ddlHour.SelectedValue + ":" + ddlMinute.SelectedValue;
            TimeSpan appointmentTime = TimeSpan.Parse(fullTime);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string doctorCheckQuery = @"
                    SELECT COUNT(*) 
                    FROM Appointments
                    WHERE DoctorId = @DoctorId
                      AND AppointmentDate = @AppointmentDate
                      AND ABS(DATEDIFF(MINUTE, AppointmentTime, @AppointmentTime)) < 30";

                SqlCommand doctorCheckCmd = new SqlCommand(doctorCheckQuery, conn);
                doctorCheckCmd.Parameters.AddWithValue("@DoctorId", ddlDoctor.SelectedValue);
                doctorCheckCmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
                doctorCheckCmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);

                int doctorCount = (int)doctorCheckCmd.ExecuteScalar();

                if (doctorCount > 0)
                {
                    lblMessage.Text = "This doctor already has an appointment within 30 minutes of the selected time.";
                    return;
                }

                string patientCheckQuery = @"
                    SELECT COUNT(*) 
                    FROM Appointments
                    WHERE PatientId = @PatientId
                      AND AppointmentDate = @AppointmentDate
                      AND ABS(DATEDIFF(MINUTE, AppointmentTime, @AppointmentTime)) < 30";

                SqlCommand patientCheckCmd = new SqlCommand(patientCheckQuery, conn);
                patientCheckCmd.Parameters.AddWithValue("@PatientId", ddlPatient.SelectedValue);
                patientCheckCmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
                patientCheckCmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);

                int patientCount = (int)patientCheckCmd.ExecuteScalar();

                if (patientCount > 0)
                {
                    lblMessage.Text = "This patient already has an appointment within 30 minutes of the selected time.";
                    return;
                }

                string insertQuery = @"
                    INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, AppointmentTime)
                    VALUES (@PatientId, @DoctorId, @AppointmentDate, @AppointmentTime)";

                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@PatientId", ddlPatient.SelectedValue);
                insertCmd.Parameters.AddWithValue("@DoctorId", ddlDoctor.SelectedValue);
                insertCmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
                insertCmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);

                insertCmd.ExecuteNonQuery();
            }

            ddlPatient.SelectedIndex = 0;
            ddlDoctor.SelectedIndex = 0;
            ddlHour.SelectedIndex = 0;
            ddlMinute.SelectedIndex = 0;
            txtAppointmentDate.Text = "";

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Appointment saved successfully.";

            LoadAppointments();
        }

        protected void gvAppointments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lblMessage.Text = "";

            int appointmentId = Convert.ToInt32(gvAppointments.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Appointments WHERE AppointmentId = @AppointmentId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Appointment deleted successfully.";
            LoadAppointments();
        }

        protected void gvAppointments_RowEditing(object sender, GridViewEditEventArgs e)
        {
            lblMessage.Text = "";
            gvAppointments.EditIndex = e.NewEditIndex;
            LoadAppointments();
        }

        protected void gvAppointments_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            lblMessage.Text = "";
            gvAppointments.EditIndex = -1;
            LoadAppointments();
        }

        protected void gvAppointments_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = "";

            int appointmentId = Convert.ToInt32(gvAppointments.DataKeys[e.RowIndex].Value);

            DropDownList ddlPatientEdit = (DropDownList)gvAppointments.Rows[e.RowIndex].FindControl("ddlPatientEdit");
            DropDownList ddlDoctorEdit = (DropDownList)gvAppointments.Rows[e.RowIndex].FindControl("ddlDoctorEdit");
            TextBox txtDateEdit = (TextBox)gvAppointments.Rows[e.RowIndex].FindControl("txtDateEdit");
            DropDownList ddlHourEdit = (DropDownList)gvAppointments.Rows[e.RowIndex].FindControl("ddlHourEdit");
            DropDownList ddlMinuteEdit = (DropDownList)gvAppointments.Rows[e.RowIndex].FindControl("ddlMinuteEdit");

            if (string.IsNullOrEmpty(ddlPatientEdit.SelectedValue) || string.IsNullOrEmpty(ddlDoctorEdit.SelectedValue))
            {
                lblMessage.Text = "Please select both patient and doctor.";
                return;
            }

            if (string.IsNullOrEmpty(ddlHourEdit.SelectedValue) || string.IsNullOrEmpty(ddlMinuteEdit.SelectedValue))
            {
                lblMessage.Text = "Please select both hour and minute.";
                return;
            }

            DateTime appointmentDate;
            if (!DateTime.TryParse(txtDateEdit.Text, out appointmentDate))
            {
                lblMessage.Text = "Please enter a valid date.";
                return;
            }

            if (appointmentDate.Date < DateTime.Today)
            {
                lblMessage.Text = "Past dates are not allowed.";
                return;
            }

            string fullTime = ddlHourEdit.SelectedValue + ":" + ddlMinuteEdit.SelectedValue;
            TimeSpan appointmentTime = TimeSpan.Parse(fullTime);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string doctorCheckQuery = @"
                    SELECT COUNT(*) 
                    FROM Appointments
                    WHERE DoctorId = @DoctorId
                      AND AppointmentDate = @AppointmentDate
                      AND ABS(DATEDIFF(MINUTE, AppointmentTime, @AppointmentTime)) < 30
                      AND AppointmentId <> @AppointmentId";

                SqlCommand doctorCheckCmd = new SqlCommand(doctorCheckQuery, conn);
                doctorCheckCmd.Parameters.AddWithValue("@DoctorId", ddlDoctorEdit.SelectedValue);
                doctorCheckCmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
                doctorCheckCmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);
                doctorCheckCmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                int doctorCount = (int)doctorCheckCmd.ExecuteScalar();

                if (doctorCount > 0)
                {
                    lblMessage.Text = "This doctor already has an appointment within 30 minutes of the selected time.";
                    return;
                }

                string patientCheckQuery = @"
                    SELECT COUNT(*) 
                    FROM Appointments
                    WHERE PatientId = @PatientId
                      AND AppointmentDate = @AppointmentDate
                      AND ABS(DATEDIFF(MINUTE, AppointmentTime, @AppointmentTime)) < 30
                      AND AppointmentId <> @AppointmentId";

                SqlCommand patientCheckCmd = new SqlCommand(patientCheckQuery, conn);
                patientCheckCmd.Parameters.AddWithValue("@PatientId", ddlPatientEdit.SelectedValue);
                patientCheckCmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
                patientCheckCmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);
                patientCheckCmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                int patientCount = (int)patientCheckCmd.ExecuteScalar();

                if (patientCount > 0)
                {
                    lblMessage.Text = "This patient already has an appointment within 30 minutes of the selected time.";
                    return;
                }

                string updateQuery = @"
                    UPDATE Appointments
                    SET PatientId = @PatientId,
                        DoctorId = @DoctorId,
                        AppointmentDate = @AppointmentDate,
                        AppointmentTime = @AppointmentTime
                    WHERE AppointmentId = @AppointmentId";

                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@PatientId", ddlPatientEdit.SelectedValue);
                updateCmd.Parameters.AddWithValue("@DoctorId", ddlDoctorEdit.SelectedValue);
                updateCmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
                updateCmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);
                updateCmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                updateCmd.ExecuteNonQuery();
            }

            gvAppointments.EditIndex = -1;
            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Appointment updated successfully.";
            LoadAppointments();
        }

        protected void gvAppointments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                DropDownList ddlPatientEdit = (DropDownList)e.Row.FindControl("ddlPatientEdit");
                DropDownList ddlDoctorEdit = (DropDownList)e.Row.FindControl("ddlDoctorEdit");
                DropDownList ddlHourEdit = (DropDownList)e.Row.FindControl("ddlHourEdit");
                DropDownList ddlMinuteEdit = (DropDownList)e.Row.FindControl("ddlMinuteEdit");
                TextBox txtDateEdit = (TextBox)e.Row.FindControl("txtDateEdit");

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlDataAdapter daPatients = new SqlDataAdapter("SELECT PatientId, Name + ' ' + Surname AS FullName FROM Patients", conn);
                    DataTable dtPatients = new DataTable();
                    daPatients.Fill(dtPatients);

                    ddlPatientEdit.DataSource = dtPatients;
                    ddlPatientEdit.DataTextField = "FullName";
                    ddlPatientEdit.DataValueField = "PatientId";
                    ddlPatientEdit.DataBind();

                    SqlDataAdapter daDoctors = new SqlDataAdapter("SELECT DoctorId, Name + ' ' + Surname AS FullName FROM Doctors", conn);
                    DataTable dtDoctors = new DataTable();
                    daDoctors.Fill(dtDoctors);

                    ddlDoctorEdit.DataSource = dtDoctors;
                    ddlDoctorEdit.DataTextField = "FullName";
                    ddlDoctorEdit.DataValueField = "DoctorId";
                    ddlDoctorEdit.DataBind();
                }

                LoadHourDropdown(ddlHourEdit);
                LoadMinuteDropdown(ddlMinuteEdit);

                string currentPatientId = DataBinder.Eval(e.Row.DataItem, "PatientId").ToString();
                string currentDoctorId = DataBinder.Eval(e.Row.DataItem, "DoctorId").ToString();
                string currentDate = DataBinder.Eval(e.Row.DataItem, "AppointmentDate").ToString();
                string currentHour = DataBinder.Eval(e.Row.DataItem, "HourPart").ToString();
                string currentMinute = DataBinder.Eval(e.Row.DataItem, "MinutePart").ToString();

                ddlPatientEdit.SelectedValue = currentPatientId;
                ddlDoctorEdit.SelectedValue = currentDoctorId;
                txtDateEdit.Text = currentDate;
                ddlHourEdit.SelectedValue = currentHour;
                ddlMinuteEdit.SelectedValue = currentMinute;
            }
        }
    }
}