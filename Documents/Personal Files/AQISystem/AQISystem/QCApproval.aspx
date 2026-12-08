<%@ Page Title="QC Approval" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="QCApproval.aspx.vb" Inherits="AQISystem.QCApproval" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style class="text/css">
        .auto-style250 {
            color: #000;
            background-color: #d3d3d3;
            padding: 10px;
            border: none 0px transparent;
            font-size: 14px;
            font-weight: lighter;
            webkit-border-radius: 2px 2px 2px 2px;
            -moz-border-radius: 2px 2px 2px 2px;
            border-radius: 2px 2px 2px 2px;
        }
    </style>
    <asp:Panel ID="PanelQC" runat="server" Width="100%">
        <table class="nav-justified">
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px"></td>
                <td class="auto-style273" style="width: 197px"></td>
                <td class="modal-sm" style="width: 286px"></td>
                <td class="auto-style268"></td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">Control Number:</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lblcontrolnumber" runat="server" Font-Bold="True" Text="-"></asp:Label>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label37" runat="server" Text="Machine:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lblmachinee" runat="server" Font-Bold="True" Text="-"></asp:Label>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label36" runat="server" Text="Occurence Case:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lblocccase" runat="server" Font-Bold="True" Text="-"></asp:Label>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label35" runat="server" Text="Package:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lblpackage" runat="server" Font-Bold="True" Text="-"></asp:Label>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label34" runat="server" Text="Device:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lbldevice" runat="server" Font-Bold="True" Text="-"></asp:Label>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label33" runat="server" Text="Lot Number:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lbllotnumber" runat="server" Font-Bold="True" Text="-"></asp:Label>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">
                    <asp:Label ID="Label28" runat="server" Text="Defect Mode"></asp:Label>
                    <asp:Label ID="lblDefectMode" runat="server" ForeColor="Red" Text="*" 
                        Visible="False"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:RadioButtonList ID="rblDefectMode" runat="server" AutoPostBack="True" 
                        RepeatDirection="Horizontal">
                        <asp:ListItem>Critical</asp:ListItem>
                        <asp:ListItem>Major</asp:ListItem>
                        <asp:ListItem>Minor</asp:ListItem>
                        <asp:ListItem>Shameful</asp:ListItem>
                    </asp:RadioButtonList>
                    
                <asp:RequiredFieldValidator 
                    ID="rfvDefectMode" 
                    runat="server" 
                    ControlToValidate="rblDefectMode" 
                    InitialValue="" 
                    ErrorMessage="Please select a defect mode." 
                    ForeColor="Red" 
                    Display="Dynamic" />

                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">
                    <asp:Label ID="Label30" runat="server" Text="Investigation on affected Lot"></asp:Label>
                    <asp:Label ID="lblInvLot" runat="server" ForeColor="Red" Text="*" 
                        Visible="False"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:RadioButtonList ID="rblInvestigation" runat="server" AutoPostBack="True" 
                        RepeatDirection="Horizontal">
                        <asp:ListItem>Need</asp:ListItem>
                        <asp:ListItem>No Need</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">
                    <asp:Label ID="Label31" runat="server" Text="Lot Treatment"></asp:Label>
                    <asp:Label ID="lblLotTreatment" runat="server" ForeColor="Red" Text="*" 
                        Visible="False"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:CheckBox ID="cbQAT" runat="server" AutoPostBack="True" Text="QAT" />
                    <br />
                    <asp:CheckBox ID="cbXRay" runat="server" AutoPostBack="True" Text="X-Ray" />
                    <br />
                    <asp:CheckBox ID="cbLotOut" runat="server" AutoPostBack="True" Text="Lot Out" />
                    <br />
                    <asp:CheckBox ID="cbLotSplit" runat="server" AutoPostBack="True" 
                        Text="Lot Split" />
                    <br />
                    <asp:CheckBox ID="cb100Insp" runat="server" AutoPostBack="True" 
                        Text="100% Inspection" />
                    <br />
                    <asp:CheckBox ID="cb100Retest" runat="server" AutoPostBack="True" 
                        Text="100% Retest" />
                    <br />
                    <asp:CheckBox ID="cb100Reflow" runat="server" AutoPostBack="True" 
                        Text="100% Reflow" />
                    <br />
                    <asp:CheckBox ID="cbEPinSort" runat="server" AutoPostBack="True" 
                        Text="E-Pin Sorting" />
                    <br />
                    <asp:CheckBox ID="cbLTOther1" runat="server" AutoPostBack="True" Text="Other" />
                    &nbsp;&nbsp;<asp:TextBox ID="txtLTOther1" runat="server"></asp:TextBox>
                    <br />
                    <asp:CheckBox ID="cbLTOther2" runat="server" AutoPostBack="True" Text="Other" />
                    &nbsp;
                    <asp:TextBox ID="txtLTOther2" runat="server"></asp:TextBox>
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px; height: 20px;"></td>
                <td class="auto-style276" style="width: 197px; height: 20px;"></td>
                <td class="modal-sm" style="width: 286px; height: 20px;"></td>
                <td style="height: 20px"></td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">
                    <asp:Label ID="Label32" runat="server" Text="Temporary Action"></asp:Label>
                    <asp:Label ID="lblTempAction" runat="server" ForeColor="Red" Text="*" 
                        Visible="False"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:CheckBox ID="cbPMRequest" runat="server" AutoPostBack="True" 
                        Text="PM Request" />
                    <br />
                    <asp:CheckBox ID="cbMachineStop" runat="server" AutoPostBack="True" 
                        Text="Machine Stop" />
                    <br />
                    <asp:CheckBox ID="cbShipBan" runat="server" AutoPostBack="True" 
                        Text="Shipment Banned" />
                    <br />
                    <asp:CheckBox ID="cbBanLabelIssue" runat="server" AutoPostBack="True" 
                        Text="Ban Label Issuance" />
                    <br />
                    <asp:CheckBox ID="cbTAOther1" runat="server" AutoPostBack="True" Text="Other" />
                    &nbsp;
                    <asp:TextBox ID="txtTAOther1" runat="server"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Button ID="btnSave2" runat="server" CssClass="auto-style250" Height="100%" 
                        OnClientClick="return confirm('Are you sure you want to save this record?')" 
                        Text="Submit" Width="100%" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style276" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">
                    
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel  ID="PanelEvidence" runat="server" Width="100%">
        <table class="nav-justified">
            <asp:Image ID="Image2" runat="server" ImageUrl="~/AQI SYSTEM/Request - Occurence Case/" />
        </table>
    </asp:Panel>
</asp:Content>
