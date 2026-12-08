<%@ Page Title="4M Confirmation" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FourMConfirmation.aspx.vb" Inherits="AQISystem.FourMConfirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br /><br />
    <div class="container">
        <div class="row">
            <div class="col-lg-12">
                <div class="text-center">
                    <asp:Label ID="Label22" runat="server" Text="4M Confirmation" Font-Size="XX-Large"></asp:Label>
                </div>
            </div>
        </div>
        <br /><br /><br />
        <div class="row" style="text-align: center">
            <asp:Label ID="lbl0" runat="server" Text="PM / TE" Font-Size="X-Large"></asp:Label>
        </div>
        <div class="row" style="text-align: center">
            <div class="col-lg-6">
                <asp:Label ID="Label7" runat="server" Text="Section Manager" Font-Size="Large"></asp:Label>
            </div>
            <div class="col-lg-6">
                <asp:Label ID="Label8" runat="server" Text="Department Manager" Font-Size="Large"></asp:Label>
            </div>
        </div>
        <div class="row" style="text-align: center">
            <div class="col-lg-6">
                <asp:LinkButton ID="lbPMTESection" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on PM/TE Section?')">-</asp:LinkButton>
            </div>
            <div class="col-lg-6">
                <asp:LinkButton ID="lbPMTEDept" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on PM/TE Department?')">-</asp:LinkButton>
            </div>
        </div>
        <br /><br /><br />
        <div class="row" style="text-align: center">
            <asp:Label ID="Label4" runat="server" Text="PD" Font-Size="X-Large"></asp:Label>
        </div>
        <div class="row" style="text-align: center">
            <div class="col-lg-6">
                <asp:Label ID="Label5" runat="server" Text="Process In-charge" Font-Size="Large"></asp:Label>
            </div>
            <div class="col-lg-6">
                <asp:Label ID="Label6" runat="server" Text="Department Manager" Font-Size="Large"></asp:Label>
            </div>
        </div>
        <div class="row" style="text-align: center">
            <div class="col-lg-6">
                <asp:LinkButton ID="lbProcess" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on Process In-charge?')">-</asp:LinkButton>
            </div>
            <div class="col-lg-6">
                <asp:LinkButton ID="lbProcessDept" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on Process Department Manager?')">-</asp:LinkButton>
            </div>
        </div>
        <br /><br /><br />
        <div class="row" style="text-align: center">
            <asp:Label ID="Label9" runat="server" Text="QC" Font-Size="X-Large" Visible="False"></asp:Label>
        </div>
        <div class="row" style="text-align: center">  
             <div class="col-lg-6">
                <asp:Label ID="Label10" runat="server" Text="QC In-Charge" Font-Size="Large" Visible="False"></asp:Label>
            </div>
            <div class="col-lg-6">
                <asp:Label ID="Label11" runat="server" Text="QC Manager" Font-Size="Large" Visible="False"></asp:Label>
            </div>
        </div>
        <div class="row" style="text-align: center">
            <div class="col-lg-6">
                <asp:LinkButton ID="lbQCIncharge" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on QC In-charge?')" Visible="False">-</asp:LinkButton>
            </div>
         
            <div class="col-lg-6">            
                <asp:LinkButton ID="lbQCManager" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on QC Manager?')" Visible="False">-</asp:LinkButton>
            </div>
        </div>
        
        <br /><br />
        <div class="row" style="text-align: center">
            <div class="col-lg-12" style="text-align: center">
                <asp:LinkButton ID="lbView" runat="server" CssClass="btn btn-warning btn-lg" width="150px">View</asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
