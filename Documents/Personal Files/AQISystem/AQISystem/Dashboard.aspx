<%@ Page Title="Dashboard" Language="vb"  MasterPageFile="~/Site.Master" CodeBehind="Dashboard.aspx.vb" Inherits="AQISystem.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
      <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

    <br />
    <asp:LinkButton ID="btnRequest" runat="server" CssClass="btn btn-success btn-lg" Width="150px">Request</asp:LinkButton>
    &nbsp
    <asp:LinkButton ID="btnMultipleRequest" runat="server" CssClass="btn btn-warning btn-lg" >Multiple Request</asp:LinkButton>
    <br />
    <br />
    <ul class="nav nav-tabs" style ="display:none">
        <li class="nav-item">
            <a href="#QCA" class="nav-link bg-primary text-white" role="tab" data-toggle="tab">QC Treatment Instruction</a>
        </li>
        <li class="nav-item">
            <a href="#PIC" class="nav-link bg-primary text-white active" role="tab" data-toggle="tab">Process Incharge Confirmation</a>
        </li>
        <li class="nav-item">
            <a href="#FP" class="nav-link bg-primary text-white" role="tab" data-toggle="tab" style="left: 0px; top: 0px; margin-top: 0px">Feedback Process</a>
        </li>
            <%--added by 13486--%>
        <li class="nav-item">
            <a href="#QCFA" class="nav-link bg-primary text-white" role="tab" data-toggle="tab">QC Final Approval</a>
        </li>
    </ul>
    <%--added by 13486--%>     <div >
&nbsp;&nbsp;  <asp:Button ID="btnqctreatment"  runat="server" CssClass="rounded-button" BackColor="#333399" BorderStyle="None" Font-Bold="True" Font-Names="Century Gothic" ForeColor="White" Height="49px" Text="QC Treatment Instruction" Width="265px" Font-Size="Medium" />
         
    &nbsp;<asp:Button ID="btnprocessincharge"  runat="server" CssClass="rounded-button" BackColor="#339966" BorderStyle="None" Font-Bold="True" Font-Names="Century Gothic" ForeColor="White" Height="49px" Text="Process Incharge Confirmation" Width="403px" Font-Size="Medium" />
&nbsp;<asp:Button ID="btnfeedbackprocess" runat="server" CssClass="rounded-button" BackColor="#FF914C" BorderStyle="None" Font-Bold="True" Font-Names="Century Gothic" ForeColor="White" Height="49px" Text="AQI Process" Width="215px" Font-Size="Medium" />
    &nbsp;<asp:Button ID="btnqcfinalapproval"  runat="server" CssClass="rounded-button" BackColor="#6666FF" BorderStyle="None" Font-Bold="True" Font-Names="Century Gothic" ForeColor="White" Height="49px" Text="QC Final Approval" Width="215px" Font-Size="Medium" />
              &nbsp;<asp:Button ID="btnCloseds"  runat="server" CssClass="rounded-button" BackColor="#FFFFF" BorderStyle="None" Font-Bold="True" Font-Names="Century Gothic" ForeColor="Black" Height="49px" Text="Closed" Width="215px" Font-Size="Medium" />
         &nbsp;<asp:Button ID="btnQCApproveList"  runat="server" CssClass="rounded-button" BackColor="#FFFFF" BorderStyle="None" Font-Bold="True" Font-Names="Century Gothic" ForeColor="Black" Height="49px" Text="QC Approval List" Width="215px" Font-Size="Medium" />
   
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        </div>
    <div style="display:none">
