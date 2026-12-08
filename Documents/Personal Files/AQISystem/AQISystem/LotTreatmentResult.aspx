<%@ Page Title="Lot Treatment Result" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="LotTreatmentResult.aspx.vb" Inherits="AQISystem.LotTreatmentResult" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .modalBackGround
        {
            background-color:black;
            opacity:0.6;
        }
    </style>
    <br /><br />
    <table class="nav-justified">
               <tr>
                   <td class="auto-style135">
                       <asp:Label ID="lblAlarm" runat="server" CssClass="auto-style4" 
                           Text="Alarm Message" Visible="False"></asp:Label>
                    </td>
               </tr>
               <tr>
                   <td class="auto-style5">
                       <br /><br />
                       <asp:Label ID="Label1" runat="server" CssClass="auto-style4" 
                           Text="Lot Treatment Result"></asp:Label>
                    <asp:GridView ID="dgvLotTreatment" runat="server" Width="100%" 
                        AutoGenerateColumns="False" Font-Size="Small" OnRowCommand="dgvLotTreatment_RowCommand" DataKeyNames="LotNumber,HasuuSplit,HasuuRecalled,HasuuGoodQty,HasuuGoodNGQty,Remarks">
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkSelect" Text="Select" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Select"><i class="bi bi-check-circle-fill"></i> Select</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkRelease" Text="Release Lot" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Release" OnClientClick="return confirm('Are you sure you want to release this lot on RAIS?')" ><i class="bi bi-check-circle-fill"></i> Release Lot</asp:LinkButton>
                                    <%--<asp:LinkButton ID="QCInstruction" Text="Release Lot" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="Release" data-toggle="modal" data-target="#forImprovement"><i class="bi bi-layer-forward"></i> Release Lot</asp:LinkButton>--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PDDate" HeaderText="PD Date" />
                            <asp:BoundField DataField="Package" HeaderText="Package" />
                            <asp:BoundField DataField="DeviceName" HeaderText="Device Name" />
                            <asp:BoundField DataField="LotNumber" HeaderText="Lot Number" />
                            <asp:BoundField DataField="GoodQty" HeaderText="Qty" />
                            <asp:BoundField DataField="NGQty" HeaderText="NG Qty" />
                            <asp:BoundField DataField="HasuuSplit" HeaderText="Hasuu Split?" />
                            <asp:BoundField DataField="HasuuRecalled" HeaderText="Hasuu Recalled" />
                            <asp:BoundField DataField="HasuuGoodQty" HeaderText="Has Qty" />
                            <asp:BoundField DataField="HasuuGoodNGQty" HeaderText="NG Qty" />
                            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                            <asp:BoundField DataField="ReleaseBy" HeaderText="Release By" />
                        </Columns>
                        <HeaderStyle BackColor="Black" ForeColor="White" HorizontalAlign="Justify" 
                            VerticalAlign="Middle" />
                    </asp:GridView>
                       <br />
                       <div class="container">
                           <div class="col-md-3">
                               <asp:LinkButton ID="btnLTR" runat="server" CssClass="btn btn-success btn-lg" width="150px">Lot Treatment</asp:LinkButton>
                               <br /><br />
                               <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">View</asp:LinkButton>
                               <br /><br />
                               <asp:LinkButton ID="btnLTRSign" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">Sign</asp:LinkButton>
                           </div>
                           <div class="col-md-3">
                               <asp:LinkButton ID="btn4mAnalysis" runat="server" CssClass="btn btn-success btn-lg" width="150px">4M Analysis</asp:LinkButton>
                               <br /><br />
                               <asp:LinkButton ID="btnView2" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">View</asp:LinkButton>
                               <br /><br />
                               <asp:LinkButton ID="btn4mSign" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">Sign</asp:LinkButton>
                           </div>
                           <div class="col-md-3">
                               <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-success btn-lg" width="150px">Edit Lots</asp:LinkButton>
                               <br /><br />
            <%--                    <asp:LinkButton ID="btnOcCase" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">Occurance Case</asp:LinkButton>
                                <br /><br />
                                <asp:LinkButton ID="btnCMOcCase" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">Countermeasure for Occurence Cause</asp:LinkButton>
                               <br /><br />
                                 <asp:LinkButton ID="btnOfCase" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">Outflow Cause</asp:LinkButton>
                                 <br /><br />
                                 <asp:LinkButton ID="btnCMOfCase" runat="server" CssClass="btn btn-warning btn-lg" width="150px" style="height: 45px">Countermeasure for Outflow Cause</asp:LinkButton>--%>
                           </div>
                           <div class="col-md-3">
                               <asp:LinkButton ID="btnEndTreatment" runat="server" CssClass="btn btn-primary btn-lg" width="150px" OnClientClick="return confirm('Are you sure you want to end Lot Treatment Progress?')">End Treatment</asp:LinkButton>
                           </div>
                       </div> 
    </table>
    <%--<asp:TextBox ID="txtCounterOccCause1" runat="server" Height="90px" TextMode="MultiLine" Width="90%"></asp:TextBox>--%>
    <div class="container">
        <div class="row">
            <div class="col-sm-12">
                <div class="modal fade" id="forImprovement">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h3 style="color:maroon"><i class="bi bi-exclamation-square"></i> Page under construction</h3>
                            </div>
                            <div class="modal-body"  style="height:80px">
                                <div class="col-md-12">
                                    <h5>This feature is not yet activated. Please wait until further notice.</h5>
                                    <h5>We are waiting for REPI ISD Team to connect on RAIS System.</h5>
                                </div>
                            </div>
                            <%--<asp:FileUpload ID="fuRDA" runat="server" accept=".jpg,.jpeg,.png,.pdf" />--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <br />
    <%-- <asp:Button ID="btnRDA" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />--%>
        <br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br />
    <br />
    <%--Defect Cause and Countermeasure--%>
    <asp:Label ID="Label7" runat="server" Text=""></asp:Label>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" BackgroundCssClass="modalBackGround" TargetControlID="Label7" PopupControlID="modalPan" runat="server">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Label ID="Label8" runat="server" Text=""></asp:Label>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" BackgroundCssClass="modalBackGround" TargetControlID="Label8" PopupControlID="modalLOTR" runat="server">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Label ID="Label9" runat="server" Text=""></asp:Label>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" BackgroundCssClass="modalBackGround" TargetControlID="Label9" PopupControlID="modalDCC" runat="server">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Label ID="Label17" runat="server" Text=""></asp:Label>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender4" BackgroundCssClass="modalBackGround" TargetControlID="Label17" PopupControlID="modalEdit" runat="server">
    </ajaxToolkit:ModalPopupExtender>
    <%--<asp:TextBox ID="txtCounterOccCause1" runat="server" Height="90px" TextMode="MultiLine" Width="90%"></asp:TextBox>--%>
    <br />
    <asp:Panel ID="modalEdit" runat="server" style="width:900px; height:600px;">
        <div style="background-color:black; color:white; padding:2px;" class="text-center">
            <strong>
            <asp:Label ID="Label10" runat="server" Font-Size="X-Large">Edit Lots</asp:Label>
            </strong>
        </div>
        <div style="background-color:white;" class="auto-style108">
        <br />
            <div class="row">
                <div class="text-center">
                    <asp:GridView ID="dgvAffectedLotsInMachine" runat="server" Width="100%" AutoGenerateColumns="False" Font-Size="Small" DataKeyNames="Startdate,TYPe_name,Rohm_model_name,Assylotno">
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
                        <HeaderStyle BackColor="Black" ForeColor="White" HorizontalAlign="Justify" VerticalAlign="Middle" />
                    </asp:GridView>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-sm-3"></div>
                <div class="col-sm-1">
                    <asp:Label ID="Label18" runat="server" Text="+ Lots :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-2">
                        <asp:TextBox ID="txtPlusLots" runat="server" Width="100%" Font-Size="Large" TextMode="Number"></asp:TextBox>
                </div>
                <div class="col-sm-1">
                    <asp:Label ID="Label23" runat="server" Text="- Lots :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-2">
                        <asp:TextBox ID="txtMinusLots" runat="server" Width="100%" Font-Size="Large" TextMode="Number"></asp:TextBox>
                </div>
                <div class="col-sm-3"></div>
            </div>
            <div class="row">
                <div class="col-sm-3"></div>
                <div class="col-sm-3">
                    <asp:Label ID="Label21" runat="server" Text="Lot No :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <asp:Label ID="lblLotNo" runat="server" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-3"></div>
            </div>
            <div class="row">
                <div class="col-sm-3"></div>
                <div class="col-sm-3">
                    <asp:Label ID="Label19" runat="server" Text="Machine No :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <asp:Label ID="lblMachineNo" runat="server" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-3"></div>
            </div>
            <div class="row">
                <div class="col-sm-3"></div>
                <div class="col-sm-3">
                    <asp:Label ID="Label20" runat="server" Text="Process :" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-3">
                    <asp:Label ID="lblProcess" runat="server" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-sm-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="text-center">
                    <asp:Button ID="btnSearchLot" CssClass="btn btn-success btn-lg" runat="server" Text="Search"/>
                </div>
            </div>
        </div>
        <div style="background-color:black; color:white; padding:2px;" class="text-right">
            <asp:Button ID="btnSaveEdit" CssClass="btn btn-success btn-lg" runat="server" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="Save"/>
            &nbsp;&nbsp;
            <asp:Button ID="btnCancelEdit" CssClass="btn btn-danger btn-lg" runat="server" Text="Cancel"/>
            &nbsp;
        </div>
    </asp:Panel>
    <asp:Panel ID="modalPan" runat="server" style="width:600px; height:310px;">
        <div style="background-color:white; color:black; padding:2px;" class="text-center">
        <strong>
            <%--added by 13486 manual--%>
            <table class="auto-style35">   
                <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style39" colspan="2">
                        <strong>
                            <asp:Label ID="lblLotNumber" runat="server" Font-size="Large"></asp:Label>
                        </strong></td>
                    <td class="auto-style40"></td>
                </tr>
                 <tr>
                     <td class="auto-style40"></td>
                     <td class="auto-style25"><strong>
                         <asp:Label ID="Label22" runat="server" Text="Qty"></asp:Label>
                         </strong></td>
                     <td class="auto-style25">
                         <asp:TextBox ID="TextBox1" runat="server" Enabled="True"></asp:TextBox>
                     </td>
                     <td class="auto-style40"></td>
                 </tr>
                 <tr>
                     <td class="auto-style40"></td>
                     <td class="auto-style25"><strong>
                         <asp:Label ID="Label24" runat="server" Text="NG Qty"></asp:Label>
                         </strong></td>
                     <td class="auto-style25">
                         <asp:TextBox ID="TextBox2" runat="server" Enabled="True"></asp:TextBox>
                     </td>
                     <td class="auto-style40"></td>
                 </tr>
            </table>
        </strong>
        </div>
             
        <div style="background-color:black; color:white; padding:2px;" class="text-center">

            <strong>
            <asp:Label ID="lblLotNumber18" runat="server" Font-Size="X-Large">No need to fill up if there is no hasuu split</asp:Label>
            </strong>
        </div>
        <div style="background-color:white;" class="auto-style34">
            <table class="auto-style41">
                <tr>
                    <%--<td class="auto-style39" colspan="2">
                        <strong>
                            <asp:Label ID="lblLotNumber" runat="server" Font-Size="Medium"></asp:Label>
                        </strong></td>--%>
                    <td class="auto-style39"></td>
                </tr>
                <tr>
                    <td class="auto-style32">&nbsp;</td>
                    <td class="text-center" colspan="2"></td>
                    <td class="auto-style32">&nbsp;</td>
                </tr>
             <%--   <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style39" colspan="2">
                        <strong>
                            <asp:Label ID="lblLotNumber" runat="server" Font-Size="Medium"></asp:Label>
                        </strong></td>
                    <td class="auto-style40"></td>
                </tr>--%>
                <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style25"><strong>
                        <asp:Label ID="Label2" runat="server" Text="Hasuu Split?"></asp:Label>
                        </strong></td>
                    <td class="auto-style25">
                        <asp:RadioButtonList ID="rbHasuuSplit" runat="server" Enabled="False" RepeatDirection="Horizontal" Width="100%">
                            <asp:ListItem>No</asp:ListItem>
                            <asp:ListItem>Yes</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td class="auto-style40"></td>
                </tr>
                <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style25"><strong>
                        <asp:Label ID="Label3" runat="server" Text="Hasuu Recalled"></asp:Label>
                        </strong></td>
                    <td class="auto-style25">
                        <asp:RadioButtonList ID="rbHasuuRecalled" runat="server" Enabled="False" RepeatDirection="Horizontal" Width="100%">
                            <asp:ListItem>Done</asp:ListItem>
                            <asp:ListItem>Not Done</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td class="auto-style40"></td>
                </tr>
                <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style25"><strong>
                        <asp:Label ID="Label4" runat="server" Text="Hasuu Qty"></asp:Label>
                        </strong></td>
                    <td class="auto-style25">
                        <asp:TextBox ID="txtHasuuQty" runat="server" Enabled="False"></asp:TextBox>
                    </td>
                    <td class="auto-style40"></td>
                </tr>
                <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style25"><strong>
                        <asp:Label ID="Label5" runat="server" Text="NG Qty"></asp:Label>
                        </strong></td>
                    <td class="auto-style25">
                        <asp:TextBox ID="txtNGQty" runat="server" Enabled="False"></asp:TextBox>
                    </td>
                    <td class="auto-style40"></td>
                </tr>
                <tr>
                    <td class="auto-style40"></td>
                    <td class="auto-style25"><strong>
                        <asp:Label ID="Label6" runat="server" Text="Remarks"></asp:Label>
                        </strong></td>
                    <td class="auto-style25">
                        <asp:TextBox ID="txtRemarks" runat="server" Enabled="False"></asp:TextBox>
                    </td>
                    <td class="auto-style40"></td>
                </tr>


            </table>
        </div>
        <div style="background-color:black; color:white; padding:2px;" class="text-right">
            <asp:Button ID="btnSave" CssClass="btn btn-success btn-lg" runat="server" Enabled="False" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="Save"/>
            &nbsp;&nbsp;
            <asp:Button ID="btnClose" CssClass="btn btn-danger btn-lg" runat="server" Text="Cancel"/>
            &nbsp;
        </div>
    </asp:Panel>
    <asp:Panel ID="modalLOTR" runat="server" Height="723px" Width="1010px">
       
        <div style="background-color:black; padding:2px;" class="auto-style42">
            Lot Treatment Result
        </div>
        <div style="background-color:white;" class="auto-style43">
        
            <table class="nav-justified">
                <tr>
                    <td class="auto-style65">&nbsp;</td>
                    <td class="auto-style112">
                        <asp:Label ID="idlabel" runat="server" Text="Label" Visible="False"></asp:Label>
                    </td>
                    <td class="auto-style113"></td>
                    <td class="auto-style114"></td>
                    <td></td>
                    <td class="auto-style116"></td>
                    <td class="auto-style114"></td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td class="auto-style63"></td>
                    <td class="auto-style66"><strong>
                        <asp:Label ID="lblLotNumber19" runat="server">Identification of Affected Lots</asp:Label>
                        </strong></td>
                    <td class="auto-style55"><strong>
                        <asp:Label ID="lblLotNumber20" runat="server">From </asp:Label>
                        </strong></td>
                    <td class="auto-style18">
                        <asp:Label ID="lblLotFrom" runat="server"></asp:Label>
                    </td>
                    <td class="auto-style23"></td>
                    <td class="auto-style60"><strong>
                        <asp:Label ID="lblLotNumber21" runat="server">To</asp:Label>
                        </strong></td>
                    <td class="auto-style18">
                        <asp:Label ID="lblLotTo" runat="server"></asp:Label>
                    </td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td class="auto-style63">&nbsp;</td>
                    <td class="auto-style56"><strong>
                        <asp:Label ID="lblLotNumber22" runat="server">Basis of Identification</asp:Label>
                        </strong></td>
                    <td class="auto-style64">
                        <asp:TextBox ID="txtBasisOfIdentification" runat="server" Width="98%"></asp:TextBox>
                    </td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style23"></td>
                </tr>
            </table>
            
            <table class="nav-justified">
                <tr>
                    <td class="auto-style65">&nbsp;</td>
                    <td class="auto-style67"><strong>
                        <asp:Label ID="lblLotNumber4" runat="server">Necessity to retrieve shipped out lots</asp:Label>
                        </strong></td>
                    <td class="auto-style68">
                        <asp:RadioButtonList ID="rbNecessity" runat="server" RepeatDirection="Horizontal" Width="100%">
                            <asp:ListItem>No</asp:ListItem>
                            <asp:ListItem>Need</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td class="auto-style74"></td>
                    <td class="auto-style75"></td>
                    <td class="auto-style69"></td>
                    <td class="auto-style122">&nbsp;</td>
                    <td class="auto-style122"></td>
                    <td class="auto-style122"></td>
                    <td class="auto-style122"></td>
                    <td class="auto-style122"></td>
                    <td class="auto-style122"></td>
                    <td class="auto-style122"></td>
                </tr>
                <tr>
                    <td class="auto-style123"></td>
                    <td class="auto-style124"><strong>
                        <asp:Label ID="lblLotNumber5" runat="server">Issue &quot;Retrieval Request&quot;</asp:Label>
                        </strong></td>
                    <td class="auto-style125"></td>
                    <td class="auto-style131"></td>
                    <td class="auto-style131"></td>
                    <td class="auto-style131"></td>
                    <td class="auto-style131"></td>
                    <td class="auto-style131"></td>
                    <td class="auto-style131"></td>
                    <td class="auto-style131"></td>
                </tr>
                <tr>
                    <td class="auto-style127"></td>
                    <td class="auto-style128"><strong>
                        <asp:Label ID="lblLotNumber6" runat="server">Date Issued</asp:Label>
                        </strong></td>
                    <td class="auto-style129">
                        <asp:TextBox ID="txtDateIssued" runat="server" TextMode="Date" Width="150px"></asp:TextBox>
                    </td>
                    <td class="auto-style130"></td>
                    <td class="auto-style130"></td>
                    <td class="auto-style130"></td>
                    <td class="auto-style130"></td>
                    <td class="auto-style130"></td>
                    <td class="auto-style130"></td>
                    <td class="auto-style130"></td>
                </tr>
                <tr>
                    <td class="auto-style65"></td>
                    <td class="auto-style67"><strong>
                        <asp:Label ID="lblLotNumber7" runat="server">In-charge</asp:Label>
                        </strong></td>
                    <td class="auto-style134">
                        <asp:TextBox ID="txtIncharge" runat="server" Width="150px"></asp:TextBox>
                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td class="auto-style63">&nbsp;</td>
                    <td class="auto-style71">&nbsp;</td>
                    <td class="auto-style72">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                </tr>
            </table>
            
            <table class="nav-justified">
                <tr>
                    <td class="auto-style63">&nbsp;</td>
                    <td class="auto-style73">&nbsp;</td>
                    <td class="auto-style137">
                        <asp:CheckBoxList ID="cbOtherDocs" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem>Lot Slip</asp:ListItem>
                            <asp:ListItem>Work Record</asp:ListItem>
                            <asp:ListItem>PM Record</asp:ListItem>
                            <asp:ListItem>Inspection Record</asp:ListItem>
                            <asp:ListItem>Defect Analysis</asp:ListItem>
                        </asp:CheckBoxList>
                    </td>
                    <td class="auto-style136">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style63"></td>
                    <td class="auto-style73">&nbsp;</td>
                    <td class="auto-style137">
                        <%--<asp:FileUpload ID="fuRDA" runat="server" accept=".jpg,.jpeg,.png,.pdf" />--%>
                      
                    </td>
                     <td class="auto-style136">&nbsp;
                         <%-- <asp:Button ID="btnRDA" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />--%>
                    </td>
                    <td>&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                    <td class="auto-style23">&nbsp;</td>
                </tr>
            </table>
            <table class="auto-style138">
                <tr>
                    <td class="auto-style151">&nbsp;</td>
                    <td class="auto-style153"><strong>v
                        <asp:Label ID="lblLotNumber8" runat="server">Recording document attached</asp:Label>
                        </strong></td>
                    <td class="auto-style140">
                        &nbsp;<td class="auto-style141">
                            <asp:Button ID="btnRDA" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                        </td>
                        <td class="auto-style142">
                            <asp:FileUpload ID="fuRDA" runat="server" accept=".jpg,.jpeg,.png,.pdf" Width="200px" />
                        </td>
                        <td class="auto-style30">
                            <asp:Label ID="Label34" runat="server" Font-Bold="False" Font-Italic="True" Text=".jpg,.jpeg,.png,.pdf files"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td class="auto-style152"></td>
                    <td class="auto-style145"><strong>
                        <asp:Label ID="lblLotNumber23" runat="server">Other document attached</asp:Label>
                        </strong></td>
                    <td class="auto-style146">
                        <asp:TextBox ID="txtOtherDocs" runat="server" Width="150px" placeholder="BM" style="text-align:center;"></asp:TextBox>
                        <td class="auto-style147">
                            <asp:Button ID="btnopenother1" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                        </td>
                        <td class="auto-style148">
                            <asp:FileUpload ID="odtOthers1" runat="server" accept=".jpg,.jpeg,.png,.pdf" Width="200px" />
                        </td>
                        <td class="auto-style149">
                            <asp:Label ID="Label25" runat="server" Font-Bold="False" Font-Italic="True" Text=".jpg,.jpeg,.png,.pdf files"></asp:Label>
                        </td>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style151">&nbsp;</td>
                    <td class="auto-style153">&nbsp;</td>
                    <td class="auto-style140">
                        <asp:TextBox ID="txtOtherDocs2" runat="server" Width="150px" placeholder="TRC/Insp Record" style="text-align:center;"></asp:TextBox>
                    <td class="auto-style141">
                        <asp:Button ID="btnopenother2" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                    </td>
                        <td class="auto-style142">
                            <asp:FileUpload ID="odtOthers2" runat="server" accept=".jpg,.jpeg,.png,.pdf" Width="200px" />
                        </td>
                        <td class="auto-style23">
                            <asp:Label ID="Label26" runat="server" Font-Bold="False" Font-Italic="True" Text=".jpg,.jpeg,.png,.pdf files"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td class="auto-style151"></td>
                    <td class="auto-style153">&nbsp;</td>
                    <td class="auto-style140">
                        <asp:TextBox ID="txtOtherDocs3" runat="server" Width="150px" placeholder="PD History" style="text-align:center;"></asp:TextBox>
                    <td class="auto-style141">
                        <asp:Button ID="btnopenother3" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                    </td>
                        <td class="auto-style142">
                            <asp:FileUpload ID="odtOthers3" runat="server" accept=".jpg,.jpeg,.png,.pdf" Width="200px" />
                        </td>
                        <td class="auto-style23">
                            <asp:Label ID="Label27" runat="server" Font-Bold="False" Font-Italic="True" Text=".jpg,.jpeg,.png,.pdf files"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td class="auto-style151"></td>
                    <td class="auto-style153">&nbsp;</td>
                    <td class="auto-style140">
                        <asp:TextBox ID="txtOtherDocs4" runat="server" Width="150px" placeholder="Lotslip" style="text-align:center;"></asp:TextBox>
                    <td class="auto-style141">
                        <asp:Button ID="btnopenother4" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                    </td>
                        <td class="auto-style142">
                            <asp:FileUpload ID="odtOthers4" runat="server" accept=".jpg,.jpeg,.png,.pdf" Width="200px" />
                        </td>
                        <td class="auto-style23">
                            <asp:Label ID="Label28" runat="server" Font-Bold="False" Font-Italic="True" Text=".jpg,.jpeg,.png,.pdf files"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td class="auto-style151"></td>
                    <td class="auto-style153">&nbsp;</td>
                    <td class="auto-style140">
                        <asp:TextBox ID="txtOtherDocs5" runat="server" Width="150px" placeholder="Others 1" style="text-align:center;"></asp:TextBox>
                    <td class="auto-style141">
                        <asp:Button ID="btnopenother5" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                    </td>
                        <td class="auto-style142">
                            <asp:FileUpload ID="odtOthers5" runat="server" accept=".jpg,.jpeg,.png,.pdf" Width="200px" />
                        </td>
                        <td class="auto-style23">
                            <asp:Label ID="Label29" runat="server" Font-Bold="False" Font-Italic="True" Text=".jpg,.jpeg,.png,.pdf files"></asp:Label>
                        </td>
                </tr>
            </table>
            
            <table class="nav-justified">
                <tr>
                    <td class="auto-style63"></td>
                    <td class="auto-style71"></td>
                    <td class="auto-style30"></td>
                    <td class="auto-style23"></td>
                </tr>
                <tr>
                    <td class="auto-style63"></td>
                    <td class="auto-style71"><strong>
                        <asp:Label ID="lblLotNumber24" runat="server">Lot Judgement</asp:Label>
                        </strong></td>
                    <td class="auto-style30"></td>
                    <td class="auto-style23"></td>
                </tr>
                <tr>
                    <td class="auto-style63"></td>
                    <td class="auto-style71"><strong>
                        <asp:Label ID="lblLotNumber25" runat="server">Reliability</asp:Label>
                        </strong></td>
                    <td class="auto-style30">
                        <asp:TextBox ID="txtReliability" runat="server" Width="150px"></asp:TextBox>
                    </td>
                    <td class="auto-style23">
                        <asp:RadioButtonList ID="rbReliability" runat="server" RepeatDirection="Horizontal" Width="150px">
                            <asp:ListItem>OK</asp:ListItem>
                            <asp:ListItem>NG</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style63"></td>
                    <td class="auto-style71"></td>
                    <td class="auto-style30">
                        <asp:FileUpload ID="fuReliability" runat="server" accept=".pdf" />
                        <asp:Button ID="btnReliability" runat="server" BorderStyle="None" ForeColor="White" Text="Open File" Width="72px" />
                        <asp:Label ID="Labelc" runat="server" Font-Bold="False" Font-Italic="True" Text=".pdf files"></asp:Label>
                    </td>
                    <td></td>
                    <td class="auto-style23"></td>
                </tr>
            </table>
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
<table class="nav-justified">
    <tr>
        <td class="auto-style63"></td>
        <td class="auto-style83"><strong>
            <asp:Label ID="lblLotNumber15" runat="server">Identification of Occurence</asp:Label>
            </strong></td>
        <td class="auto-style84">
            <asp:TextBox ID="txtIdentificationOfOcc" runat="server" Width="150px"></asp:TextBox>
        </td>
        <td class="auto-style23">
            <asp:RadioButtonList ID="rbIdentificationOfOcc" runat="server" RepeatDirection="Horizontal" Width="150px">
                <asp:ListItem>OK</asp:ListItem>
                <asp:ListItem>NG</asp:ListItem>
            </asp:RadioButtonList>
        </td>
    </tr>
