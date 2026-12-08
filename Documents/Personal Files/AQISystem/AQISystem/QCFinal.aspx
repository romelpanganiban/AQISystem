<%@ Page Title="QC Final Approval" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="QCFinal.aspx.vb" Inherits="AQISystem.QCFinal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <div class="container">
        <div class="col-lg-12" style="text-align: center">
            <asp:Label ID="Label1" runat="server" Text="QC Approval" Font-Size="X-Large"></asp:Label>
            <br />
        </div>
        <div class="row">
            <div class="col-lg-3" style="text-align: center">
                <asp:Label ID="Label2" runat="server" Text="QC Incharge" Font-Size="Large"></asp:Label><br />
                <asp:Button ID="btnQCIncharge" runat="server" Text="-" CssClass="btn btn-warning btn-lg" Width="80px"  OnClientClick="return confirm('Are you sure you want to update QC Incharge?')" Enabled="True"/>
            </div>
            <div class="col-lg-3" style="text-align: center">
                <asp:Label ID="Label3" runat="server" Text="QC Manager" Font-Size="Large"></asp:Label><br />
                <asp:Button ID="btnQCManager" runat="server" Text="-" CssClass="btn btn-warning btn-lg" Width="80px"  OnClientClick="return confirm('Are you sure you want to update QC Manager?')" Enabled="True"/>
            &nbsp;</div>
            <div class="col-lg-3" style="text-align: center">
                <asp:Label ID="Label4" runat="server" Text="View" Font-Size="Large"></asp:Label><br />
                <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-primary btn-lg" Width="80px" />
            </div>
            <div class="col-lg-3" style="text-align: center">
                <asp:Label ID="Label5" runat="server" Text="End" Font-Size="Large"></asp:Label><br />
                <asp:Button ID="btnEnd" runat="server" Text="End" CssClass="btn btn-success btn-lg" Width="80px" OnClientClick="return confirm('Are you sure you want to end this request?')"/>
            </div>
        </div>
        <br />
        <%--Buttons--%>
        <div class="row">
            <div class="col-lg-3" style="text-align: center">
            </div>
            <div class="col-lg-3" style="text-align: center">
                
            </div>
            <div class="col-lg-3" style="text-align: center">
                
            </div>
             <div class="col-lg-3" style="text-align: center">
                
            </div>
        </div>
    </div>
</asp:Content>
