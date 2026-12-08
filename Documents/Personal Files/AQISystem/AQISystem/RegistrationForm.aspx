<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="RegistrationForm.aspx.vb" Inherits="AQISystem.RegistrationForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-12" align="center">
            <div class="AccountInfo">
                <br />
                <h4>Please fill up all required fields.</h4><hr />
                <p>
                    <asp:Label ID="EmployeeNumber" runat="server">Employee Number</asp:Label>
                    <asp:RequiredFieldValidator ID="EmployeeNumberRequired" runat="server" ControlToValidate="txtEmployeeNumber" 
                            CssClass="failureNotification" ErrorMessage="Employee number is required." 
                        ToolTip="Employee number is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtEmployeeNumber" runat="server" CssClass="form-control"/>
                </p>
                <p>
                    <asp:Label ID="FirstName" runat="server">First Name</asp:Label>
                    <asp:RequiredFieldValidator ID="FirstNameRequired" runat="server" ControlToValidate="txtFirstName" 
                            CssClass="failureNotification" ErrorMessage="First name is required." 
                        ToolTip="First name is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"/>
                </p>
                <p>
                    <asp:Label ID="LastName" runat="server">Last Name</asp:Label>
                    <asp:RequiredFieldValidator ID="LastNameRequried" runat="server" ControlToValidate="txtLastName" 
                            CssClass="failureNotification" ErrorMessage="Last name is required." 
                        ToolTip="Last name is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control"/>
                </p>
                <p>
                    <asp:Label ID="MiddleInitial" runat="server">Middle Initial</asp:Label>
                    <asp:TextBox ID="txtMiddleInitial" runat="server" CssClass="form-control"/>
                </p>
                <p>
                    <asp:Label ID="UserName" runat="server">Username</asp:Label>
                    <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="txtUserName" 
                            CssClass="failureNotification" ErrorMessage="Username is required." 
                        ToolTip="Username is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control"/>
                </p>
                <p>
                    <asp:Label ID="Password" runat="server">Password</asp:Label>
                    <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="txtPassword" 
                            CssClass="failureNotification" ErrorMessage="Password name is required." 
                        ToolTip="Password is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"/>
                </p>
                <p>
                    <asp:Label ID="Role" runat="server">Role</asp:Label>
                    <asp:RequiredFieldValidator ID="RoleRequried" runat="server" ControlToValidate="ddRole" 
                            CssClass="failureNotification" ErrorMessage="Role name is required." 
                        ToolTip="Role is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:DropDownList ID="ddRole" runat="server" CssClass="form-control" AutoPostBack="True">
                        <asp:ListItem>GROUP LEADER</asp:ListItem>
                        <asp:ListItem>PROCESS INCHARGE</asp:ListItem>
                        <asp:ListItem>PROCESS DEPARTMENT MANAGER</asp:ListItem>
                        <asp:ListItem>PM / TE</asp:ListItem>
                        <asp:ListItem>PM / TE SECTION MANAGER</asp:ListItem>
                        <asp:ListItem>PM / TE DEPARTMENT MANAGER</asp:ListItem>
                        <asp:ListItem>QUALITY CONTROL</asp:ListItem>
                        <asp:ListItem>QUALITY CONTROL INCHARGE</asp:ListItem>
                        <asp:ListItem>QUALITY CONTROL MANAGER</asp:ListItem>
                    </asp:DropDownList>
                </p>
                <p>
                    <asp:Label ID="lblRole" runat="server" Visible="False"></asp:Label>
                </p>
                <p>
                    <asp:Label ID="Process" runat="server">Process</asp:Label>
                    <asp:CheckBoxList ID="cblProcess" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">  
                        <asp:ListItem>CB</asp:ListItem>
                        <asp:ListItem>DC</asp:ListItem>
                        <asp:ListItem>DB</asp:ListItem>
                        <asp:ListItem>WB</asp:ListItem>
                        <asp:ListItem>MP</asp:ListItem>
                        <asp:ListItem>TC</asp:ListItem>
                        <asp:ListItem>PL</asp:ListItem>
                        <asp:ListItem>FL</asp:ListItem>
                        <asp:ListItem>FT</asp:ListItem>
                        <asp:ListItem>TP</asp:ListItem>
                        <asp:ListItem>SH</asp:ListItem>
                        <asp:ListItem>INSP</asp:ListItem>
                        <asp:ListItem>QC</asp:ListItem>
                        <asp:ListItem>PID</asp:ListItem>
                        <asp:ListItem>TE</asp:ListItem>                      
                    </asp:CheckBoxList>
                </p>
                <p>
                    <asp:Label ID="lblProcess" runat="server" Visible="False"></asp:Label>
                </p>
                <p class="registerButton">
                    <asp:Button ID="RegisterButton" runat="server" CssClass="btn btn-default" 
                        CommandName="Register" Text="Register" 
                        OnClick="RegisterButton_Click"/>
                </p>
            </div>
        </div>
    </div>
</asp:Content>
