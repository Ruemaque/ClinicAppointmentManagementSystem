<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Appointments.aspx.cs" Inherits="ClinicApp.Appointments" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Appointments</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <p><a href="Default.aspx">Back to Home</a></p>

            <h2>Appointments</h2>

            <asp:Label ID="lblPatient" runat="server" Text="Patient:"></asp:Label>
            <br />
            <asp:DropDownList ID="ddlPatient" runat="server"></asp:DropDownList>
            <br /><br />

            <asp:Label ID="lblDoctor" runat="server" Text="Doctor:"></asp:Label>
            <br />
            <asp:DropDownList ID="ddlDoctor" runat="server"></asp:DropDownList>
            <br /><br />

            <asp:Label ID="lblDate" runat="server" Text="Appointment Date:"></asp:Label>
            <br />
            <asp:TextBox ID="txtAppointmentDate" runat="server" TextMode="Date"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblTime" runat="server" Text="Appointment Time:"></asp:Label>
            <br />
            <asp:DropDownList ID="ddlHour" runat="server" Width="60px"></asp:DropDownList>
            &nbsp;:&nbsp;
            <asp:DropDownList ID="ddlMinute" runat="server" Width="60px"></asp:DropDownList>
            <br /><br />

            <asp:Button ID="btnSave" runat="server" Text="Save Appointment" OnClick="btnSave_Click" />
            <br /><br />

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
            <br /><br />

            <asp:GridView ID="gvAppointments" runat="server" AutoGenerateColumns="false"
                DataKeyNames="AppointmentId"
                OnRowDeleting="gvAppointments_RowDeleting"
                OnRowEditing="gvAppointments_RowEditing"
                OnRowCancelingEdit="gvAppointments_RowCancelingEdit"
                OnRowUpdating="gvAppointments_RowUpdating"
                OnRowDataBound="gvAppointments_RowDataBound">

                <Columns>
                    <asp:BoundField DataField="AppointmentId" HeaderText="ID" ReadOnly="true" />

                    <asp:TemplateField HeaderText="Patient">
                        <ItemTemplate>
                            <%# Eval("PatientName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlPatientEdit" runat="server"></asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Doctor">
                        <ItemTemplate>
                            <%# Eval("DoctorName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlDoctorEdit" runat="server"></asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="DepartmentName" HeaderText="Department" ReadOnly="true" />

                    <asp:TemplateField HeaderText="Date">
                        <ItemTemplate>
                            <%# Eval("AppointmentDate") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDateEdit" runat="server" TextMode="Date"></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Time">
                        <ItemTemplate>
                            <%# Eval("HourPart") %>:<%# Eval("MinutePart") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlHourEdit" runat="server" Width="60px"></asp:DropDownList>
                            &nbsp;:&nbsp;
                            <asp:DropDownList ID="ddlMinuteEdit" runat="server" Width="60px"></asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>