</table>
<table class="nav-justified">
    <tr>
        <td class="auto-style63"></td>
        <td class="auto-style83"><strong>
            <asp:Label ID="lblLotNumber16" runat="server">Lifting of Banned Label</asp:Label>
            </strong></td>
        <td class="auto-style85">
            <asp:TextBox ID="txtLifting" runat="server" Width="150px"></asp:TextBox>
        </td>
        <td class="auto-style23">
            <asp:RadioButtonList ID="rbLifting" runat="server" RepeatDirection="Horizontal" Width="150px">
                <asp:ListItem>OK</asp:ListItem>
                <asp:ListItem>NG</asp:ListItem>
            </asp:RadioButtonList>
        </td>
    </tr>
    <tr>
        <td class="auto-style63">&nbsp;</td>
        <td class="auto-style83"><strong>
            <asp:Label ID="lblLotNumber17" runat="server">Lot Judgement</asp:Label>
            </strong></td>
        <td class="auto-style85">&nbsp;</td>
        <td class="auto-style23">
            <asp:RadioButtonList ID="rbLotJud" runat="server" RepeatDirection="Horizontal" Width="150px">
                <asp:ListItem>Proceed</asp:ListItem>
                <asp:ListItem>Lot Out</asp:ListItem>
            </asp:RadioButtonList>
        </td>
    </tr>
