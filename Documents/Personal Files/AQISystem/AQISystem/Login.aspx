<%@ Page Title="Login" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Login.aspx.vb" Inherits="AQISystem.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style type="text/css">
        .failureNotification
        {
            font-weight: bold; 
            color: #FF0000;
            font-size: medium;
        }
    </style>
    <h2>AQI System <%: Title %></h2>
    <div class="row">
        <div class="col-md-8">
<%--            <asp:Label ID="lblUserType" runat="server"/>
            <asp:Login ID="LoginUser" runat="server" EnableViewState="false" RenderOuterTable="false">--%>
                <%--<LayoutTemplate>--%>
                    <div class="accountInfo">
                        <fieldset class="login">
                            <h4>Use a local account to log in.</h4><hr />
                            <p>
                                <asp:Label ID="UserNameLabel" runat="server">Username:</asp:Label>
                                <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName" 
                                     CssClass="failureNotification" ErrorMessage="User Name is required." 
                                    ToolTip="User Name is required.">*</asp:RequiredFieldValidator>
                                <asp:TextBox ID="UserName" runat="server" CssClass="form-control"/>
                            </p>
                            <p>
                                <asp:Label ID="PasswordLabel" runat="server">Password:</asp:Label>
                                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="Password" 
                                     CssClass="failureNotification" ErrorMessage="Password is required." 
                                    ToolTip="Password is required.">*</asp:RequiredFieldValidator>
                                <asp:TextBox ID="Password" runat="server" CssClass="form-control" TextMode="Password"/>
                            </p>
                            <p class="submitButton">
                                <asp:Button ID="LoginButton" runat="server" CssClass="btn btn-default" 
                                    CommandName="Login" Text="Log In" 
                                    OnClick="LoginButton_Click"/>
                            </p>
                        </fieldset>
                        </div>
                        <div class="edslogin">
                            <a href="EDSLogin.aspx"><b>For EDS users click here!</b></a>
                        </div>
                <%--</LayoutTemplate>--%>
            <%--</asp:Login>--%>
        </div>
        <div class="col-md-4">
            <h4>Don't have an account? or Forgot password?</h4>
            <hr />
            <p>Please call local no. 2648</p>
        </div>
   </div>
</asp:Content>
