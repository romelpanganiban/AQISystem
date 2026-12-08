<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="AQILedger.aspx.vb" Inherits="AQISystem.AQILedger" %>
<%@ Register assembly="DatePickerControl" namespace="DatePickerControl" tagprefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
   
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>

            .button {
  display: inline-block;
  padding: 15px 25px;
  font-size: 24px;
  cursor: pointer;
  text-align: center;
  text-decoration: none;
  outline: none;
  color: #fff;
  background-color: #4CAF50;
  border: none;
  border-radius: 15px;
  box-shadow: 0 9px #999;
}

.button:hover {background-color: #3e8e41}

.button:active {
  background-color: #3e8e41;
  box-shadow: 0 5px #666;
  transform: translateY(4px);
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

     <style>
    .rounded-button {
        display: inline-block;
        padding: 10px 20px;
        background-color: #4CAF50; /* Change the background color as needed */
        color: #fff; /* Change the text color as needed */
        border: none;
        text-align: center;
        text-decoration: none;
        font-size: 16px;
        cursor: pointer;
        border-top-left-radius: 10px;
        border-top-right-radius: 10px;
        transition: background-color 0.3s, height 0.3s, box-shadow 0.3s; /* Added box-shadow transition */
    }


    .rounded-button:hover {
        background-color: #45a049; /* Change the hover background color as needed */
        height: 40px; /* Increase the height on hover */
        box-shadow: 0px 0px 15px rgba(0, 0, 0, 0.6), 0px -5px 15px rgba(0, 0, 0, 0); /* Adjust box-shadow for hover */
    }
</style>
    <div class="col-md-12">
        <div class="col-md-8">
            <br />
            <div class="row">
                <div class="col-md-2">
                    <asp:Label ID="Label2" runat="server" Text="Request Type" Font-Bold="True" Font-Size="Medium"></asp:Label>
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlRequestType" runat="server" Height="30px" Width="200px">
                        <asp:ListItem>ALL</asp:ListItem>
                        <asp:ListItem>QC Approval</asp:ListItem>
                        <asp:ListItem>Process Incharge</asp:ListItem>
                        <asp:ListItem>Feedback</asp:ListItem>
                        <asp:ListItem>QC Final Approval</asp:ListItem>
                        <asp:ListItem>Done</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-7"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-4">
                    <asp:Label ID="Label1" runat="server" Text="Select Date" Font-Bold="True" Font-Size="Medium"></asp:Label>
                </div>
                <div class="col-md-8">
                    <row>
                        <div class="col-md-8">
                            <asp:Label ID="LabelFloor" runat="server" style="margin-left:23px" Text="Select Date" Font-Bold="True" Font-Size="Medium">Floor</asp:Label>
                            <asp:DropDownList ID="ddlFloor" runat="server" Height="30px" Width="200px">
                                <asp:ListItem>ALL</asp:ListItem>
                                <asp:ListItem>LSI1-1F</asp:ListItem>
                                <asp:ListItem>LSI1-2F</asp:ListItem>
                                <asp:ListItem>LSI1-3F</asp:ListItem>
                                <asp:ListItem>LSI2-1F</asp:ListItem>
                                <asp:ListItem>LSI2-2F</asp:ListItem>
                                <asp:ListItem>LSI2-3F</asp:ListItem>
                                <asp:ListItem>LSI3-1F</asp:ListItem>
                                <asp:ListItem>LSI3-2F</asp:ListItem>
                                <asp:ListItem>LSI3-3F</asp:ListItem>
                                <asp:ListItem>KIONIX</asp:ListItem>
                                <asp:ListItem>EDS</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </row>

                    <row>
                        <div class="col-md-8">
                            <asp:Label ID="LblProc" runat="server" Text="Select Date" Font-Bold="True" Font-Size="Medium">Process</asp:Label>
                            <asp:DropDownList ID="ddlProcess" runat="server" Height="30px" Width="200px">
                                <asp:ListItem>ALL</asp:ListItem>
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
                            </asp:DropDownList>
                        </div>
                    </row>
                    <row>
                        <div class="col-md-8">
                            <asp:Label ID="Label17" runat="server" style="margin-left:23px" Text="Select Date" Font-Bold="True" Font-Size="Medium">Lot Number</asp:Label>
                            
                            <asp:TextBox 
                                ID="txtSearch" 
                                runat="server" 
                                Height="30px" 
                                Width="200px"
                                placeholder="Search Lot Number"
                                AutoPostBack="True"
                                OnTextChanged="txtSearch_TextChanged">
                            </asp:TextBox>

                        </div>
                    </row>

                    
                </div>
            </div>
    
  

            <br />
            <div class="row">
                <div class="col-md-2">
                    <asp:Label ID="Label3" runat="server" Text="From" Font-Bold="True" Font-Size="Medium"></asp:Label>
                </div>
                <div class="col-md-4">
                    <cc1:DatePicker ID="dtpFrom" runat="server" Height="30px" Width="100%" />
                </div>
                <div class="col-md-6"></div>
            </div>
            <div class="row">
                <div class="col-md-2">
                    <asp:Label ID="Label4" runat="server" Text="To" Font-Bold="True" Font-Size="Medium"></asp:Label>
                </div>
                <div class="col-md-4">
                    <cc1:DatePicker ID="dtpTo" runat="server" Height="30px" Width="100%" />
                </div>
                <div class="col-md-6"></div>
            </div>
            <div class="row">
                <div class="col-md-2"></div>
                <div class="col-md-2">
                    <asp:LinkButton ID="btnSearch" runat="server" CssClass="btn btn-success btn-lg" Width="190px">Search</asp:LinkButton>


                </div>
                <div class="col-md-2">
                    <asp:LinkButton ID="btnDownload" runat="server" CssClass="btn btn-primary btn-lg" Width="190px">Download</asp:LinkButton>
                </div>
                <div class="col-md-6"></div>
            </div>
        </div>
       
    </div>
    
    <br />
    <div class=" shadow card w-auto">
        <br />
        <div class="row">
            <div class="col">

                 <asp:GridView ID="dgvRequest" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="custom-gridview" Font-Size="Small" Height="223px" OnPageIndexChanging="dgvRequest_OnPageIndexChanging" OnRowCommand="dgvRequest_RowCommand" PagerStyle-CssClass="pagination-ys" PageSize="10" Width="100%">
                    <AlternatingRowStyle BackColor="#D8F1E4" />
                    <Columns>

                        <asp:TemplateField>
                            <ItemTemplate>
                                <div class="btn-group">
                                    <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Supporting Docs<span class="caret"></span>
                                    </button>
                                    <ul class="dropdown-menu">
                                    <li><asp:LinkButton ID="LotTreatmentForms" Text="Lot Treatment" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="LotTreatmentForms"></asp:LinkButton></li>
                                    <li><asp:LinkButton ID="FourMForms" Text="4 M" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="4MForms"></asp:LinkButton></li>
                                   </ul>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <%-- <asp:BoundField DataField="ControlNumber" HeaderText="Control Number" />
                        <asp:BoundField DataField="OCCase" HeaderText="Occurence Case" />
                        <asp:BoundField DataField="Package" HeaderText="Package Name" />
                        <asp:BoundField DataField="Device" HeaderText="Device Name" />
                        <asp:BoundField DataField="LotNumber" HeaderText="Lot Number" />
                        <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                        <asp:BoundField DataField="OccCause" HeaderText="Occurence Cause" />
                        <asp:BoundField DataField="CountOccCause" HeaderText="Counter Occurence Cause" />
                        <asp:BoundField DataField="OutCause" HeaderText="Out Cause" />
                        <asp:BoundField DataField="CoutOutCause" HeaderText="Counter Out Cause" />
                        <asp:BoundField DataField="IssuedBy" HeaderText="Issued By" />
                        <asp:BoundField DataField="temporaryaction" HeaderText="Teporary Action" />
                        <asp:BoundField DataField="LOT TREATMENT" HeaderText="Lot Treatment" />
                        --%>
                         <asp:BoundField DataField="Location" HeaderText="Location"  />
                         <asp:BoundField DataField="DateAdded" HeaderText="Issuance Date"/> <%--added by 13486--%>
                         <asp:BoundField DataField="OccDate" HeaderText="Occurrence Date" />
                         <asp:BoundField DataField="ControlNumber" HeaderText="Control Number" />
                         <asp:BoundField DataField="FPProcess" HeaderText="Feedback Process"/>  <%--added by 13486--%>
                         <asp:BoundField DataField="FPMachine" HeaderText="Feedback Process Machine"/> <%--added by 13486--%>
                         <asp:BoundField DataField="OCCase" HeaderText="Defect Name" /> <%--added by 13486--%>
                         <asp:BoundField DataField="DefectMode" HeaderText="Defect Mode" /> <%--added by 13486--%>
                         <asp:BoundField DataField="Package" HeaderText="Package Name" />
                         <asp:BoundField DataField="Device" HeaderText="Device Name" />
                         <asp:BoundField DataField="LotNumber" HeaderText="Lot Number" />
                         <asp:BoundField DataField="Rank" HeaderText="Device Rank"/>  <%--added by 1348xc6--%>
                         <asp:BoundField DataField="ORN" HeaderText="Occurance Rate - N" />  <%--added by 13486--%>
                         <asp:BoundField DataField="ORPn" HeaderText="Occurance Rate - PN" />  <%--added by 13486--%>
                         <asp:BoundField DataField="OccurrenceRatePercent" HeaderText="Occurrence Rate (P%)" /> <%--added by 13486--%>
                         <%--<asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />--%>
                         <asp:BoundField DataField="DPProcess" HeaderText="Discovery Process" /> <%--added by 13486--%>
                         <asp:BoundField DataField="DetectCategory" HeaderText="Detection Category" /> <%--added by 13486--%>
                         <asp:BoundField DataField="Treatment" HeaderText="AQI Status - Treatment" /> <%--added by 13486--%>
                         <asp:BoundField DataField="4M ANALYSIS" HeaderText="AQI Status - 4M ANALYSIS" /> <%--added by 13486--%>
                            
                    </Columns>
                    <HeaderStyle BackColor="#339966" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                    <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>
            </div>
        </div>
    </div>
    <%--4M ANALYSIS ATTACHMENT--%>
    <div class="container">
        <asp:Button ID="btnFourM" runat="server" Style="font-family: 'Segoe UI'; font-size: medium; display: none" Text="Add" Width="150px" Height="90px" />
        <asp:ModalPopupExtender ID="MPEFourMForms" runat="server" TargetControlID="btnFourM" PopupControlID="MPEFourM" BackgroundCssClass="ModalBackground">
        </asp:ModalPopupExtender>
        <asp:Panel ID="MPEFourM" runat="server" Height="550px" Style="border: 2px solid Green; display: none; background-color: #FFFFFF; padding-top: 10px; padding-left: 10px; padding-right: 10px" Width="500px">
            <div class="row">
                <div class="col-md-12 text-center">
                    <asp:Label ID="lblControlNo4M" runat="server" Text="Control Number" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black"></asp:Label>
                </div>
            </div>
            <br />
            <%--Occurence Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label11" runat="server" Text="Occurence Cause" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkOccCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel1" runat="server" Height="5px"></asp:Panel>
            <%--Countermeaseure for Occurence Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label12" runat="server" Text="Countermeaseure for Occurence Cause" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkCOccCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <br /> 
            <%--Outflow Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label13" runat="server" Text="Outflow Cause" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkOutCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel2" runat="server" Height="5px"></asp:Panel>
            <%--Countermeaseure for Outflow Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label14" runat="server" Text="Countermeaseure for Outflow Cause" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkCOutCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
            <asp:Panel ID="Panel10" runat="server" Height="5px"></asp:Panel>
             <%--Lot Slip--%>
             <div class="row">
                 <div class="col-md-9">
                     <asp:Label ID="Label18" runat="server" Text="Lot Slip" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                 </div>
                 <div class="col-md-3 align-self-end">
                     <asp:LinkButton ID="btnlSlip" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                 </div>
             </div> 
           <asp:Panel ID="Panel11" runat="server" Height="5px"></asp:Panel>
             <%--Work Record--%>
                <div class="row">
                 <div class="col-md-9">
                     <asp:Label ID="Label19" runat="server" Text="Work Record" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                 </div>
                 <div class="col-md-3 align-self-end">
                     <asp:LinkButton ID="LinkButton2" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                 </div>
             </div>
          <asp:Panel ID="Panel12" runat="server" Height="5px"></asp:Panel>
             <%--PM Records--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label20" runat="server" Text="PM Records" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
         <asp:Panel ID="Panel13" runat="server" Height="5px"></asp:Panel>
             <%--Inspection Record--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label21" runat="server" Text="Inspection Record" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="LinkButton3" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
         <asp:Panel ID="Panel14" runat="server" Height="5px"></asp:Panel>
             <%--Defect Analysis Sheet--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label22" runat="server" Text="Defect Analysis Sheet" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="LinkButton4" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
         <asp:Panel ID="Panel15" runat="server" Height="5px"></asp:Panel>
            <%--Exit Button--%>
            <div class="row">
                <div class="col-md-9">
                </div>
                <div class="col-md-3 align-self-end">
                  <asp:LinkButton ID="lnkExit4M" runat="server" CssClass="btn btn-danger btn-sm" Width="100px">Exit</asp:LinkButton>
                </div>
            </div>
        </asp:Panel>
    </div>
    <%--LOT TREATMENT ATTACHMENT--%>
    <div class="container">
        <asp:Button ID="btnLotTreat" runat="server" Style="font-family: 'Segoe UI'; font-size: medium; display: none" Text="Add" Width="150px" Height="90px" />
        <asp:ModalPopupExtender ID="MPELotTreatmentForms" runat="server" TargetControlID="btnLotTreat" PopupControlID="MPELotTreatment" BackgroundCssClass="ModalBackground">
        </asp:ModalPopupExtender>
        <asp:Panel ID="MPELotTreatment" runat="server" Height="360px" Style="border: 2px solid Green; display: none; background-color: #FFFFFF; padding-top: 10px; padding-left: 10px; padding-right: 10px" Width="370px">
            <div class="row">
                <div class="col-md-12 text-center">
                    <asp:Label ID="lblControlNo" runat="server" Text="Control Number" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black"></asp:Label>
                </div>
            </div>
            <br />
            <%--Recording Document--%>
            <div class="row">
                <div class="col-md-8">
                    <asp:Label ID="Label15" runat="server" Text="Recording Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkRDDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel3" runat="server" Height="5px"></asp:Panel>
            <%--Others 1 Document--%>
            <div class="row">
                <div class="col-md-8">
                    <asp:Label ID="Label5" runat="server" Text="Others 1 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkOthers1Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
            <asp:Panel ID="Panel4" runat="server" Height="5px"></asp:Panel>
            <%--Others 2 Document--%>
            <div class="row">
                <div class="col-md-8">
                    <asp:Label ID="Label6" runat="server" Text="Others 2 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkOthers2Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel5" runat="server" Height="5px"></asp:Panel>
            <%--Others 3 Document--%>
            <div class="row">
                <div class="col-md-8">
                    <asp:Label ID="Label7" runat="server" Text="Others 3 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkOthers3Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel6" runat="server" Height="5px"></asp:Panel>
            <%--Others 4 Document--%>
            <div class="row">
                <div class="col-md-8">
                    <asp:Label ID="Label8" runat="server" Text="Others 4 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkOthers4Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel7" runat="server" Height="5px"></asp:Panel>
            <%--Others 5 Document--%>
            <div class="row">
                <div class="col-md-8">
                    <asp:Label ID="Label9" runat="server" Text="Others 5 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkOthers5Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel8" runat="server" Height="5px"></asp:Panel>
            <%--Reliability--%>
            <div class="row">
                <div class="col-md-8 ">
                    <asp:Label ID="Label10" runat="server" Text="Reliability" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-4 align-self-end">
                    <asp:LinkButton ID="lnkReliability" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <br />
            <%--Exit Button--%>
            <div class="row">
                <div class="col-md-8">
                </div>
                <div class="col-md-4 align-self-end">
                  <asp:LinkButton ID="lnkExit" runat="server" CssClass="btn btn-danger btn-sm" Width="100px">Exit</asp:LinkButton>
                </div>
            </div>
        </asp:Panel>
    </div>
    <asp:Button ID="ButtonTemp" runat="server" Style="font-family: 'Segoe UI'; font-size: medium; display: none" Text="Add" Width="93px" Height="33px" />
     <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server" TargetControlID="ButtonTemp" PopupControlID="ModalPanel"
        BackgroundCssClass="ModalBackground">
    </asp:ModalPopupExtender>
    <asp:Panel ID="ModalPanel" runat="server" Height="130px" Style="border: 2px solid Green; display: none; background-color: #FFFFFF; padding-top: 10px; padding-left: 10px; padding-right: 10px" Width="220px">
        <center>
         <table border="0">
             <tr>
                <td ></td>
                <td class="text-center">
                   <asp:Image ID="Image1" runat="server" Height="36px" ImageUrl="~/pictures/deletedemail.png" ImageAlign="Middle" Width="36px" />            
                </td>
                <td ></td>
            </tr> 
             <tr>
                <td ></td>
                <td class="text-center">
                     <b><asp:Label ID="LabelText" runat="server" Text="No attachement available!" ></asp:Label></b>              
                </td>
                <td ></td>
            </tr>    
               <tr>
                       <td ></td>
                       <td ></td>
                       <td ></td>
               </tr>  
              <tr>
                       <td ></td>
                       <td ></td>
                       <td ></td>
               </tr>        
              <tr>
                <td ></td>                
                   <td class="text-center">
                       <asp:Button ID="btnExitLotTreatment" CssClass="btn btn-default" runat="server" Style="font-family: 'Segoe UI'; font-size: medium" Text="Ok" Width="112px" />              
                   </td>                
                <td ></td>
            </tr>    
        </table>
            </center>
    </asp:Panel>

    <asp:Button ID="ButtonTemp4M" runat="server" Style="font-family: 'Segoe UI'; font-size: medium; display: none" Text="Add" Width="93px" Height="33px" />
     <asp:ModalPopupExtender ID="MPE4M" runat="server" TargetControlID="ButtonTemp4M" PopupControlID="ModalPanel"
        BackgroundCssClass="ModalBackground">
    </asp:ModalPopupExtender>
    <asp:Panel ID="Panel9" runat="server" Height="130px" Style="border: 2px solid Green; display: none; background-color: #FFFFFF; padding-top: 10px; padding-left: 10px; padding-right: 10px" Width="220px">
        <center>
         <table border="0">
             <tr>
                <td ></td>
                <td class="text-center">
                   <asp:Image ID="Image2" runat="server" Height="36px" ImageUrl="~/pictures/deletedemail.png" ImageAlign="Middle" Width="36px" />            
                </td>
                <td ></td>
            </tr> 
             <tr>
                <td ></td>
                <td class="text-center">
                     <b><asp:Label ID="Label16" runat="server" Text="No attachement available!" ></asp:Label></b>              
                </td>
                <td ></td>
            </tr>    
               <tr>
                       <td ></td>
                       <td ></td>
                       <td ></td>
               </tr>  
              <tr>
                       <td ></td>
                       <td ></td>
                       <td ></td>
               </tr>        
              <tr>
                <td ></td>                
                   <td class="text-center">
                       <asp:Button ID="btnExit4M" CssClass="btn btn-default" runat="server" Style="font-family: 'Segoe UI'; font-size: medium" Text="Ok" Width="112px" />              
                   </td>                
                <td ></td>
            </tr>    
        </table>
            </center>
    </asp:Panel>
</asp:Content>