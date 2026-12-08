<%@ Page Title="EditUser" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditUser.aspx.vb" Inherits="AQISystem.EditUser" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>

    .AccountInfo {
        width: 850px;
        background: #ffffff;
        padding: 30px;
        border-radius: 12px;
        box-shadow: 0 6px 18px rgba(0,0,0,0.12);
        margin: 30px auto;
        text-align: left;
    }

    .AccountInfo h3 {
        color: #0d6efd;
        font-weight: 600;
        margin-bottom: 10px;
    }

    .AccountInfo hr {
        border-top: 2px solid #e9ecef;
        margin-bottom: 25px;
    }

    .AccountInfo p {
        margin-bottom: 18px;
    }

    .AccountInfo label,
    .AccountInfo span[id*="EmployeeNumber"],
    .AccountInfo span[id*="FirstName"],
    .AccountInfo span[id*="LastName"],
    .AccountInfo span[id*="MiddleInitial"],
    .AccountInfo span[id*="UserName"],
    .AccountInfo span[id*="Password"],
    .AccountInfo span[id*="Role"],
    .AccountInfo span[id*="Process"] {
        display: block;
        font-weight: 600;
        color: #495057;
        margin-bottom: 6px;
    }
/*
    .form-control {
        border: 1px solid #ced4da;
        border-radius: 8px;
        padding: 10px 12px;
        font-size: 14px;
        transition: all .3s ease;
    }*/

    .form-control:focus {
        border-color: #0d6efd;
        box-shadow: 0 0 0 0.2rem rgba(13,110,253,.25);
    }

    .failureNotification {
        font-size: 16px;
        font-weight: bold;
        margin-left: 5px;
    }

    .UpdateButton {
        text-align: center;
        margin-top: 30px;
    }

    .btn-default {
        background: #0d6efd;
        color: #fff !important;
        border: none;
        border-radius: 8px;
        padding: 12px 30px;
        font-size: 15px;
        font-weight: 600;
        transition: all .3s ease;
    }

    .btn-default:hover {
        background: #0b5ed7;
        transform: translateY(-2px);
        box-shadow: 0 5px 12px rgba(13,110,253,.35);
    }

    .AccountInfo table {
        width: 100%;
        background: #ededed;
    }

    .AccountInfo input[type="checkbox"] {
        margin-right: 5px;
    }

    .AccountInfo label {
        margin-right: 15px;
    }

    #cblProcess {
        background: #f8f9fa;
        border: 1px solid #dee2e6;
        border-radius: 8px;
        padding: 15px;
        align-items: center;        
    }

    .row {
        margin-top: 20px;
    }

    body {
        background: #f4f6f9;
    }
  /*  .inputfields{
        text-align: center;
        align-items: center;
    }*/
    .center-input {
        margin: 0 auto;
    }
    .title{
        text-align: center;
    }
