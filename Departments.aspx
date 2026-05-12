<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Departments.aspx.cs" Inherits="ClinicApp.Departments" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <p><a href="Default.aspx">Back to Home</a></p>

            <h2>Departments</h2>

            <asp:Label ID="lblDepartment" runat="server" Text="Department Name:"></asp:Label>
            <br />

            <asp:TextBox ID="txtDepartmentName" runat="server"></asp:TextBox>

            <br /><br />

            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />

            <br /><br />

            <asp:Label ID="lblMessage" runat="server"></asp:Label>

            <br /><br />

            <asp:GridView ID="gvDepartments" runat="server" AutoGenerateColumns="false"
                DataKeyNames="DepartmentId"
                OnRowDeleting="gvDepartments_RowDeleting"
                OnRowEditing="gvDepartments_RowEditing"
                OnRowCancelingEdit="gvDepartments_RowCancelingEdit"
                OnRowUpdating="gvDepartments_RowUpdating">

                <Columns>
                    <asp:BoundField DataField="DepartmentId" HeaderText="ID" ReadOnly="true" />
                    <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" />
                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                </Columns>
           </asp:GridView>
        </div>
    </form>
</body>
</html>