</table>
            </div>
            
            
        </div>
        <div style="background-color:black; color:white; padding:2px; " class="auto-style117">
            <asp:Button ID="btnForSignLotTreatment" CssClass="btn btn-primary btn-lg" runat="server" Text="For Signatory"
                                       OnClientClick="return confirm('Are you sure you want to save this record?')" />
            &nbsp;&nbsp;
            <asp:Button ID="btnSave2" runat="server" CssClass="btn btn-success btn-lg" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="Save" />
            &nbsp;&nbsp;
            <asp:Button ID="btnCancelLTR" CssClass="btn btn-danger btn-lg" runat="server" Text="Cancel" />
            &nbsp;</div>
    </asp:Panel>
    <%--Defect Cause and Countermeasure--%>

   



    <asp:Panel ID="modalDCC" runat="server" style="width:900px; height:633px;">
        <div style="background-color:black; padding:2px;" class="auto-style42">
            Defect Cause and Countermeasure
        </div>
        <div style="background-color:white;" class="auto-style88">
            <table class="nav-justified">
                <tr>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        <asp:Label ID="idlabel0" runat="server" Text="Label" Visible="False"></asp:Label>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        &nbsp;</td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92"><strong>
                        <asp:Label ID="lblLotNumber36" runat="server">Occurence Cause</asp:Label>
                        </strong></td>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92"><strong>
                        <asp:Label ID="lblLotNumber41" runat="server">Countermeasure for Occurence Cause</asp:Label>
                        </strong></td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                </tr>

                <tr>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        <table class="nav-justified">
                            <tr>
                                <td colspan="7">
                                    <br />
                                    <ajaxToolkit:ComboBox ID="txtOccCause" runat="server"  Width="220px">
                                    </ajaxToolkit:ComboBox>
                                    <br />
                                    <asp:Label ID="Label42" runat="server" Text="Add New Occurence Cause"></asp:Label>
                                    <asp:TextBox ID="txtAddOccCause" runat="server" Width="220px" ToolTip="Add an option to Collection"></asp:TextBox>
                                    <asp:Button ID="btnAddOccCause" runat="server" BackColor="#00CC66" Font-Size="X-Small" ForeColor="White" Height="24px" Text="Add" Width="56px" BorderStyle="None" />
                                </td>
                            </tr>
                            <tr>
                                <td><strong>
                                    <asp:Label ID="lblLotNumber37" runat="server" Font-Size="XX-Small">Annex Doc.</asp:Label>
                                    </strong></td>
                                <td><strong>
                                    <asp:RadioButtonList ID="rbOccurenceCause" runat="server" Font-Size="XX-Small" RepeatDirection="Horizontal" Width="100%">
                                        <asp:ListItem>None</asp:ListItem>
                                        <asp:ListItem>Yes</asp:ListItem>
                                    </asp:RadioButtonList>
                                    </strong></td>
                                <td style="width:7%">&nbsp;</td>
                                <td style="width:10%">
                                    &nbsp;</td>
                                <td style="width:8%">&nbsp;</td>
                                <td class="auto-style155">
                                    &nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                            <tr>
                                <td><strong>
                                    <asp:Label ID="lblLotNumber49" runat="server" Font-Size="XX-Small">No.</asp:Label>
                                    <asp:TextBox ID="txtOccCauseNo1" runat="server" Font-Size="XX-Small" TextMode="Number" Width="50px"></asp:TextBox>
                                    &nbsp;&nbsp; ~</strong></td>
                                <td><strong>&nbsp;<asp:Label ID="lblLotNumber50" runat="server" Font-Size="XX-Small">No.</asp:Label>
                                    <asp:TextBox ID="txtOccCauseNo2" runat="server" Font-Size="XX-Small" TextMode="Number" Width="50px"></asp:TextBox>
                                    </strong></td>
                                <td colspan="4">
                                    <asp:FileUpload ID="fuOccC" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                                </td>
                                <td style="width:2%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td colspan="4">
                                    <asp:Button ID="btnfuOccC" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                                    &nbsp;<asp:Label ID="Label39" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                                </td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        <table class="auto-style158">
                            <tr>
                                <td colspan="6">
                                    <%--<asp:TextBox ID="txtCounterOccCause1" runat="server" Height="90px" TextMode="MultiLine" Width="90%"></asp:TextBox>--%>
                                    <ajaxToolkit:ComboBox ID="txtCounterOccCause" runat="server"  Width="220px">
                                    </ajaxToolkit:ComboBox>
                                    <br />
                                    <asp:Label ID="Label43" runat="server" Visible="false" Text="Add New Countermeasure for Occ. Cause"></asp:Label>
                                    <asp:TextBox ID="txtAddCounterOccCause" runat="server" Width="220px" Visible="false" ToolTip="Add an option to Collection" ></asp:TextBox>
                                    <asp:Button ID="btnAddCountOccCause" runat="server" BackColor="#00CC66" Font-Size="X-Small" ForeColor="White" Height="24px" Text="Add" Width="56px" BorderStyle="None" Visible="false" />
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style90"><strong>
                                    <asp:Label ID="Label13" runat="server" Font-Size="XX-Small">Annex Doc.</asp:Label>
                                    </strong></td>
                                <td style="width:5%"><strong>
                                    <asp:RadioButtonList ID="rbCounterOccCause" runat="server" Font-Size="XX-Small" RepeatDirection="Horizontal" Width="114px">
                                        <asp:ListItem>With</asp:ListItem>
                                        <asp:ListItem>Without</asp:ListItem>
                                    </asp:RadioButtonList>
                                    </strong></td>
                                <td class="auto-style154">&nbsp;</td>
                                <td style="width:10%">&nbsp;</td>
                                <td class="text-right">&nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style90">&nbsp;</td>
                                <td style="width:5%">
                                    <asp:FileUpload ID="fuCOccC" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                                </td>
                                <td class="auto-style154">&nbsp;</td>
                                <td style="width:10%">
                                    &nbsp;</td>
                                <td class="text-right">&nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style90">&nbsp;</td>
                                <td style="width:5%">
                                    <asp:Button ID="btnfuCOccC" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                                    &nbsp;<asp:Label ID="Label40" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                                </td>
                                <td class="auto-style154">&nbsp;</td>
                                <td style="width:10%">&nbsp;</td>
                                <td class="text-right">&nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:8%">
                        <table class="nav-justified">
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtInchargeOccCause" runat="server" Font-Size="Small" Height="21px" Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="text-center"><strong>
                                    <asp:Label ID="Label11" runat="server" Font-Size="XX-Small">In-charge</asp:Label>
                                    </strong></td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:8%">
                        <table class="nav-justified">
                            <tr>
                                <td>
                                    &nbsp;
                                    <asp:TextBox ID="txtDeadlineOccCause" runat="server" Font-Size="Small" Height="21px" TextMode="Date" Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="text-center"><strong>
                                    <asp:Label ID="Label12" runat="server" Font-Size="XX-Small">Deadline</asp:Label>
                                    </strong></td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        &nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">&nbsp;</td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92"><strong>
                        <asp:Label ID="lblLotNumber51" runat="server">Outflow Cause</asp:Label>
                        </strong></td>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92"><strong>
                        <asp:Label ID="lblLotNumber52" runat="server">Countermeasure for Outflow Cause</asp:Label>
                        </strong></td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:8%">&nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        <table class="nav-justified">
                            <tr>
                                <td colspan="7">
                                    <br />
                                    <ajaxToolkit:ComboBox ID="txtOutflowCause" runat="server"  Width="220px">
                                    </ajaxToolkit:ComboBox>
                                    <br />
                                    <asp:Label ID="Label44" runat="server" Text="Add New Outflow Cause"></asp:Label>
                                    <asp:TextBox ID="txtAddOutflowCause" runat="server" Visible="false" Width="220px" ToolTip="Add an option to Collection"></asp:TextBox>
                                    <asp:Button ID="btnAddOutCause" runat="server" BackColor="#00CC66" Font-Size="X-Small" ForeColor="White" Height="24px" Text="Add" Width="56px" BorderStyle="None" />
                                </td>
                            </tr>
                            <tr>
                                <td><strong>
                                    <asp:Label ID="lblLotNumber53" runat="server" Font-Size="XX-Small">Annex Doc.</asp:Label>
                                    </strong></td>
                                <td><strong>
                                    <asp:RadioButtonList ID="rbOutflowCause" runat="server" Font-Size="XX-Small" RepeatDirection="Horizontal" Width="100%">
                                        <asp:ListItem>None</asp:ListItem>
                                        <asp:ListItem>Yes</asp:ListItem>
                                    </asp:RadioButtonList>
                                    </strong></td>
                                <td style="width:7%">&nbsp;</td>
                                <td style="width:10%">&nbsp;</td>
                                <td style="width:8%">&nbsp;</td>
                                <td class="auto-style156">&nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                            <tr>
                                <td><strong>
                                    <asp:Label ID="lblLotNumber54" runat="server" Font-Size="XX-Small">No.</asp:Label>
                                    <asp:TextBox ID="txtOutFlowNo1" runat="server" Font-Size="XX-Small" TextMode="Number" Width="50px"></asp:TextBox>
                                    &nbsp;&nbsp; ~</strong></td>
                                <td><strong>&nbsp;<asp:Label ID="lblLotNumber55" runat="server" Font-Size="XX-Small">No.</asp:Label>
                                    <asp:TextBox ID="txtOutFlowNo2" runat="server" Font-Size="XX-Small" TextMode="Number" Width="50px"></asp:TextBox>
                                    </strong></td>
                                <td colspan="4">
                                    <asp:FileUpload ID="fuOutC" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                                </td>
                                <td style="width:2%">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td colspan="4">
                                    <asp:Button ID="btnfuOutC" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                                    &nbsp;<asp:Label ID="Label37" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                                </td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                    <td class="auto-style92">
                        <table class="nav-justified">
                            <tr>
                                <td colspan="6">
                                    <%--<asp:TextBox ID="txtCounterOutflowCause1" runat="server" Height="90px" TextMode="MultiLine" Width="90%"></asp:TextBox>--%>
                                    <ajaxToolkit:ComboBox ID="txtCounterOutflowCause" runat="server"  Width="219px">
                                    </ajaxToolkit:ComboBox>
                                    <br />
                                    <asp:Label ID="Label45" runat="server" Visible="false" Text="Add New Countermeasure for Out. Cause"></asp:Label>
                                    <asp:TextBox ID="txtAddCounterOutflowCause" Visible="false" runat="server" Width="220px" ToolTip="Add an option to Collection"></asp:TextBox>
                                    <asp:Button ID="btnAddCountOutCause" Visible="false" runat="server" BackColor="#00CC66" Font-Size="X-Small" ForeColor="White" Height="24px" Text="Add" Width="56px" BorderStyle="None" />
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style90"><strong>
                                    <asp:Label ID="Label14" runat="server" Font-Size="XX-Small">Annex Doc.</asp:Label>
                                    </strong></td>
                                <td class="auto-style157"><strong>
                                    <asp:RadioButtonList ID="rbCounterOutflowCause" runat="server" Font-Size="XX-Small" RepeatDirection="Horizontal" Width="114px">
                                        <asp:ListItem>With</asp:ListItem>
                                        <asp:ListItem>Without</asp:ListItem>
                                    </asp:RadioButtonList>
                                    </strong></td>
                                <td style="width:7%">&nbsp;</td>
                                <td style="width:10%">&nbsp;</td>
                                <td class="text-right">&nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style90">&nbsp;</td>
                                <td class="auto-style157">
                                    <asp:FileUpload ID="fuCOutC" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                                </td>
                                <td style="width:7%">&nbsp;</td>
                                <td style="width:10%">&nbsp;</td>
                                <td class="text-right">
                                    &nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style90">&nbsp;</td>
                                <td class="auto-style157">
                                    <asp:Button ID="btnfuCOutC" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                                    &nbsp;<asp:Label ID="Label41" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                                </td>
                                <td style="width:7%">&nbsp;</td>
                                <td style="width:10%">&nbsp;</td>
                                <td class="text-right">&nbsp;</td>
                                <td style="width:2%">&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:8%">
                        <table class="nav-justified">
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtInchargeOutFlow" runat="server" Font-Size="Small" Height="21px" Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="text-center"><strong>
                                    <asp:Label ID="Label15" runat="server" Font-Size="XX-Small">In-charge</asp:Label>
                                    </strong></td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:8%">
                        <table class="nav-justified">
                            <tr>
                                <td>&nbsp;
                                    <asp:TextBox ID="txtDeadlineOutFlow" runat="server" Font-Size="Small" Height="21px" TextMode="Date" Width="90%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="text-center"><strong>
                                    <asp:Label ID="Label16" runat="server" Font-Size="XX-Small">Deadline</asp:Label>
                                    </strong></td>
                            </tr>
                        </table>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
            </table>

            <%--added by 13486--%>
             <table class="nav-justified">
     <tr>
         <td style="width:2%">&nbsp;</td>
         <td class="auto-style92">
             &nbsp;</td>
         <td style="width:2%">&nbsp;</td>
         <td class="auto-style92">&nbsp;</td>
         <td style="width:8%">&nbsp;</td>
         <td style="width:8%">&nbsp;</td>
         <td style="width:2%">&nbsp;</td>
     </tr>
     <tr>
         <td style="width:2%">&nbsp;</td>
         <td class="auto-style92"><strong>
             <asp:Label ID="Label30" runat="server">Lot Slip</asp:Label>
             </strong></td>
         <td style="width:2%">&nbsp;</td>
         <td class="auto-style92"><strong>
             <asp:Label ID="Label31" runat="server">Work Record</asp:Label>
             </strong></td>
         <td style="width:8%">&nbsp;</td>
         <td style="width:8%">&nbsp;</td>
         <td style="width:2%">&nbsp;</td>
        
     </tr>
     <tr>
         <td style="width:2%">&nbsp;</td>
         <td class="auto-style92">
             <table class="nav-justified">
      
                 <tr>
               
                     <td colspan="4">
                         <asp:FileUpload ID="FUloadLotSlip" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                     </td>
                     <td style="width:2%">
                         &nbsp;</td>
                 </tr>
                 <tr>
                     <td>&nbsp;</td>
                     <td>&nbsp;</td>
                     <td colspan="4">
                         <asp:Button ID="btnLotSlip" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                         &nbsp;<asp:Label ID="Label38" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                     </td>
                     <td style="width:2%">&nbsp;</td>
                 </tr>
             </table>
         </td>
         <td style="width:2%">&nbsp;</td>
         <td class="auto-style92">
             <table class="nav-justified">
                
                 <tr>
                     <td class="auto-style90">&nbsp;</td>
                     <td class="auto-style157">
                         <asp:FileUpload ID="FuLoadWorkRecord" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                     </td>
                     <td style="width:7%">&nbsp;</td>
                     <td style="width:10%">&nbsp;</td>
                     <td class="text-right">
                         &nbsp;</td>
                     <td style="width:2%">&nbsp;</td>
                 </tr>
                 <tr>
                     <td class="auto-style90">&nbsp;</td>
                     <td class="auto-style157">
                         <asp:Button ID="btnWorkRecord" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                         &nbsp;<asp:Label ID="Label48" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                     </td>
                     <td style="width:7%">&nbsp;</td>
                     <td style="width:10%">&nbsp;</td>
                     <td class="text-right">&nbsp;</td>
                     <td style="width:2%">&nbsp;</td>
                 </tr>
             </table>
         </td>
         <td style="width:2%">&nbsp;</td>
     </tr>
 </table>

                        <table class="nav-justified">
    <tr>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">
            &nbsp;</td>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">&nbsp;</td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:2%">&nbsp;</td>
    </tr>
    <tr>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92"><strong>
            <asp:Label ID="Label32" runat="server">PM Records</asp:Label>
            </strong></td>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92"><strong>
            <asp:Label ID="Label33" runat="server">Inspection Record</asp:Label>
            </strong></td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:2%">&nbsp;</td>
    </tr>
    <tr>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">
            <table class="nav-justified">
     
                <tr>
              
                    <td colspan="4">
                        <asp:FileUpload ID="FuLoadPMRecords" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                    </td>
                    <td style="width:2%">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td colspan="4">
                        <asp:Button ID="btnPMRecords" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                        &nbsp;<asp:Label ID="Label35" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
            </table>
        </td>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">
            <table class="nav-justified">
               
                <tr>
                    <td class="auto-style90">&nbsp;</td>
                    <td class="auto-style157">
                        <asp:FileUpload ID="FuInspRecord" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                    </td>
                    <td style="width:7%">&nbsp;</td>
                    <td style="width:10%">&nbsp;</td>
                    <td class="text-right">
                        &nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style90">&nbsp;</td>
                    <td class="auto-style157">
                        <asp:Button ID="btnInspRecord" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                        &nbsp;<asp:Label ID="Label36" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                    </td>
                    <td style="width:7%">&nbsp;</td>
                    <td style="width:10%">&nbsp;</td>
                    <td class="text-right">&nbsp;</td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
            </table>
        </td>
        <td style="width:2%">&nbsp;</td>
    </tr>
