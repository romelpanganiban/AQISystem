<%@ Page Title="PM / TE Confirmation" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PMTEConfirmation.aspx.vb" Inherits="AQISystem.PMTEConfirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br /><br />
    <div class="container">
        <div class="row">
            <div class="col-lg-12">
                <div class="text-center">
                    <asp:Label ID="Label22" runat="server" Text="PM / TE Confirmation" Font-Size="X-Large"></asp:Label>
                </div>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="lbl" runat="server" Text="PM / TE Section Mgr."></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbPMTESection" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on PM / TE Section?')">-</asp:LinkButton>
                </div>
            </div>
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="Label1" runat="server" Text="PM / TE Department Mgr."></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbPMTEDepartment" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on PM / TE Department?')">-</asp:LinkButton>
                </div>
            </div>
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="Label2" runat="server" Text="View"></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbView" runat="server" CssClass="btn btn-warning btn-lg" width="150px">View</asp:LinkButton>
                </div>
            </div>
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="Label3" runat="server" Text="End"></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbEnd" runat="server" CssClass="btn btn-primary btn-lg" width="150px" OnClientClick="return confirm('Are you sure you want to end PM / TE Confirmation?')">End</asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
