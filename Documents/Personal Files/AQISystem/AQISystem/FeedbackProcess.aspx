<%@ Page Title="Feedback Process" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FeedbackProcess.aspx.vb" Inherits="AQISystem.FeedbackProcess" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style type="text/css">
        .auto-style4 {
        font-family: "Century Gothic";
        font-size: xx-large;
        }
        .modalBackGround
        {
            background-color:black;
            opacity:0.6;
        }
    </style>

    <style type="text/css">
    .custom-gridview {
        border-collapse: collapse;
        white-space: nowrap;
    }
    .custom-gridview th, .custom-gridview td {
        border: 1px solid white;
        padding: 8px; /* Adjust padding as needed */
    }
    .custom-gridview .pager {
        border: none; /* Remove border for pager */
    }
    </style>

    <style>
        .rounded-top {
    border-radius: 10px 10px 0 0; /* 10px for the top-left and top-right corners */
}
    </style>

    <style>
       .pagination-ys {
    /*display: inline-block;*/
    padding-left: 0;
    margin: 20px 0;
    border-radius: 4px;
}

.pagination-ys table > tbody > tr > td {
    display: inline;
}

.pagination-ys table > tbody > tr > td > a,
.pagination-ys table > tbody > tr > td > span {
    position: relative;
    float: left;
    padding: 8px 12px;
    line-height: 1.42857143;
    text-decoration: none;
    color: #dd4814;
    background-color: #ffffff;
    border: 1px solid #dddddd;
    margin-left: -1px;
}

.pagination-ys table > tbody > tr > td > span {
    position: relative;
    float: left;
    padding: 8px 12px;
    line-height: 1.42857143;
    text-decoration: none;    
    margin-left: -1px;
    z-index: 2;
    color: #aea79f;
    background-color: #f5f5f5;
    border-color: #dddddd;
    cursor: default;
}

.pagination-ys table > tbody > tr > td:first-child > a,
.pagination-ys table > tbody > tr > td:first-child > span {
    margin-left: 0;
    border-bottom-left-radius: 4px;
    border-top-left-radius: 4px;
}

.pagination-ys table > tbody > tr > td:last-child > a,
.pagination-ys table > tbody > tr > td:last-child > span {
    border-bottom-right-radius: 4px;
    border-top-right-radius: 4px;
}