</table>
                                    <table class="nav-justified">
    <tr>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">
            &nbsp;</td>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">&nbsp;</td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:2%">&nbsp;</td>
    </tr>
    <tr>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92"><strong>
            <asp:Label ID="Label46" runat="server">Defects Analysis Sheet</asp:Label>
            </strong></td>
        <td style="width:2%">&nbsp;</td>
       
        <td style="width:8%">&nbsp;</td>
        <td style="width:8%">&nbsp;</td>
        <td style="width:2%">&nbsp;</td>
    </tr>
    <tr>
        <td style="width:2%">&nbsp;</td>
        <td class="auto-style92">
            <table class="nav-justified">
     
                <tr>
              
                    <td colspan="4">
                        <asp:FileUpload ID="FuLoadDASheet" runat="server" Font-Size="XX-Small" accept=".pdf"/>
                    </td>
                    <td style="width:2%">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td colspan="4">
                        <asp:Button ID="btnDASheet" runat="server" BorderStyle="None" Font-Size="XX-Small" ForeColor="White" Text="Open File" />
                        &nbsp;<asp:Label ID="Label49" runat="server" Font-Bold="True" Font-Size="XX-Small" Text=".pdf files"></asp:Label>
                    </td>
                    <td style="width:2%">&nbsp;</td>
                </tr>
            </table>
        </td>
        <td style="width:2%">&nbsp;</td>
        <td style="width:2%">&nbsp;</td>
    </tr>