<asp:LinkButton ID="btn1" runat="server" CssClass="rounded-button" BackColor="#333399">btn1</asp:LinkButton> &nbsp;
        <asp:LinkButton ID="LinkButton1" runat="server" CssClass="rounded-button" BackColor="">btn1</asp:LinkButton> &nbsp;
        <asp:LinkButton ID="LinkButton2" runat="server" CssClass="rounded-button" BackColor="#FF914C">btn1</asp:LinkButton> &nbsp;
        <asp:LinkButton ID="LinkButton3" runat="server" CssClass="rounded-button" BackColor="#6666FF">btn1</asp:LinkButton> 

    </div>

      <div>

        <asp:Panel ID="pnl_processincharge" runat="server"  Visible="False" BorderColor="#339966" BorderStyle="Solid">
             <div style="display :none">
                <asp:Label ID="Label8" runat="server" Text="Process:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cbprocessPIC" runat="server" AutoPostBack="True">
                   <asp:ListItem></asp:ListItem>
                    <asp:ListItem>DB</asp:ListItem>
                    <asp:ListItem>WB</asp:ListItem>
                    <asp:ListItem>MP</asp:ListItem>
                    <asp:ListItem>PL</asp:ListItem>
                    <asp:ListItem>FL</asp:ListItem>
                    <asp:ListItem>FT</asp:ListItem>
                    <asp:ListItem>TP</asp:ListItem>
                    <asp:ListItem>INSP</asp:ListItem>
                    <asp:ListItem>SH</asp:ListItem>
                    <asp:ListItem>CB</asp:ListItem>
                    <asp:ListItem>TC</asp:ListItem>
                    <asp:ListItem>QC</asp:ListItem>
                    <asp:ListItem></asp:ListItem>
                 </asp:DropDownList>  <asp:Label ID="Label9" runat="server" Text="Location:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cblocationPIC" runat="server" AutoPostBack="True"> 
                 </asp:DropDownList> <asp:Label ID="Label10" runat="server" Text="LotNo:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:TextBox ID="tblotnoPIC" AutoPostBack ="true" runat="server"></asp:TextBox>
            </div>
            
            <div>&nbsp;</div>
            <div style="max-height:800px;overflow-x:scroll">
                 <div style="display: flex; align-items:center; justify-content:center">
                           <asp:Label ID="Label17" runat="server" Font-Bold="True" Font-Names="Century Gothic" Text="Search"></asp:Label>   &nbsp;
                           <%--<asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Search a Lot, Package, Defect, etc."></asp:TextBox>--%>
                     
                <asp:DropDownList ID="ddlFloor" runat="server" CssClass="form-control"
                    Style="width:150px;">
                    <asp:ListItem Value="">All Floor</asp:ListItem>

             
                    <asp:ListItem Value="LSI2-1F">LSI2-1F</asp:ListItem>
                    <asp:ListItem Value="LSI2-2F">LSI2-2F</asp:ListItem>
                    <asp:ListItem Value="LSI2-3F">LSI2-3F</asp:ListItem>

       
                    <asp:ListItem Value="LSI3-1F">LSI3-1F</asp:ListItem>
                    <asp:ListItem Value="LSI3-2F">LSI3-2F</asp:ListItem>
                    <asp:ListItem Value="LSI3-3F">LSI3-3F</asp:ListItem>
                    <asp:ListItem Value="LSI3-4F">LSI3-4F</asp:ListItem>
                </asp:DropDownList>

                      <asp:DropDownList ID="ddlProcess" runat="server" CssClass="form-control"
                         Style="width:150px;">
                         <asp:ListItem Value="">All Process</asp:ListItem>
                         <asp:ListItem Value="DC">DC</asp:ListItem>
                         <asp:ListItem Value="DB">DB</asp:ListItem>
                         <asp:ListItem Value="WB">WB</asp:ListItem>
                         <asp:ListItem Value="MP">MP</asp:ListItem>
                         <asp:ListItem Value="PL">PL</asp:ListItem>
                         <asp:ListItem Value="FL">FL</asp:ListItem>
                         <asp:ListItem Value="FT">FT</asp:ListItem>
                         <asp:ListItem Value="TP">TP</asp:ListItem>
                         <asp:ListItem Value="INSP">INSP</asp:ListItem>
                         <asp:ListItem Value="SH">SH</asp:ListItem>
                         <asp:ListItem Value="CB">CB</asp:ListItem>
                         <asp:ListItem Value="TC">TC</asp:ListItem>
                         <asp:ListItem Value="DEKI">DEKI</asp:ListItem>
                         <asp:ListItem Value="QAT">QAT</asp:ListItem>
                          <asp:ListItem Value="FYI">FYI</asp:ListItem>
                     </asp:DropDownList>
                     
                    <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control"
                        TextMode="Date" Style="width:150px;" />

                    <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control"
                        TextMode="Date" Style="width:150px;" />


                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Search a Lot, Package, Defect, etc." ></asp:TextBox>

                     &nbsp;
                         <asp:ImageButton ID="Button1" ImageUrl="~/Resources/11516307.png" runat="server"  OnClick="btnSearch_Click1" Text="Search" Height="35px" Width="35px" />
                 </div>
                  <div>&nbsp;</div>
                <asp:GridView ID="dgvPIncharge" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="custom-gridview" Font-Size="Small" Height="223px" OnPageIndexChanging="dgvPIncharge_OnPageIndexChanging" OnRowCommand="dgvPIncharge_RowCommand" PagerStyle-CssClass="pagination-ys" PageSize="10" Width="100%">
                    <AlternatingRowStyle BackColor="#D8F1E4" />
                    <Columns>
                        <%--<asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" Text="Edit" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Edit"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server"  class="btn btn-success" CommandArgument='<%# Eval("ID") %>' CommandName="View" Text="View"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkConfirm" runat="server" class="btn btn-info" CommandArgument='<%# Eval("ID") %>' CommandName="Confirm" OnClientClick="return confirm('Are you sure you want to confirm this record?')" Text="Confirm"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                   <%--          <asp:BoundField DataField="Location" HeaderText="Location"  />--%>
                             <asp:BoundField DataField="Location" HeaderText="Location"/>
                             <asp:BoundField DataField="Location" HeaderText="Location"/>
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
                             <%--<asp:BoundField DataField="OccurrenceRatePercent" HeaderText="Occurrence Rate (P%)" />--%> <%--added by 13486--%>
                             <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                             <asp:BoundField DataField="DPProcess" HeaderText="Discovery Process" /> <%--added by 13486--%>
                             <asp:BoundField DataField="DetectCategory" HeaderText="Detection Category" /> <%--added by 13486--%>
                             <asp:BoundField DataField="InstructedByTime" HeaderText="Treatment Instruction Date" /> <%--added by 13486--%>
                             <asp:BoundField DataField="InstructedBy" HeaderText="Instructed by QC" /> <%--added by 13486--%>
                             <asp:BoundField DataField="Treatment" HeaderText="AQI Status - Treatment" /> <%--added by 13486--%>
                             <asp:BoundField DataField="4M ANALYSIS" HeaderText="AQI Status - 4M ANALYSIS" /> <%--added by 13486--%>
                    </Columns>
                    <HeaderStyle BackColor="#339966" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                    <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>
                      
            </div>
            <br />
        </asp:Panel>
          </div>

    <div>
        <asp:Panel ID="pnl_qcapproval" runat="server"  BorderColor="#333399" BorderStyle="Solid">
            <div style="display:none">
                <asp:Label ID="Label6" runat="server" Text="Process:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cbprocessqcfa" runat="server" AutoPostBack="True">
                   <asp:ListItem></asp:ListItem>
                    <asp:ListItem>DB</asp:ListItem>
                    <asp:ListItem>WB</asp:ListItem>
                    <asp:ListItem>MP</asp:ListItem>
                    <asp:ListItem>PL</asp:ListItem>
                    <asp:ListItem>FL</asp:ListItem>
                    <asp:ListItem>FT</asp:ListItem>
                    <asp:ListItem>TP</asp:ListItem>
                    <asp:ListItem>INSP</asp:ListItem>
                    <asp:ListItem>SH</asp:ListItem>
                    <asp:ListItem>CB</asp:ListItem>
                    <asp:ListItem>TC</asp:ListItem>
                    <asp:ListItem>QC</asp:ListItem>
                    <asp:ListItem></asp:ListItem>
                 </asp:DropDownList>  <asp:Label ID="Label5" runat="server" Text="Location:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="CBREQLOCATIONqcfa" runat="server" AutoPostBack="True"> 
                 </asp:DropDownList> <asp:Label ID="Label7" runat="server" Text="LotNo:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:TextBox ID="tblotnumberfilterqcfa" AutoPostBack ="true" runat="server"></asp:TextBox>
            </div>
            
            
            <div style="max-height:800px;overflow-x:scroll">
                  <div>&nbsp;</div>
           <div style="display: flex; align-items:center; justify-content:center">
                <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Names="Century Gothic" Text="Search"></asp:Label>  
            <asp:DropDownList ID="ddlFloorQC" runat="server" CssClass="form-control" Style="width:150px;">
                    <asp:ListItem Value="">All Floor</asp:ListItem>
                    <asp:ListItem>LSI2-1F</asp:ListItem>
                    <asp:ListItem>LSI2-2F</asp:ListItem>
                    <asp:ListItem>LSI2-3F</asp:ListItem>
                    <asp:ListItem>LSI3-1F</asp:ListItem>
                    <asp:ListItem>LSI3-2F</asp:ListItem>
                    <asp:ListItem>LSI3-3F</asp:ListItem>
                    <asp:ListItem>LSI3-4F</asp:ListItem>
                </asp:DropDownList>

 
                <asp:DropDownList ID="ddlProcessQC" runat="server" CssClass="form-control" Style="width:150px;">
                    <asp:ListItem Value="">All Process</asp:ListItem>
                    <asp:ListItem Value="DC">DC</asp:ListItem>
                    <asp:ListItem Value="DB">DB</asp:ListItem>
                    <asp:ListItem Value="WB">WB</asp:ListItem>
                    <asp:ListItem Value="MP">MP</asp:ListItem>
                    <asp:ListItem Value="PL">PL</asp:ListItem>
                    <asp:ListItem Value="FL">FL</asp:ListItem>
                    <asp:ListItem Value="FT">FT</asp:ListItem>
                    <asp:ListItem Value="TP">TP</asp:ListItem>
                    <asp:ListItem Value="INSP">INSP</asp:ListItem>
                    <asp:ListItem Value="SH">SH</asp:ListItem>
                    <asp:ListItem Value="CB">CB</asp:ListItem>
                    <asp:ListItem Value="TC">TC</asp:ListItem>
                    <asp:ListItem Value="DEKI">DEKI</asp:ListItem>
                    <asp:ListItem Value="QAT">QAT</asp:ListItem>
                    <asp:ListItem Value="FYI">FYI</asp:ListItem>
                </asp:DropDownList>

                <asp:TextBox ID="txtDateFromQC" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />
                <asp:TextBox ID="txtDateToQC" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />


                            &nbsp;
                           <asp:TextBox ID="TextBox1" runat="server" Placeholder="Search a Lot, Package, Defect, etc." CssClass="form-control"></asp:TextBox>&nbsp;<asp:ImageButton ID="Button2" runat="server" ImageUrl="~/Resources/11516307.png" Text="Search" OnClick="btnSearch_Click" Height="35px" Width="35px" />
                 </div>
                <div>&nbsp;</div>
          
            <asp:GridView ID="dgvQCApproval" runat="server"  Width="100%" AutoGenerateColumns="False" OnRowCommand="dgvQCApproval_RowCommand"  CssClass="custom-gridview" Font-Size="Small" AllowPaging="True" PageSize="10" PagerStyle-CssClass="pagination-ys" OnPageIndexChanging="dgvQCApproval_OnPageIndexChanging" >
                        <AlternatingRowStyle BackColor="#DFDFF4" />
                        <Columns>
                              <asp:TemplateField>
                        <ItemTemplate>
                           <asp:LINKButton ID="lnkEdit" Text="Edit" runat="server" class="btn btn-warning" CommandArgument='<%# Eval("ID") %>'  CommandName="Edit"></asp:LINKButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                   <asp:LINKButton ID="lnkView" Text="View" runat="server"   class="btn btn-success"  CommandArgument='<%# Eval("ID") %>' CommandName="View"></asp:LINKButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                   <asp:LINKButton ID="lnkQCConfrm" Text="Confirm" runat="server"   class="btn btn-info" CommandArgument='<%# Eval("ID") %>'  CommandName="Confirm"></asp:LINKButton>
                                </ItemTemplate>
                            </asp:TemplateField>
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
                              <%--<asp:BoundField DataField="OccurrenceRatePercent" HeaderText="Occurrence Rate (P%)" />--%> <%--added by 13486--%>
                              <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                              <asp:BoundField DataField="DPProcess" HeaderText="Discovery Process" /> <%--added by 13486--%>
                              <asp:BoundField DataField="DetectCategory" HeaderText="Detection Category" /> <%--added by 13486--%>
                              <asp:BoundField DataField="Treatment" HeaderText="AQI Status - Treatment" /> <%--added by 13486--%>
                              <asp:BoundField DataField="4M ANALYSIS" HeaderText="AQI Status - 4M ANALYSIS" /> <%--added by 13486--%>
      
                              <%-- <asp:BoundField DataField="IssuedBy" HeaderText="Issued By" />--%>
                              <%--<asp:BoundField DataField="OCCase" HeaderText="Occurence Case" />--%>
                              <%--<asp:BoundField DataField="FPDivDept" HeaderText="Process Location" />--%>  
                        </Columns>
                        <HeaderStyle BackColor="#333399" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                 <PagerStyle CssClass="pagination-ys" />
                    </asp:GridView>
                   
                </div>
            <br />
        </asp:Panel>
    </div>
    <div>
        <asp:Panel ID="pnl_feedbackprocess" runat="server" BorderColor="#FF914C" BorderStyle="Solid" Visible="False">
         
             <div style="display:none">
                <asp:Label ID="Label11" runat="server" Text="Process:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cbprocessFP" runat="server" AutoPostBack="True">
                   <asp:ListItem></asp:ListItem>
                    <asp:ListItem>DB</asp:ListItem>
                    <asp:ListItem>WB</asp:ListItem>
                    <asp:ListItem>MP</asp:ListItem>
                    <asp:ListItem>PL</asp:ListItem>
                    <asp:ListItem>FL</asp:ListItem>
                    <asp:ListItem>FT</asp:ListItem>
                    <asp:ListItem>TP</asp:ListItem>
                    <asp:ListItem>INSP</asp:ListItem>
                    <asp:ListItem>SH</asp:ListItem>
                    <asp:ListItem>CB</asp:ListItem>
                    <asp:ListItem>TC</asp:ListItem>
                    <asp:ListItem>QC</asp:ListItem>
                    <asp:ListItem></asp:ListItem>
                 </asp:DropDownList>  <asp:Label ID="Label12" runat="server" Text="Location:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cblocationFP" runat="server" AutoPostBack="True"> 
                 </asp:DropDownList> <asp:Label ID="Label13" runat="server" Text="LotNo:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:TextBox ID="tblotnoFP" AutoPostBack ="true" runat="server"></asp:TextBox>
            </div>
            
            
            <div  style="max-height:800px;overflow-x:scroll" >
                 <div>&nbsp;</div>
           <div style="display: flex; align-items:center; justify-content:center">
               
                           <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Names="Century Gothic" Text="Search"></asp:Label>   &nbsp;
 <asp:DropDownList ID="ddlFloorFP" runat="server" CssClass="form-control" Style="width:150px;">
        <asp:ListItem Value="">All Floor</asp:ListItem>
        <asp:ListItem>LSI2-1F</asp:ListItem>
        <asp:ListItem>LSI2-2F</asp:ListItem>
        <asp:ListItem>LSI2-3F</asp:ListItem>
        <asp:ListItem>LSI3-1F</asp:ListItem>
        <asp:ListItem>LSI3-2F</asp:ListItem>
        <asp:ListItem>LSI3-3F</asp:ListItem>
        <asp:ListItem>LSI3-4F</asp:ListItem>
    </asp:DropDownList>

   
    <asp:DropDownList ID="ddlProcessFP" runat="server" CssClass="form-control" Style="width:150px;">
        <asp:ListItem Value="">All Process</asp:ListItem>
        <asp:ListItem Value="DC">DC</asp:ListItem>
        <asp:ListItem Value="DB">DB</asp:ListItem>
        <asp:ListItem Value="WB">WB</asp:ListItem>
        <asp:ListItem Value="MP">MP</asp:ListItem>
        <asp:ListItem Value="PL">PL</asp:ListItem>
        <asp:ListItem Value="FL">FL</asp:ListItem>
        <asp:ListItem Value="FT">FT</asp:ListItem>
        <asp:ListItem Value="TP">TP</asp:ListItem>
        <asp:ListItem Value="INSP">INSP</asp:ListItem>
        <asp:ListItem Value="SH">SH</asp:ListItem>
        <asp:ListItem Value="CB">CB</asp:ListItem>
        <asp:ListItem Value="TC">TC</asp:ListItem>
        <asp:ListItem Value="DEKI">DEKI</asp:ListItem>
        <asp:ListItem Value="QAT">QAT</asp:ListItem>
        <asp:ListItem Value="FYI">FYI</asp:ListItem>
    </asp:DropDownList>

 
    <asp:TextBox ID="txtDateFromFP" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />
    <asp:TextBox ID="txtDateToFP" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />

                           <asp:TextBox ID="TextBox2" runat="server" Placeholder="Search a Lot, Package, Defect, etc." CssClass="form-control"></asp:TextBox>&nbsp;<asp:ImageButton ID="Button3" runat="server" ImageUrl="~/Resources/11516307.png" Text="Search" OnClick="btnSearch_Click2" Height="35px" Width="35px" />
                 </div>
                <div>&nbsp;</div>
                <asp:GridView ID="dgvFeedbackProcess" runat="server" AutoGenerateColumns="False" Width="100%" Font-Size="Small" DataKeyNames="ID" OnRowCommand="dgvFeedbackProcess_RowCommand" CssClass="custom-gridview"  AllowPaging="True" PageSize="10" PagerStyle-CssClass="pagination-ys" OnPageIndexChanging="dgvFeedbackProcess_OnPageIndexChanging">
                    <AlternatingRowStyle BackColor="#FFE8D9" />
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server" class="btn btn-success"  CommandArgument='<%# Eval("ID") %>' CommandName="View" Text="View"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <%--<asp:LinkButton ID="lnkQCConfrm" Text="Confirm" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Confirm"></asp:LinkButton>--%>
                                <div class="btn-group" >
                                    <button aria-expanded="false" aria-haspopup="true" class="btn btn-info dropdown-toggle" data-toggle="dropdown" type="button">
                                        Treatment Options<span class="caret"></span>
                                    </button>
                                    <ul class="dropdown-menu">
                                        <li>

                                            <asp:LinkButton ID="lnkQCConfrm" runat="server"  CommandArgument='<%# Eval("ID") %>' CommandName="Confirm" Text="Confirm"></asp:LinkButton>
                                        </li>
                                        <li class="divider" role="separator"></li>
                                        <li>
                                            <asp:LinkButton ID="SignLotTreatment" runat="server"  CommandArgument='<%# Eval("ID") %>' CommandName="LotTreatmentSign" Text="Lot Treatment Signatory"></asp:LinkButton>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="Sign4M" runat="server"  CommandArgument='<%# Eval("ID") %>' CommandName="4MSign" Text="4M Signatory"></asp:LinkButton>
                                        </li>
                                    </ul>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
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
                             <%--<asp:BoundField DataField="OccurrenceRatePercent" HeaderText="Occurrence Rate (P%)" />--%> <%--added by 13486--%>
                             <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                             <asp:BoundField DataField="DPProcess" HeaderText="Discovery Process" /> <%--added by 13486--%>
                             <asp:BoundField DataField="DetectCategory" HeaderText="Detection Category" /> <%--added by 13486--%>
                             <asp:BoundField DataField="Treatment" HeaderText="AQI Status - Treatment" /> <%--added by 13486--%>
                             <asp:BoundField DataField="4M ANALYSIS" HeaderText="AQI Status - 4M ANALYSIS" /> <%--added by 13486--%>
                             <asp:BoundField DataField="AffectedLots" HeaderText="Affected Lots Count" /> <%-- Added by 13486 --%>
                             
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkReturn" runat="server" CssClass="btn btn-danger"  CommandArgument='<%# Eval("ID") %>' CommandName="Return" Text="Return"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle BackColor="#FF914C" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                       <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>

            </div>
            <br />


        </asp:Panel>
    </div>
    <div>
        <asp:Panel ID="pnl_qcfinalapproval" runat="server" BorderColor="#6666FF" BorderStyle="Solid" Visible="False">
           
             <div style="display:none">
                <asp:Label ID="Label14" runat="server" Text="Process:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cbprocessQCFA1" runat="server" AutoPostBack="True">
                   <asp:ListItem></asp:ListItem>
                    <asp:ListItem>DB</asp:ListItem>
                    <asp:ListItem>WB</asp:ListItem>
                    <asp:ListItem>MP</asp:ListItem>
                    <asp:ListItem>PL</asp:ListItem>
                    <asp:ListItem>FL</asp:ListItem>
                    <asp:ListItem>FT</asp:ListItem>
                    <asp:ListItem>TP</asp:ListItem>
                    <asp:ListItem>INSP</asp:ListItem>
                    <asp:ListItem>SH</asp:ListItem>
                    <asp:ListItem>CB</asp:ListItem>
                    <asp:ListItem>TC</asp:ListItem>
                    <asp:ListItem>QC</asp:ListItem>
                    <asp:ListItem></asp:ListItem>
                 </asp:DropDownList>  <asp:Label ID="Label15" runat="server" Text="Location:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="cblocationQCFA1" runat="server" AutoPostBack="True"> 
                 </asp:DropDownList> <asp:Label ID="Label16" runat="server" Text="LotNo:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:TextBox ID="tblotnoQCFA1" AutoPostBack ="true" runat="server"></asp:TextBox>
            </div>
            
            
             <div style="max-height:800px;overflow-x:scroll">
                   <div>&nbsp;</div>
           <div style="display: flex; align-items:center; justify-content:center">
                           <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Names="Century Gothic" Text="Search"></asp:Label> 
               
 <asp:DropDownList ID="ddlFloorQCFA" runat="server" CssClass="form-control" Style="width:150px;">
        <asp:ListItem Value="">All Floor</asp:ListItem>
        <asp:ListItem>LSI2-1F</asp:ListItem>
        <asp:ListItem>LSI2-2F</asp:ListItem>
        <asp:ListItem>LSI2-3F</asp:ListItem>
        <asp:ListItem>LSI3-1F</asp:ListItem>
        <asp:ListItem>LSI3-2F</asp:ListItem>
        <asp:ListItem>LSI3-3F</asp:ListItem>
        <asp:ListItem>LSI3-4F</asp:ListItem>
    </asp:DropDownList>

    
    <asp:DropDownList ID="ddlProcessQCFA" runat="server" CssClass="form-control" Style="width:150px;">
        <asp:ListItem Value="">All Process</asp:ListItem>
        <asp:ListItem Value="DC">DC</asp:ListItem>
        <asp:ListItem Value="DB">DB</asp:ListItem>
        <asp:ListItem Value="WB">WB</asp:ListItem>
        <asp:ListItem Value="MP">MP</asp:ListItem>
        <asp:ListItem Value="PL">PL</asp:ListItem>
        <asp:ListItem Value="FL">FL</asp:ListItem>
        <asp:ListItem Value="FT">FT</asp:ListItem>
        <asp:ListItem Value="TP">TP</asp:ListItem>
        <asp:ListItem Value="INSP">INSP</asp:ListItem>
        <asp:ListItem Value="SH">SH</asp:ListItem>
        <asp:ListItem Value="CB">CB</asp:ListItem>
        <asp:ListItem Value="TC">TC</asp:ListItem>
        <asp:ListItem Value="DEKI">DEKI</asp:ListItem>
        <asp:ListItem Value="QAT">QAT</asp:ListItem>
        <asp:ListItem Value="FYI">FYI</asp:ListItem>
    </asp:DropDownList>

 
    <asp:TextBox ID="txtDateFromQCFA" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />
    <asp:TextBox ID="txtDateToQCFA" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />

               &nbsp;
               <asp:HiddenField ID="hfIsFiltered" runat="server" Value="0" />
                           <asp:TextBox ID="TextBox3" runat="server" Placeholder="Search a Lot, Package, Defect, etc." CssClass="form-control"></asp:TextBox>&nbsp;<asp:ImageButton ID="Button4" runat="server" ImageUrl="~/Resources/11516307.png" Text="Search"  OnClick="btnSearch_Click3" Height="35px" Width="35px" />
                 </div>
                <div>&nbsp;</div>
            <asp:GridView ID="dgvQCFinalApproval" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="dgvQCFinalApproval_RowCommand" Font-Size="Small" CssClass="custom-gridview"  AllowPaging="True" PageSize="10" PagerStyle-CssClass="pagination-ys" OnPageIndexChanging="dgvQCFinalApproval_OnPageIndexChanging">
                        <AlternatingRowStyle BackColor="#DFDFFF" />
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkView" Text="View" runat="server" CssClass="btn btn-success" CommandArgument='<%# Eval("ID") %>' CommandName="View"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField>
                                 <ItemTemplate>
                                         <div class="btn-group">
                                            <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Attachment Files<span class="caret"></span>
                                            </button>
                                            <ul class="dropdown-menu">
                                            <li><asp:LinkButton ID="LotTreatmentForms" Text="Lot Treatment" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="LotTreatmentForms"></asp:LinkButton></li>
                                            <li><asp:LinkButton ID="FourMForms" Text="4 M" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="4MForms"></asp:LinkButton></li>
                                           </ul>
                                        </div>
                                 </ItemTemplate>
                             </asp:TemplateField>
                             
 
                             <asp:TemplateField>
                                 <ItemTemplate>
                                     <asp:LinkButton ID="lnkQCConfrm" Text="Confirm" runat="server" CssClass="btn btn-info" CommandArgument='<%# Eval("ID") %>' CommandName="Confirm" ></asp:LinkButton>
                                 </ItemTemplate> 
                             </asp:TemplateField>
                             <asp:TemplateField>
                                 <ItemTemplate>
                                     <asp:LinkButton ID="lnkQCReturn" Text="Return" runat="server" CssClass="btn btn-danger" CommandArgument='<%# Eval("ID") %>' CommandName="Return" ></asp:LinkButton>
                                 </ItemTemplate>
                             </asp:TemplateField>
                            <%--added by 13486--%>
                           <%-- <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:DropDownList
                                        ID="ddlActions"
                                        runat="server"
                                        CssClass="form-select form-select-sm form-control"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlActions_SelectedIndexChanged">
                                        <Items>
                                            <asp:ListItem Text="Select Edit Process" Value="" Selected="True" />
                                            <asp:ListItem Text="4M analysis" Value="4M" />
                                            <asp:ListItem Text="treatment" Value="TREATMENT" />
                                        </Items>
                                    </asp:DropDownList>

                                    <asp:HiddenField ID="hidRowId" runat="server" Value='<%# Eval("ID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                           
                            <asp:BoundField DataField="ControlNumber" HeaderText="Control Number" />
                            <asp:BoundField DataField="OCCase" HeaderText="Occurence Case" />
                            <asp:BoundField DataField="Package" HeaderText="Package Name" />
                            <asp:BoundField DataField="Device" HeaderText="Device Name" />
                            <asp:BoundField DataField="LotNumber" HeaderText="Lot Number" />
                            <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                            <asp:BoundField DataField="OccDate" HeaderText="DateAdded" />
                     <asp:BoundField DataField="FPDivDept" HeaderText="Process Location" />
                    <asp:BoundField DataField="Location" HeaderText="Location"  />
                            <asp:BoundField DataField="IssuedBy" HeaderText="Issued By" />
                        </Columns>
                        <HeaderStyle BackColor="#6666FF" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                 <PagerStyle CssClass="pagination-ys" />
                    </asp:GridView>
                </div>
            <br />
        </asp:Panel>
    </div>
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
                 <asp:Label ID="Label27" runat="server" Text="Recording Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
             </div>
             <div class="col-md-4 align-self-end">
                 <asp:LinkButton ID="lnkRDDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
             </div>
         </div>
         <asp:Panel ID="Panel3" runat="server" Height="5px"></asp:Panel>
         <%--Others 1 Document--%>
         <div class="row">
             <div class="col-md-8">
                 <asp:Label ID="Label28" runat="server" Text="Others 1 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
             </div>
             <div class="col-md-4 align-self-end">
                 <asp:LinkButton ID="lnkOthers1Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
             </div>
         </div> 
         <asp:Panel ID="Panel4" runat="server" Height="5px"></asp:Panel>
         <%--Others 2 Document--%>
         <div class="row">
             <div class="col-md-8">
                 <asp:Label ID="Label29" runat="server" Text="Others 2 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
             </div>
             <div class="col-md-4 align-self-end">
                 <asp:LinkButton ID="lnkOthers2Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
             </div>
         </div>
         <asp:Panel ID="Panel5" runat="server" Height="5px"></asp:Panel>
         <%--Others 3 Document--%>
         <div class="row">
             <div class="col-md-8">
                 <asp:Label ID="Label30" runat="server" Text="Others 3 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
             </div>
             <div class="col-md-4 align-self-end">
                 <asp:LinkButton ID="lnkOthers3Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
             </div>
         </div>
         <asp:Panel ID="Panel6" runat="server" Height="5px"></asp:Panel>
         <%--Others 4 Document--%>
         <div class="row">
             <div class="col-md-8">
                 <asp:Label ID="Label31" runat="server" Text="Others 4 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
             </div>
             <div class="col-md-4 align-self-end">
                 <asp:LinkButton ID="lnkOthers4Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
             </div>
         </div>
         <asp:Panel ID="Panel7" runat="server" Height="5px"></asp:Panel>
         <%--Others 5 Document--%>
         <div class="row">
             <div class="col-md-8">
                 <asp:Label ID="Label32" runat="server" Text="Others 5 Document" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
             </div>
             <div class="col-md-4 align-self-end">
                 <asp:LinkButton ID="lnkOthers5Download" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
             </div>
         </div>
         <asp:Panel ID="Panel8" runat="server" Height="5px"></asp:Panel>
         <%--Reliability--%>
         <div class="row">
             <div class="col-md-8 ">
                 <asp:Label ID="Label33" runat="server" Text="Reliability" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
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
                    <asp:Label ID="Label4" runat="server" Text="Occurence Cause" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkOccCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel1" runat="server" Height="5px"></asp:Panel>
            <%--Countermeaseure for Occurence Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label18" runat="server" Text="Countermeaseure for Occurence Cause" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkCOccCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <br /> 
            <%--Outflow Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label19" runat="server" Text="Outflow Cause" Height="30px" Width="180px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkOutCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div>
            <asp:Panel ID="Panel2" runat="server" Height="5px"></asp:Panel>
            <%--Countermeaseure for Outflow Cause--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label21" runat="server" Text="Countermeaseure for Outflow Cause" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="lnkCOutCDownload" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
            <asp:Panel ID="Panel10" runat="server" Height="5px"></asp:Panel>
             <%--Lot Slip--%>
             <div class="row">
                 <div class="col-md-9">
                     <asp:Label ID="Label22" runat="server" Text="Lot Slip" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                 </div>
                 <div class="col-md-3 align-self-end">
                     <asp:LinkButton ID="btnlSlip" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                 </div>
             </div> 
           <asp:Panel ID="Panel11" runat="server" Height="5px"></asp:Panel>
             <%--Work Record--%>
                <div class="row">
                 <div class="col-md-9">
                     <asp:Label ID="Label23" runat="server" Text="Work Record" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                 </div>
                 <div class="col-md-3 align-self-end">
                     <asp:LinkButton ID="LinkButton4" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                 </div>
             </div>
          <asp:Panel ID="Panel12" runat="server" Height="5px"></asp:Panel>
             <%--PM Records--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label24" runat="server" Text="PM Records" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="LinkButton5" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
         <asp:Panel ID="Panel13" runat="server" Height="5px"></asp:Panel>
             <%--Inspection Record--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label25" runat="server" Text="Inspection Record" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="LinkButton6" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
                </div>
            </div> 
         <asp:Panel ID="Panel14" runat="server" Height="5px"></asp:Panel>
             <%--Defect Analysis Sheet--%>
            <div class="row">
                <div class="col-md-9">
                    <asp:Label ID="Label26" runat="server" Text="Defect Analysis Sheet" Height="30px" Width="350px" Font-Bold="True" Font-Size="Medium" BorderColor="Black" ></asp:Label>
                </div>
                <div class="col-md-3 align-self-end">
                    <asp:LinkButton ID="LinkButton7" runat="server" CssClass="btn btn-success btn-sm" Width="100px">Download</asp:LinkButton>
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
      <div>
      <asp:Panel ID="pnl_qcCLose" runat="server" BorderColor="#FFFFF" BorderStyle="Solid" Visible="False">        
           <div style="max-height:800px;overflow-x:scroll">
                 <div>&nbsp;</div>
         <div style="display: flex; align-items:center; justify-content:center">
                         <asp:Label ID="Label20" runat="server" Font-Bold="True" Font-Names="Century Gothic" Text="Search"></asp:Label>   &nbsp;
                    
  <asp:DropDownList ID="ddlFloorClose" runat="server" CssClass="form-control" Style="width:150px;">
        <asp:ListItem Value="">All Floor</asp:ListItem>
        <asp:ListItem>LSI2-1F</asp:ListItem>
        <asp:ListItem>LSI2-2F</asp:ListItem>
        <asp:ListItem>LSI2-3F</asp:ListItem>
        <asp:ListItem>LSI3-1F</asp:ListItem>
        <asp:ListItem>LSI3-2F</asp:ListItem>
        <asp:ListItem>LSI3-3F</asp:ListItem>
        <asp:ListItem>LSI3-4F</asp:ListItem>
    </asp:DropDownList>


    <asp:DropDownList ID="ddlProcessClose" runat="server" CssClass="form-control" Style="width:150px;">
        <asp:ListItem Value="">All Process</asp:ListItem>
        <asp:ListItem Value="DC">DC</asp:ListItem>
        <asp:ListItem Value="DB">DB</asp:ListItem>
        <asp:ListItem Value="WB">WB</asp:ListItem>
        <asp:ListItem Value="MP">MP</asp:ListItem>
        <asp:ListItem Value="PL">PL</asp:ListItem>
        <asp:ListItem Value="FL">FL</asp:ListItem>
        <asp:ListItem Value="FT">FT</asp:ListItem>
        <asp:ListItem Value="TP">TP</asp:ListItem>
        <asp:ListItem Value="INSP">INSP</asp:ListItem>
        <asp:ListItem Value="SH">SH</asp:ListItem>
        <asp:ListItem Value="CB">CB</asp:ListItem>
        <asp:ListItem Value="TC">TC</asp:ListItem>
        <asp:ListItem Value="DEKI">DEKI</asp:ListItem>
        <asp:ListItem Value="QAT">QAT</asp:ListItem>
        <asp:ListItem Value="FYI">FYI</asp:ListItem>
    </asp:DropDownList>

   
    <asp:TextBox ID="txtDateFromClose" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />
    <asp:TextBox ID="txtDateToClose" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />

                         <asp:TextBox ID="TextBox5" runat="server" Placeholder="Search a Lot, Package, Defect, etc." CssClass="form-control"></asp:TextBox>&nbsp;<asp:ImageButton ID="btn4" runat="server" ImageUrl="~/Resources/11516307.png" Text="Search"  OnClick="btnSearch_QCClose" Height="35px" Width="35px" />
               </div>
              <div>&nbsp;</div>
          <asp:GridView ID="dgvQCClose" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="dgvQCClose_RowCommand" Font-Size="Small" CssClass="custom-gridview"  AllowPaging="True" PageSize="10" PagerStyle-CssClass="pagination-ys" OnPageIndexChanging="dgvQCClose_OnPageIndexChanging">
                      <AlternatingRowStyle BackColor="#FFFFF" />
                      <Columns>
                          <asp:TemplateField>
                              <ItemTemplate>
                                  <asp:LinkButton ID="lnkView" Text="View" runat="server" CssClass="btn btn-success" CommandArgument='<%# Eval("ID") %>' CommandName="View"></asp:LinkButton>
                              </ItemTemplate>
                          </asp:TemplateField>
                          <asp:BoundField DataField="ControlNumber" HeaderText="Control Number" />
                          <asp:BoundField DataField="OCCase" HeaderText="Occurence Case" />
                          <asp:BoundField DataField="Package" HeaderText="Package Name" />
                          <asp:BoundField DataField="Device" HeaderText="Device Name" />
                          <asp:BoundField DataField="LotNumber" HeaderText="Lot Number" />
                          <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                          <asp:BoundField DataField="OccDate" HeaderText="DateAdded" />
                          <asp:BoundField DataField="FPDivDept" HeaderText="Process Location" />
                          <asp:BoundField DataField="Location" HeaderText="Location"  />
                          <asp:BoundField DataField="IssuedBy" HeaderText="Issued By" />
                      </Columns>
                      <HeaderStyle BackColor="#FFFFF" ForeColor="Black" HorizontalAlign="Justify" VerticalAlign="Middle" />
               <PagerStyle CssClass="pagination-ys" />
                  </asp:GridView>
              </div>
          <br />
      </asp:Panel>
  </div>


       <div>
       <asp:Panel ID="pnl_QCApprovalList" runat="server" BorderColor="#FF914C" BorderStyle="Solid" Visible="False">
        
            <div style="display:none">
               <asp:Label ID="Label34" runat="server" Text="Process:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True">
                  <asp:ListItem></asp:ListItem>
                   <asp:ListItem>DB</asp:ListItem>
                   <asp:ListItem>WB</asp:ListItem>
                   <asp:ListItem>MP</asp:ListItem>
                   <asp:ListItem>PL</asp:ListItem>
                   <asp:ListItem>FL</asp:ListItem>
                   <asp:ListItem>FT</asp:ListItem>
                   <asp:ListItem>TP</asp:ListItem>
                   <asp:ListItem>INSP</asp:ListItem>
                   <asp:ListItem>SH</asp:ListItem>
                   <asp:ListItem>CB</asp:ListItem>
                   <asp:ListItem>TC</asp:ListItem>
                   <asp:ListItem>QC</asp:ListItem>
                   <asp:ListItem></asp:ListItem>
                </asp:DropDownList>  <asp:Label ID="Label35" runat="server" Text="Location:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True"> 
                </asp:DropDownList> <asp:Label ID="Label36" runat="server" Text="LotNo:" Font-Bold="True" Font-Size="Medium"></asp:Label> <asp:TextBox ID="TextBox4" AutoPostBack ="true" runat="server"></asp:TextBox>
           </div>
           
           
           <div  style="max-height:800px;overflow-x:scroll" >
                <div>&nbsp;</div>
          <div style="display: flex; align-items:center; justify-content:center">
              
        <asp:Label ID="Label37" runat="server" Font-Bold="True" Font-Names="Century Gothic" Text="Search"></asp:Label>   &nbsp;
        <asp:DropDownList ID="ddlFloorQCApprovalList" runat="server" CssClass="form-control" Style="width:150px;">
               <asp:ListItem Value="">All Floor</asp:ListItem>
               <asp:ListItem>LSI2-1F</asp:ListItem>
               <asp:ListItem>LSI2-2F</asp:ListItem>
               <asp:ListItem>LSI2-3F</asp:ListItem>
               <asp:ListItem>LSI3-1F</asp:ListItem>
               <asp:ListItem>LSI3-2F</asp:ListItem>
               <asp:ListItem>LSI3-3F</asp:ListItem>
               <asp:ListItem>LSI3-4F</asp:ListItem>
           </asp:DropDownList>

  
           <asp:DropDownList ID="ddlProcessQCApprovalList" runat="server" CssClass="form-control" Style="width:150px;">
               <asp:ListItem Value="">All Process</asp:ListItem>
               <asp:ListItem Value="DC">DC</asp:ListItem>
               <asp:ListItem Value="DB">DB</asp:ListItem>
               <asp:ListItem Value="WB">WB</asp:ListItem>
               <asp:ListItem Value="MP">MP</asp:ListItem>
               <asp:ListItem Value="PL">PL</asp:ListItem>
               <asp:ListItem Value="FL">FL</asp:ListItem>
               <asp:ListItem Value="FT">FT</asp:ListItem>
               <asp:ListItem Value="TP">TP</asp:ListItem>
               <asp:ListItem Value="INSP">INSP</asp:ListItem>
               <asp:ListItem Value="SH">SH</asp:ListItem>
               <asp:ListItem Value="CB">CB</asp:ListItem>
               <asp:ListItem Value="TC">TC</asp:ListItem>
               <asp:ListItem Value="DEKI">DEKI</asp:ListItem>
               <asp:ListItem Value="QAT">QAT</asp:ListItem>
               <asp:ListItem Value="FYI">FYI</asp:ListItem>
           </asp:DropDownList>


   <asp:TextBox ID="txtDateFromQCApprovalList" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />
   <asp:TextBox ID="txtDateToQCApprovalList" runat="server" TextMode="Date" CssClass="form-control" Style="width:150px;" />

                          <asp:TextBox ID="TextBox8" runat="server" Placeholder="Search a Lot, Package, Defect, etc." CssClass="form-control"></asp:TextBox>&nbsp;<asp:ImageButton ID="btnSearchQCApproveList" runat="server" ImageUrl="~/Resources/11516307.png" Text="Search" OnClick="btnSearch_Click2" Height="35px" Width="35px" />
                </div>
               <div>&nbsp;</div>
               <asp:GridView ID="dgvQCApprovalList" runat="server" AutoGenerateColumns="False" Width="100%" Font-Size="Small" DataKeyNames="ID" OnRowCommand="dgvQCApprovalList_RowCommand" CssClass="custom-gridview"  AllowPaging="True" PageSize="10" PagerStyle-CssClass="pagination-ys" OnPageIndexChanging="dgvQCApprovalList_OnPageIndexChanging">
                   <AlternatingRowStyle BackColor="#FFE8D9" />
                   <Columns>
                      <%-- <asp:TemplateField>
                           <ItemTemplate>
                               <asp:LinkButton ID="lnkView" runat="server" class="btn btn-success"  CommandArgument='<%# Eval("ID") %>' CommandName="View" Text="View"></asp:LinkButton>
                           </ItemTemplate>
                       </asp:TemplateField>--%>
                       <asp:TemplateField>
                           <ItemTemplate>
                               <asp:LinkButton ID="lnkQCConfrm" Text="Confirm" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Confirm"></asp:LinkButton>
                               <%--<div class="btn-group" >
                                   <button aria-expanded="false" aria-haspopup="true" class="btn btn-info dropdown-toggle" data-toggle="dropdown" type="button">
                                       Treatment Options<span class="caret"></span>
                                   </button>
                                   <ul class="dropdown-menu">
                                       <li>
                                           <asp:LinkButton ID="lnkQCConfirm" runat="server"  CommandArgument='<%# Eval("ID") %>' CommandName="Confirm" Text="Confirm"></asp:LinkButton>
                                       </li>
                                       <li class="divider" role="separator"></li>
                                       <li>
                                           <asp:LinkButton ID="SignLotTreatment" runat="server"  CommandArgument='<%# Eval("ID") %>' CommandName="LotTreatmentSign" Text="Lot Treatment Signatory"></asp:LinkButton>
                                       </li>
                                       <li>
                                           <asp:LinkButton ID="Sign4M" runat="server"  CommandArgument='<%# Eval("ID") %>' CommandName="4MSign" Text="4M Signatory"></asp:LinkButton>
                                       </li>
                                   </ul>
                               </div>--%>
                           </ItemTemplate>
                       </asp:TemplateField>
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
                            <%--<asp:BoundField DataField="OccurrenceRatePercent" HeaderText="Occurrence Rate (P%)" />--%> <%--added by 13486--%>
                            <asp:BoundField DataField="CondAndTrend" HeaderText="Condition and Trend" />
                            <asp:BoundField DataField="DPProcess" HeaderText="Discovery Process" /> <%--added by 13486--%>
                            <asp:BoundField DataField="DetectCategory" HeaderText="Detection Category" /> <%--added by 13486--%>
                            <asp:BoundField DataField="Treatment" HeaderText="AQI Status - Treatment" /> <%--added by 13486--%>
                            <asp:BoundField DataField="4M ANALYSIS" HeaderText="AQI Status - 4M ANALYSIS" /> <%--added by 13486--%>
                   </Columns>
                   <HeaderStyle BackColor="#FF914C" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                      <PagerStyle CssClass="pagination-ys" />
               </asp:GridView>

           </div>
           <br />


       </asp:Panel>
   </div>

    <div class="tab-content" style="height: 24px">
        <div role="tabpanel" class="tab-pane fade" id="PIC" style="text-align: center">
         
        </div>
        <div role="tabpanel" class="tab-pane fade" id="QCA" style="text-align: center">
           
        </div>
        <div role="tabpanel" class="tab-pane fade" id="FP" style="text-align: center">
         
        </div>
        <%--added by 13486--%>
        <div role="tabpanel" class="tab-pane fade" id="QCFA" style="text-align: center">
           
        </div>
    </div>

</asp:Content>
