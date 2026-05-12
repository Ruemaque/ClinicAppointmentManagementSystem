<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Doctors.aspx.cs" Inherits="ClinicApp.Doctors" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Doctors</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <p><a href="Default.aspx">Back to Home</a></p>

            <h2>Doctors</h2>

            <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
            <br />
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblSurname" runat="server" Text="Surname:"></asp:Label>
            <br />
            <asp:TextBox ID="txtSurname" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
            <br />
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblDepartment" runat="server" Text="Department:"></asp:Label>
            <br />
            <asp:DropDownList ID="ddlDepartment" runat="server"></asp:DropDownList>
            <br /><br />

            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
            <br /><br />

            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <br /><br />

            <asp:GridView ID="gvDoctors" runat="server" AutoGenerateColumns="false"
                DataKeyNames="DoctorId"
                OnRowDeleting="gvDoctors_RowDeleting"
                OnRowEditing="gvDoctors_RowEditing"
                OnRowCancelingEdit="gvDoctors_RowCancelingEdit"
                OnRowUpdating="gvDoctors_RowUpdating"
                OnRowDataBound="gvDoctors_RowDataBound">

                <Columns>
                    <asp:BoundField DataField="DoctorId" HeaderText="ID" ReadOnly="true" />
                    <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:BoundField DataField="Surname" HeaderText="Surname" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    
                    <asp:TemplateField HeaderText="Department">
                        <ItemTemplate>
                            <%# Eval("DepartmentName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlDepartmentEdit" runat="server"></asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>