</table>
            <%--13486 end--%>
            <table class="nav-justified">
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td class="text-center" colspan="6"><strong>
                        <asp:Label ID="lblLotNumber56" runat="server">4M Analysis</asp:Label>
                        <br />
                        </strong>
                        <asp:Label ID="lblLotNumber57" runat="server">*** Select applicable number from the list below ***</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style93"></td>
                    <td class="auto-style94"><strong>
                        <asp:Label ID="lblLotNumber58" runat="server">[ Man ]</asp:Label>
                        </strong></td>
                    <td class="auto-style94"><strong>
                        <asp:Label ID="lblLotNumber59" runat="server">[ Machine ]</asp:Label>
                        </strong></td>
                    <td class="auto-style94"><strong>
                        <asp:Label ID="lblLotNumber60" runat="server">[ Method ]</asp:Label>
                        </strong></td>
                    <td class="auto-style94"><strong>
                        <asp:Label ID="lblLotNumber61" runat="server">[ Material ]</asp:Label>
                        </strong></td>
                    <td class="auto-style93"></td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber62" runat="server" Font-Size="XX-Small">1. Ignorance of rules</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber68" runat="server" Font-Size="XX-Small">7. Sudden NG</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber73" runat="server" Font-Size="XX-Small">12. Rules exist</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber78" runat="server" Font-Size="XX-Small">16. No spec.</asp:Label>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber63" runat="server" Font-Size="XX-Small">2. Violation of the rule</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber69" runat="server" Font-Size="XX-Small">8. Chronic</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber74" runat="server" Font-Size="XX-Small">13. No rule exist</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber79" runat="server" Font-Size="XX-Small">17. Within spec.</asp:Label>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber64" runat="server" Font-Size="XX-Small">3. Careless Mistake</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber70" runat="server" Font-Size="XX-Small">9. Countermeasure pending</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber75" runat="server" Font-Size="XX-Small">14. Rule insufficient</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber80" runat="server" Font-Size="XX-Small">18. Outside spec.</asp:Label>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber65" runat="server" Font-Size="XX-Small">4. Obeyed the rule yet occured</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber71" runat="server" Font-Size="XX-Small">10. Adjustment miss</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber76" runat="server" Font-Size="XX-Small">15. Not applicable</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber81" runat="server" Font-Size="XX-Small">19. Expired</asp:Label>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber66" runat="server" Font-Size="XX-Small">5. Judgement Miss</asp:Label>
                    </td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber72" runat="server" Font-Size="XX-Small">11. Not applicable</asp:Label>
                    </td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber82" runat="server" Font-Size="XX-Small">20. Wrong Design / Selection</asp:Label>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber67" runat="server" Font-Size="XX-Small">6. Not applicable</asp:Label>
                    </td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">
                        <asp:Label ID="lblLotNumber83" runat="server" Font-Size="XX-Small">21. Not applicable</asp:Label>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:10%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:20%">&nbsp;</td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td class="auto-style95">&nbsp;</td>
                    <td colspan="2"><strong>
                        <asp:Label ID="lblLotNumber84" runat="server">Occurence Cause</asp:Label>
                        </strong></td>
                    <td class="auto-style96">&nbsp;</td>
                    <td colspan="2"><strong>
                        <asp:Label ID="lblLotNumber85" runat="server">Outflow Cause</asp:Label>
                        </strong></td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style95">&nbsp;</td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber86" runat="server" Font-Size="Small">Man :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOccCauseMan" runat="server" CssClass="btn btn-primary" Width="64px">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>1</asp:ListItem>
                            <asp:ListItem>2</asp:ListItem>
                            <asp:ListItem>3</asp:ListItem>
                            <asp:ListItem>4</asp:ListItem>
                            <asp:ListItem>5</asp:ListItem>
                            <asp:ListItem>6</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style96">&nbsp;</td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber90" runat="server" Font-Size="Small">Man :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOutCauseMan" runat="server" CssClass="btn btn-primary" Width="64px">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>1</asp:ListItem>
                            <asp:ListItem>2</asp:ListItem>
                            <asp:ListItem>3</asp:ListItem>
                            <asp:ListItem>4</asp:ListItem>
                            <asp:ListItem>5</asp:ListItem>
                            <asp:ListItem>6</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style95"></td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber87" runat="server" Font-Size="Small">Machine :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOccCauseMachine" runat="server" CssClass="btn btn-primary btn-md">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>7</asp:ListItem>
                            <asp:ListItem>8</asp:ListItem>
                            <asp:ListItem>9</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>11</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style96"></td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber91" runat="server" Font-Size="Small">Machine :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOutCauseMachine" runat="server" CssClass="btn btn-primary btn-md">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>7</asp:ListItem>
                            <asp:ListItem>8</asp:ListItem>
                            <asp:ListItem>9</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>11</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width:10%"></td>
                </tr>
                <tr>
                    <td class="auto-style95">&nbsp;</td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber88" runat="server" Font-Size="Small">Method :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOccCauseMethod" runat="server" CssClass="btn btn-primary btn-md">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>12</asp:ListItem>
                            <asp:ListItem>13</asp:ListItem>
                            <asp:ListItem>14</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style96">&nbsp;</td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber92" runat="server" Font-Size="Small">Method :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOutCauseMethod" runat="server" CssClass="btn btn-primary btn-md">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>12</asp:ListItem>
                            <asp:ListItem>13</asp:ListItem>
                            <asp:ListItem>14</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style95">&nbsp;</td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber89" runat="server" Font-Size="Small">Material :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOccCauseMaterial" runat="server" CssClass="btn btn-primary btn-md">
                            <asp:ListItem>-</asp:ListItem>
                            <asp:ListItem>16</asp:ListItem>
                            <asp:ListItem>17</asp:ListItem>
                            <asp:ListItem>18</asp:ListItem>
                            <asp:ListItem>19</asp:ListItem>
                            <asp:ListItem>20</asp:ListItem>
                            <asp:ListItem>21</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="auto-style96">&nbsp;</td>
                    <td class="auto-style97">
                        <asp:Label ID="lblLotNumber93" runat="server" Font-Size="Small">Material :</asp:Label>
                    </td>
                    <td class="auto-style97">
                        <asp:DropDownList ID="ddOutCauseMaterial" runat="server" CssClass="btn btn-primary btn-md">
                            <asp:ListItem Value="-"></asp:ListItem>
                            <asp:ListItem>16</asp:ListItem>
                            <asp:ListItem>17</asp:ListItem>
                            <asp:ListItem>18</asp:ListItem>
                            <asp:ListItem>19</asp:ListItem>
                            <asp:ListItem>20</asp:ListItem>
                            <asp:ListItem>21</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width:10%">&nbsp;</td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td style="width:5%">&nbsp;</td>
                    <td style="width:18%">&nbsp;</td>
                    <td style="width:18%">&nbsp;</td>
                    <td style="width:18%">&nbsp;</td>
                    <td style="width:18%">&nbsp;</td>
                    <td style="width:18%">&nbsp;</td>
                    <td style="width:5%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:5%">&nbsp;</td>
                    <td style="width:18%"><strong>
                        <asp:Label ID="lblLotNumber94" runat="server">Effect Confirmation</asp:Label>
                        </strong></td>
                    <td style="width:18%"><strong>
                        <asp:RadioButtonList ID="rbEffectConfirm" runat="server" Font-Size="Small" RepeatDirection="Horizontal" Width="100%">
                            <asp:ListItem>Need</asp:ListItem>
                            <asp:ListItem>No Need</asp:ListItem>
                        </asp:RadioButtonList>
                        </strong></td>
                    <td class="text-right" colspan="3">
                        <asp:Label ID="lblLotNumber95" runat="server">&lt;&lt; All critical and major cases are subject to effect checking &gt;&gt;</asp:Label>
                    </td>
                    <td style="width:5%">&nbsp;</td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td style="width:5%">&nbsp;</td>
                    <td style="width:30%">
                        <asp:Label ID="lblLotNumber96" runat="server">&lt;&lt; Details of implementation &gt;&gt;</asp:Label>
                    </td>
                    <td style="width:30%">
                        <asp:Label ID="lblLotNumber97" runat="server">&lt;&lt; Confirmation Result &gt;&gt;</asp:Label>
                    </td>
                    <td style="width:10%" class="text-center">
                        <asp:Label ID="lblLotNumber98" runat="server">Date done</asp:Label>
                    </td>
                    <td style="width:10%" class="text-center">
                        <asp:Label ID="lblLotNumber99" runat="server">In-charge</asp:Label>
                    </td>
                    <td style="width:10%" class="text-center">
                        <asp:Label ID="lblLotNumber100" runat="server">Judgement</asp:Label>
                    </td>
                    <td style="width:5%">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width:5%">&nbsp;</td>
                    <td style="width:30%">
                        <asp:TextBox ID="txtDetails" runat="server" Height="49px" TextMode="MultiLine" Width="90%"></asp:TextBox>
                    </td>
                    <td style="width:30%">
                        <asp:TextBox ID="txtConfResult" runat="server" Height="49px" TextMode="MultiLine" Width="90%"></asp:TextBox>
                    </td>
                    <td class="text-center" style="width:10%">
                        <asp:TextBox ID="txtDateDoneEffect" runat="server" Font-Size="Small" Height="21px" TextMode="Date" Width="90%"></asp:TextBox>
                    </td>
                    <td class="text-center" style="width:10%">
                        <asp:TextBox ID="txtInchargeEffect" runat="server" Font-Size="Small" Height="21px" TextMode="Number" Width="90%"></asp:TextBox>
                    </td>
                    <td class="text-center" style="width:10%"><strong>
                        <asp:RadioButtonList ID="rbJudgementEffect" runat="server" Font-Size="XX-Small" RepeatDirection="Horizontal" Width="100%">
                            <asp:ListItem>Passed</asp:ListItem>
                            <asp:ListItem>Failed</asp:ListItem>
                        </asp:RadioButtonList>
                        </strong></td>
                    <td style="width:5%">&nbsp;</td>
                </tr>
            </table>
            <table class="nav-justified">
                <tr>
                    <td style="width:5%">&nbsp;</td>
                    <td class="auto-style98"><strong>
                        <asp:Label ID="lblLotNumber101" runat="server">Effect Checking in a Long Run</asp:Label>
                        </strong></td>
                    <td class="auto-style99"><strong>
                        <asp:RadioButtonList ID="rbEffectLongRun" runat="server" Font-Size="X-Small" RepeatDirection="Horizontal" Width="150px">
                            <asp:ListItem>Need</asp:ListItem>
                            <asp:ListItem>No Need</asp:ListItem>
                        </asp:RadioButtonList>
                        </strong></td>
                    <td  style="width:5%">&nbsp;</td>
                    <td class="auto-style100"><strong>
                        <asp:Label ID="lblLotNumber102" runat="server">Standardization</asp:Label>
                        </strong></td>
                    <td class="auto-style99"><strong>
                        <asp:RadioButtonList ID="rbStandard" runat="server" Font-Size="X-Small" RepeatDirection="Horizontal" Width="150px">
                            <asp:ListItem>Need</asp:ListItem>
                            <asp:ListItem>No Need</asp:ListItem>
                        </asp:RadioButtonList>
                        </strong></td>
                    <td class="auto-style102">&nbsp;</td>
                </tr>
            </table>
            <%--<table class="nav-justified">
                <tr>
                    <td class="auto-style103"></td>
                    <td class="auto-style104"></td>
                    <td class="auto-style104"></td>
                    <td class="auto-style104"></td>
                    <td class="auto-style104"></td>
                    <td class="auto-style104"></td>
                    <td class="auto-style104"></td>
                    <td class="auto-style103"></td>
                </tr>
                <tr>
                    <td class="auto-style103">&nbsp;</td>
                    <td class="auto-style105" colspan="2"><strong>
                        <asp:Label ID="lblLotNumber103" runat="server">PM / TE</asp:Label>
                        </strong></td>
                    <td class="auto-style105" colspan="2"><strong>
                        <asp:Label ID="lblLotNumber104" runat="server">Production</asp:Label>
                        </strong></td>
                    <td class="auto-style105" colspan="2"><strong>
                        <asp:Label ID="lblLotNumber105" runat="server">Quality Control</asp:Label>
                        </strong></td>
                    <td class="auto-style103">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style103">&nbsp;</td>
                    <td class="auto-style107">
                        <asp:Label ID="lblLotNumber106" runat="server">Section Mgr</asp:Label>
                    </td>
                    <td class="auto-style104">
                        <asp:Label ID="lblLotNumber107" runat="server">Department Mgr</asp:Label>
                    </td>
                    <td class="auto-style107">
                        <asp:Label ID="lblLotNumber108" runat="server">Process In-charge</asp:Label>
                    </td>
                    <td class="auto-style107">
                        <asp:Label ID="lblLotNumber109" runat="server">Department Mgr</asp:Label>
                    </td>
                    <td class="auto-style107">
                        <asp:Label ID="lblLotNumber110" runat="server">QC In-charge</asp:Label>
                    </td>
                    <td class="auto-style107">
                        <asp:Label ID="lblLotNumber111" runat="server">QC Mgr</asp:Label>
                    </td>
                    <td class="auto-style103">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style103">&nbsp;</td>
                    <td class="auto-style107">
                        <asp:Button ID="btnPMTESection" runat="server" Height="47px" Text="-" Width="90px" OnClientClick="return confirm('Are you sure you want to save this record?')"/>
                    </td>
                    <td class="auto-style107">
                        <asp:Button ID="btnPMTEDepartment" runat="server" Height="47px" Text="-" Width="90px" OnClientClick="return confirm('Are you sure you want to save this record?')"/>
                    </td>
                    <td class="auto-style107">
                        <asp:Button ID="btnPDIncharge" runat="server" Height="47px" Text="-" Width="90px" OnClientClick="return confirm('Are you sure you want to save this record?')"/>
                    </td>
                    <td class="auto-style107">
                        <asp:Button ID="btnPDDepartment" runat="server" Height="47px" Text="-" Width="90px" OnClientClick="return confirm('Are you sure you want to save this record?')"/>
                    </td>
                    <td class="auto-style107">
                        <asp:Button ID="btnQCIncharge" runat="server" Height="47px" Text="-" Width="90px" OnClientClick="return confirm('Are you sure you want to save this record?')"/>
                    </td>
                    <td class="auto-style107">
                        <asp:Button ID="btnQCManager" runat="server" Height="47px" Text="-" Width="90px" OnClientClick="return confirm('Are you sure you want to save this record?')"/>
                    </td>
                    <td class="auto-style103">&nbsp;</td>
                </tr>
            </table>--%>
        </div>
        <div style="background-color:black; color:white; padding:2px;" class="text-right">
            <asp:Button ID="btnForSign4M" runat="server" CssClass="btn btn-primary btn-lg" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="For Signatory" />
            &nbsp;&nbsp;
            <asp:Button ID="btnSave3" runat="server" CssClass="btn btn-success btn-lg" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="Save" />
            &nbsp;&nbsp;
            <asp:Button ID="btnCancelDCC" CssClass="btn btn-danger btn-lg" runat="server" Text="Cancel"/>
            &nbsp;</div>
    </asp:Panel>
    <style type="text/css">
        .auto-style4 {
        font-family: "Century Gothic";
        font-size: xx-large;
        }
        .auto-style5 {
            text-align: center;
            margin-left: 80px;
        }
        .auto-style18 {
            width: 100px;
            height: 30px;
        }
        .auto-style23 {
            height: 30px;
        }
        .auto-style25 {
            width: 158px;
            height: 30px;
        }
        .auto-style30 {
            width: 178px;
            height: 30px;
        }
        .auto-style32 {
            width: 320px;
        }
        .auto-style34 {
            overflow: scroll;
            height: 219px;
            width: 600px;
        }
        .auto-style39 {
            text-align: center;
            height: 30px;
        }
        .auto-style40 {
            width: 320px;
            height: 30px;
        }
        .auto-style41 {
            width: 100%;
            height: 190px;
        }
        .auto-style42 {
            text-align: center;
            font-weight: bold;
            font-size: x-large;
            color: white;
        }
        .auto-style43 {
            overflow: scroll;
            height: 523px;
            width: 900px;
        }
        .auto-style55 {
            height: 30px;
            width: 69px;
        }
        .auto-style56 {
            height: 30px;
            width: 291px;
        }
        .auto-style60 {
            height: 30px;
            width: 36px;
        }
        .auto-style63 {
            height: 30px;
            width: 74px;
        }
        .auto-style64 {
            height: 30px;
            width: 386px;
        }
        .auto-style65 {
            width: 74px;
        }
        .auto-style66 {
            height: 30px;
            width: 292px;
        }
        .auto-style67 {
            width: 290px;
        }
        .auto-style68 {
            width: 174px;
        }
        .auto-style69 {
            width: 180px;
            height: 6px;
        }
        .auto-style71 {
            width: 290px;
            height: 30px;
        }
        .auto-style72 {
            width: 180px;
            height: 30px;
        }
        .auto-style73 {
            width: 232px;
            height: 30px;
        }
        .auto-style74 {
            width: 74px;
            height: 6px;
        }
        .auto-style75 {
            width: 290px;
            height: 6px;
        }
        .auto-style77 {
            height: 30px;
            width: 43px;
        }
        .auto-style80 {
            height: 30px;
            width: 132px;
        }
        .auto-style81 {
            width: 247px;
            height: 30px;
        }
        .auto-style82 {
            height: 30px;
            width: 40px;
        }
        .auto-style83 {
            width: 289px;
            height: 30px;
        }
        .auto-style84 {
            width: 176px;
            height: 30px;
        }
        .auto-style85 {
            width: 175px;
            height: 30px;
        }
        .auto-style87 {
            width: 177px;
        }
        .auto-style88 {
            overflow: scroll;
            height: 544px;
            width: 895px;
        }
        .auto-style90 {
            width: 71px;
        }
        .auto-style92 {
            width: 25%;
        }
        .auto-style93 {
            width: 10%;
            height: 20px;
        }
        .auto-style94 {
            text-align: center;
            width: 20%;
            height: 20px;
        }
        .auto-style95 {
            width: 7%;
        }
        .auto-style96 {
            width: 4%;
        }
        .auto-style97 {
            width: 5%;
        }
        .auto-style98 {
            width: 219px;
        }
        .auto-style99 {
            width: 150px;
        }
        .auto-style100 {
            width: 117px;
        }
        .auto-style102 {
            width: 19%;
        }
        .auto-style108 {
            overflow: scroll;
            height: 505px;
            width: 896px;
        }
        .auto-style112 {
            width: 292px;
        }
        .auto-style113 {
            width: 69px;
        }
        .auto-style114 {
            width: 100px;
        }
        .auto-style116 {
            width: 36px;
        }
        .auto-style117 {
            text-align: right;
            height: 56px;
        }
        .auto-style122 {
            height: 6px;
        }
        .auto-style123 {
            height: 7px;
            width: 74px;
        }
        .auto-style124 {
            width: 290px;
            height: 7px;
        }
        .auto-style125 {
            width: 180px;
            height: 7px;
        }
        .auto-style127 {
            height: 12px;
            width: 74px;
        }
        .auto-style128 {
            width: 290px;
            height: 12px;
        }
        .auto-style129 {
            width: 180px;
            height: 12px;
        }
        .auto-style130 {
            height: 12px;
        }
        .auto-style131 {
            height: 7px;
        }
        .auto-style134 {
            width: 180px;
        }
        .auto-style135 {
            text-align: center;
            margin-left: 80px;
            height: 45px;
        }
        .auto-style136 {
            height: 30px;
            width: 83px;
        }
        .auto-style137 {
            width: 270px;
            height: 30px;
        }
        .auto-style138 {
            width: 106%;
            margin-bottom: 0px;
            height: 28px;
        }
        .auto-style140 {
            height: 30px;
            width: 42px;
        }
        .auto-style141 {
            height: 30px;
            width: 44px;
        }
        .auto-style142 {
            width: 26px;
            height: 30px;
        }
        .auto-style145 {
            width: 216px;
        }
        .auto-style146 {
            width: 42px;
        }
        .auto-style147 {
            width: 44px;
        }
        .auto-style148 {
            width: 26px;
        }
        .auto-style149 {
            width: 178px;
        }
        .auto-style151 {
            width: 24px;
            height: 30px;
        }
        .auto-style152 {
            width: 24px;
        }
        .auto-style153 {
            width: 216px;
            height: 30px;
        }
        .auto-style154 {
            width: 17%;
        }
        .auto-style155 {
            width: 15%;
        }
        .auto-style156 {
            width: 13%;
        }
        .auto-style157 {
            width: 11%;
        }
        .auto-style158 {
            width: 100%;
            margin-bottom: 0px;
            height: 28px;
            margin-top: 0px;
        }
        </style>
    
</asp:Content>
