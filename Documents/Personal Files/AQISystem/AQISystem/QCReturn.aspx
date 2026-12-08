<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="QCReturn.aspx.vb" Inherits="AQISystem.QCReturn" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <div class="container">
        <div class="row">
            <div class="col-lg-12">
                <div class="text-center">
                    <asp:Label ID="Label1" runat="server" Text="QC Return Form" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                </div>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-lg-12">
                <div class="text-center">
                    <asp:Label ID="Label2" runat="server" Text="Remarks" Font-Bold="True" Font-Size="Medium"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtRemarks" runat="server" Height="50px" TextMode="MultiLine" Width="250px"></asp:TextBox>
                    <br />
                    <br />
                    <asp:CheckBoxList ID="cblReturn" runat="server" RepeatDirection="Horizontal" Width="100%">
                        <asp:ListItem>Lot Treatment</asp:ListItem>
                        <asp:ListItem>4M Analysis</asp:ListItem>
                    </asp:CheckBoxList>
                    <br />
                    <br />
                    <asp:Button ID="btnReturn" runat="server" Text="Return to Feedback Process" CssClass="btn btn-primary btn-sm" Width="200px"  OnClientClick="return confirm('Are you sure you want to return to Feedback Process?')"/>
                </div>
            </div>
        </div>
    </div>
    <br />
</asp:Content>
