<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Patients.aspx.cs" Inherits="ClinicApp.Patients" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Patients</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <p><a href="Default.aspx">Back to Home</a></p>

            <h2>Patients</h2>

            <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
            <br />
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblSurname" runat="server" Text="Surname:"></asp:Label>
            <br />
            <asp:TextBox ID="txtSurname" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblPhone" runat="server" Text="Phone:"></asp:Label>
            <br />
            <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
            <br />
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="lblGender" runat="server" Text="Gender:"></asp:Label>
            <br />
            <asp:DropDownList ID="ddlGender" runat="server">
                <asp:ListItem Text="Select" Value="" />
                <asp:ListItem Text="Male" Value="Male" />
                <asp:ListItem Text="Female" Value="Female" />
            </asp:DropDownList>
            <br /><br />

            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
            <br /><br />

            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <br /><br />

            <asp:GridView ID="gvPatients" runat="server" AutoGenerateColumns="false"
                DataKeyNames="PatientId"
                OnRowDeleting="gvPatients_RowDeleting"
                OnRowEditing="gvPatients_RowEditing"
                OnRowCancelingEdit="gvPatients_RowCancelingEdit"
                OnRowUpdating="gvPatients_RowUpdating"
                OnRowDataBound="gvPatients_RowDataBound">


                <Columns>
                    <asp:BoundField DataField="PatientId" HeaderText="ID" ReadOnly="true" />
                    <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:BoundField DataField="Surname" HeaderText="Surname" />
                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:TemplateField HeaderText="Gender">
                    <ItemTemplate>
                        <%# Eval("Gender") %>
                    </ItemTemplate>

                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlGenderEdit" runat="server">
                            <asp:ListItem Text="Male" Value="Male" />
                            <asp:ListItem Text="Female" Value="Female" />
                        </asp:DropDownList>
                    </EditItemTemplate>

                </asp:TemplateField>
                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>