.pagination-ys table > tbody > tr > td > a:hover,
.pagination-ys table > tbody > tr > td > span:hover,
.pagination-ys table > tbody > tr > td > a:focus,
.pagination-ys table > tbody > tr > td > span:focus {
    color: #97310e;
    background-color: #eeeeee;
    border-color: #dddddd;
}
 </style>
    
    <asp:Panel ID="Panel1" runat="server" Width="100%">
    <br />
        <div class="container">
            <div class="row">
                <div class="col-sm-4"></div>
                <div class="col-sm-2">
                    <asp:Label ID="Label7" runat="server" Text="Lot No :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-2">
                    <asp:Label ID="lblLotNo" runat="server" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-4"></div>
            </div>
            <div class="row">
                <div class="col-sm-4"></div>
                <div class="col-sm-2">
                    <asp:Label ID="Label3" runat="server" Text="Machine No :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-2">
                    <asp:Label ID="lblMachineNo" runat="server" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-4"></div>
            </div>
            <div class="row">
                <div class="col-sm-4"></div>
                <div class="col-sm-2">
                    <asp:Label ID="Label4" runat="server" Text="Process :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-2">
                    <asp:Label ID="lblProcess" runat="server" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-4"></div>
            </div>
            <div class="row">
                <div class="col-sm-4"></div>
                <div class="col-sm-1">
                    <asp:Label ID="Label2" runat="server" Text="+ Lots :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-1">
                    <asp:TextBox ID="txtPlusLots" runat="server" Width="100%" Font-Size="Large" TextMode="Number" max="999" min="0" oninput="validity.valid||(value='1');">0</asp:TextBox>
                </div>
                <div class="col-sm-1">
                    <asp:Label ID="Label5" runat="server" Text="- Lots :" Font-Size="Large"></asp:Label> 
                </div>
                <div class="col-sm-1">
                    <asp:TextBox ID="txtMinusLots" runat="server" Width="100%" Font-Size="Large" TextMode="Number" max="999" min="0" oninput="validity.valid||(value='1');">0</asp:TextBox>
                </div>
                <div class="col-sm-4"></div>
            </div>
            <br />
            <div class="row">
                <div class="text-center">
                    <asp:Label ID="Label1" runat="server" Font-Size="X-Large" Text="Lot Summary"></asp:Label>
                    <br />
                    <asp:Label ID="lblFeedbackProcess" runat="server" CssClass="auto-style4" Text="Feedback Process :" Font-Size="Small" ForeColor="#339933"></asp:Label>
                </div>
            </div>
        </div>
        <br />
        <div class="">
            <div class="row">
                <div class="col-lg-12">
               

                    <asp:GridView ID="dgvAffectedLots" runat="server" DataKeyNames="MachineNo,Assylotno,ProcessName" AutoGenerateColumns="False" CssClass="custom-gridview" Font-Size="Small"   PagerStyle-CssClass="pagination-ys"  Width="100%" >
                    <AlternatingRowStyle BackColor="#D8F1E4" />
                    <Columns>
                       <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSelect" Text="Select" CssClass="btn btn-success" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Select"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="MachineNo" HeaderText="Machine Number" />
                                <asp:BoundField DataField="ProcessName" HeaderText="Process" />
                                <asp:BoundField DataField="Assylotno" HeaderText="Lot Number" />
                                <asp:BoundField DataField="TYPe_name" HeaderText="Package Name" />
                                <asp:BoundField DataField="Rohm_model_name" HeaderText="Device Name" />
                                <asp:BoundField DataField="Passchips" HeaderText="Good Quantity" />
                                <asp:BoundField DataField="Failchips" HeaderText="NG Quantity" />
                    </Columns>
                    <HeaderStyle BackColor="#339966" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                    <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>
                </div>
            </div>
            <br />
            <br />
        </div>
    </asp:Panel>
    <asp:Label ID="Label9" runat="server" Text=""></asp:Label>
    <ajaxToolkit:ModalPopupExtender ID="ModalAffectedLots" BackgroundCssClass="modalBackGround" TargetControlID="Label9" PopupControlID="modalAFL" runat="server">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel ID="modalAFL" runat="server" Width="1200px">
        <div style="background-color:black; color:white; padding:2px;" class="text-center">
            <strong>
            <asp:Label ID="lblLotNumber18" runat="server" Font-Size="X-Large">Affected Lots</asp:Label>
            </strong>
        </div>
        <div style="background-color:white;">
            <div class="row">
                <div class="col-lg-12">
                    <asp:GridView ID="dgvAffectedLotsInMachine" runat="server" Width="100%" 
                        AutoGenerateColumns="False"
                        Font-Size="Small" DataKeyNames="Startdate,TYPe_name,Rohm_model_name,Assylotno">
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                        <Columns>
                            <asp:BoundField DataField="MachineNo" HeaderText="Machine Number" />
                            <asp:BoundField DataField="ProcessName" HeaderText="Process" />
                            <asp:BoundField DataField="Assylotno" HeaderText="Lot Number" />
                            <asp:BoundField DataField="TYPe_name" HeaderText="Package Name" />
                            <asp:BoundField DataField="Rohm_model_name" HeaderText="Device Name" />
                            <asp:BoundField DataField="Passchips" HeaderText="Good Quantity" />
                            <asp:BoundField DataField="Failchips" HeaderText="NG Quantity" />
                            <asp:BoundField DataField="Startdate" HeaderText="End Date" />
                        </Columns>
                        <HeaderStyle BackColor="Black" ForeColor="White" HorizontalAlign="Justify" 
                            VerticalAlign="Middle" />
                    </asp:GridView>
                </div>
            </div>
        </div>
        <div style="background-color:black; color:white; padding:2px;" class="text-center">
            <asp:Button ID="btnLotTreatment" runat="server" CssClass="btn btn-lg btn-primary" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="Lot Treatment" Width="200px"/>
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-lg btn-danger" OnClientClick="return confirm('Discard selection?')" Text="Cancel" Width="200px" />
        </div>
    </asp:Panel>
</asp:Content>