</style>

    
        <%--<div class="col-md-12" align="center">--%>
            <div class="AccountInfo">
                <br />
                <h3 class="title">Please fill up all fields.</h3><hr />
                <div class="row">
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="EmployeeNumber" runat="server">Employee Number</asp:Label>        
                            <asp:TextBox ID="txtEmployeeNumber" runat="server" CssClass="form-control"/>
                        </p>
                    </div>
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="FirstName" runat="server">First Name</asp:Label>                
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"/>
                        </p>
                    </div>
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="LastName" runat="server">Last Name</asp:Label>                   
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control"/>
                        </p>
                    </div>

                </div>
                <div class="row">
                    
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="MiddleInitial" runat="server">Middle Initial</asp:Label>
                            <asp:TextBox ID="txtMiddleInitial" runat="server" CssClass="form-control"/>
                        </p>
                    </div>

                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="UpdatedBy" runat="server">Updated By</asp:Label>
                            <asp:TextBox ID="txtUpdatedBy" runat="server" CssClass="form-control" ReadOnly="True"/>
                        </p>
                    </div>
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="UpdatedDate" runat="server">Updated Date</asp:Label>
                            <asp:TextBox ID="txtUpdatedDate" runat="server" CssClass="form-control" ReadOnly="True"/>
                        </p>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="UserName" runat="server">Username</asp:Label>                 
                            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control"/>
                        </p>
                    </div>
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="Password" runat="server">Password</asp:Label>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"/>
                        </p>
                    </div>
                    <div class="col-md-4">
                        <p class="inputfields">
                            <asp:Label ID="Role" runat="server">Role</asp:Label>
                            <asp:DropDownList ID="ddRole"
                                runat="server"
                                CssClass="form-control center-input">
                                <asp:ListItem Text="GROUP LEADER" Value="GL"></asp:ListItem>
                                <asp:ListItem Text="PROCESS INCHARGE" Value="PI"></asp:ListItem>
                                <asp:ListItem Text="PROCESS DEPARTMENT MANAGER" Value="PDM"></asp:ListItem>
                                <asp:ListItem Text="PM / TE" Value="PM"></asp:ListItem>
                                <asp:ListItem Text="PM / TE SECTION MANAGER" Value="PMS"></asp:ListItem>
                                <asp:ListItem Text="PM / TE DEPARTMENT MANAGER" Value="PMD"></asp:ListItem>
                                <asp:ListItem Text="QUALITY CONTROL" Value="QC"></asp:ListItem>
                                <asp:ListItem Text="QUALITY CONTROL INCHARGE" Value="QCI"></asp:ListItem>
                                <asp:ListItem Text="QUALITY CONTROL MANAGER" Value="QCM"></asp:ListItem>
                            </asp:DropDownList>
                        </p>

                        <p class="inputfields">
                            <asp:Label ID="lblRole" runat="server" Visible="False"></asp:Label>
                        </p>
                    </div>
                </div>
                <p class="inputfields">
                    <asp:Label ID="Process" runat="server">Process</asp:Label>
                    <asp:CheckBoxList ID="cblProcess" runat="server" RepeatDirection="Horizontal" AutoPostBack="True">  
                        <asp:ListItem Text="CB" Value="|CB"></asp:ListItem>
                        <asp:ListItem Text="DC" Value="|DC"></asp:ListItem>
                        <asp:ListItem Text="DB" Value="|DB"></asp:ListItem>
                        <asp:ListItem Text="WB" Value="|WB"></asp:ListItem>
                        <asp:ListItem Text="MP" Value="|MP"></asp:ListItem>
                        <asp:ListItem Text="TC" Value="|TC"></asp:ListItem>
                        <asp:ListItem Text="PL" Value="|PL"></asp:ListItem>
                        <asp:ListItem Text="FL" Value="|FL"></asp:ListItem>
                        <asp:ListItem Text="FT" Value="|FT"></asp:ListItem>
                        <asp:ListItem Text="TP" Value="|TP"></asp:ListItem>
                        <asp:ListItem Text="SH" Value="|SH"></asp:ListItem>
                        <asp:ListItem Text="INSP" Value="|INSP"></asp:ListItem>
                        <asp:ListItem Text="QC" Value="|QC"></asp:ListItem>
                        <asp:ListItem Text="PID" Value="|PID"></asp:ListItem>
                        <asp:ListItem Text="TE" Value="|TE"></asp:ListItem>                      
                    </asp:CheckBoxList>
                </p>
                <p class="inputfields">
                    <asp:Label ID="lblProcess" runat="server" Visible="False"></asp:Label>
                </p>
                <p class="UpdateButton">
                    <asp:Button ID="UpdateButton" runat="server" CssClass="btn btn-default" 
                        CommandName="Update" Text="Update" 
                        OnClick="UpdateButton_Click"/>
                </p>
            </div>
       <%-- </div>--%>
    

</asp:Content>
