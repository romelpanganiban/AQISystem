<%@ Page Title="Lot Treatment Confirmation" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="LotTreatmentConfirmation.aspx.vb" Inherits="AQISystem.LotTreatmentConfirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br /><br />
    <div class="container">
        <div class="row">
            <div class="col-lg-12">
                <div class="text-center">
                    <asp:Label ID="Label22" runat="server" Text="Lot Treatment Confirmation" Font-Size="X-Large"></asp:Label>
                </div>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="lbl" runat="server" Text="Process Incharge"></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbProcess" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on Process In-charge?')">-</asp:LinkButton>
                </div>
            </div>
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="Label1" runat="server" Text="QC Incharge"></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbQCIncharge" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on QC In-charge?')">-</asp:LinkButton>
                </div>
            </div>
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="Label3" runat="server" Text="QC Manager"></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbQCManager" runat="server" CssClass="btn btn-success btn-lg" width="150px" OnClientClick="return confirm('Do you want to stamp on QC Manager?')">-</asp:LinkButton>
                </div>
            </div>
            <div class="col-lg-3">
                <div class="text-center">
                    <asp:Label ID="Label2" runat="server" Text="View"></asp:Label>
                    <br />
                    <asp:LinkButton ID="lbView" runat="server" CssClass="btn btn-warning btn-lg" width="150px">View</asp:LinkButton>
                </div>
            </div>

                        <div runat="server" id="tblSorting">
                <table class="nav-justified">
    <tr>
        <td class="auto-style63"></td>
        <td class="auto-style81"><strong>
            <asp:Label ID="lblLotNumber26" runat="server">Sorting</asp:Label>
            </strong></td>
        <td class="auto-style77"><strong>
            <asp:Label ID="lblLotNumber27" runat="server">N</asp:Label>
            </strong></td>
        <td class="auto-style87">
            <asp:TextBox ID="txtN" runat="server" TextMode="Number" Width="150px"></asp:TextBox>
        </td>
        <td class="auto-style82"><strong>
            <asp:Label ID="lblLotNumber28" runat="server">Pn</asp:Label>
            </strong></td>
        <td class="auto-style80">
            <asp:TextBox ID="txtPn" runat="server" TextMode="Number" Width="100px"></asp:TextBox>
        </td>
        <td>
            <asp:RadioButtonList ID="rbSorting" runat="server" RepeatDirection="Horizontal" Width="100px">
                <asp:ListItem>OK</asp:ListItem>
                <asp:ListItem>NG</asp:ListItem>
            </asp:RadioButtonList>
        </td>
    </tr>
</table>
        </div>
    </div>
</asp:Content>
