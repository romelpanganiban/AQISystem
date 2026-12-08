<%@ Page Title="Request Form" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MainForm.aspx.vb" Inherits="AQISystem.MainForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Panel1" runat="server" Width="100%">
        <br />
        <br />
        <div class="container">
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label1" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtControlNo" runat="server" Width="80%" Enabled="False"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6" align="center">
                    <asp:Label ID="Label19" runat="server" Text="Lot Slip Information" Font-Bold="True" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label27" runat="server" Text="QR Lot Slip"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtQRLotSlip" runat="server" AutoPostBack="True" Width="70%"></asp:TextBox><asp:Button ID="btnInputQR" runat="server" Text="..." Width="10%"/>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label14" runat="server" Text="Package"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtPackage" runat="server" Enabled="False" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label15" runat="server" Text="Device"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtDevice" runat="server" Enabled="False" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label16" runat="server" Text="Lot Number"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtLotNumber" runat="server" Enabled="False" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label12" runat="server" Text="Andon"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilAndon" runat="server" ControlToValidate="rblAndon" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:RadioButtonList ID="rblAndon" runat="server" Width="80%" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                            <asp:ListItem Text="No" Value="No"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label20" runat="server" Text="Andon Person 1"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConcernedPerson1" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label22" runat="server" Text="Andon Person 2"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConcernedPerson2" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label32" runat="server" Text="Andon Person 3"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConcernedPerson3" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label26" runat="server" Text="Andon Person 4"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConcernedPerson4" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label28" runat="server" Text="Andon Person 5"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConcernedPerson5" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6" align="center">
                    <asp:Label ID="Label18" runat="server" Text="Discovery Process" Font-Bold="True" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label3" runat="server" Text="LSI Div. Dept"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilDPDiv" runat="server" ControlToValidate="txtDPDivDept" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red" Enabled="False"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtDPDivDept" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label6" runat="server" Text="Section"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilDPSec" runat="server" ControlToValidate="txtDPSection" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtDPSection" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label8" runat="server" Text="Process"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlDPProcess" runat="server" Width="80%" Height="28px" CssClass="text-center">
                        <asp:ListItem>--SELECT PROCESS--</asp:ListItem>
                        <asp:ListItem>DC</asp:ListItem>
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
                        <asp:ListItem>QAT</asp:ListItem>
                        <asp:ListItem>DEKI</asp:ListItem>
                        <asp:ListItem>FYI</asp:ListItem>
                        <asp:ListItem>FQI</asp:ListItem>
                        <asp:ListItem>TE</asp:ListItem>
                    </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label10" runat="server" Text="Machine"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilDPMachine" runat="server" ControlToValidate="txtDPMachine" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtDPMachine" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6" align="center">
                    <asp:Label ID="Label30" runat="server" Text="Feedback Process" Font-Bold="True" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label4" runat="server" Text="LSI Div. Dept"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilFPDiv" runat="server" ControlToValidate="txtFPDivDept" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtFPDivDept" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label7" runat="server" Text="Section"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilFPSec" runat="server" ControlToValidate="txtFPSection" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtFPSection" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label9" runat="server" Text="Process"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlFPProcess" runat="server" Height="28px" Width="80%" AutoPostBack="True" CssClass="text-center">
                        <asp:ListItem>--SELECT PROCESS--</asp:ListItem>
                        <asp:ListItem>DC</asp:ListItem>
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
                        <asp:ListItem>FYI</asp:ListItem>
                            <asp:ListItem>FQI</asp:ListItem>
                            <asp:ListItem>TE</asp:ListItem>
                            <asp:ListItem>PC</asp:ListItem>
                    </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label11" runat="server" Text="Machine"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilFPMachine" runat="server" ControlToValidate="txtFPMachine" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtFPMachine" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6" align="center">
                    <asp:Label ID="Label29" runat="server" Text="Occurence Condition" Font-Bold="True" Font-Size="Large"></asp:Label>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                     <div class="col-md-4">
                        <asp:Label ID="Label25" runat="server" Text="Occurence Trend"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilOccTrend" runat="server" ControlToValidate="rblOccurenceTrend" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="ReqFilOccTrend2" runat="server" ControlToValidate="txtOccurenceTrend" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:RadioButtonList ID="rblOccurenceTrend" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" Width="80%">
                            <asp:ListItem>Found</asp:ListItem>
                            <asp:ListItem>Not Found</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:TextBox ID="txtOccurenceTrend" runat="server" Width="80%"></asp:TextBox>
                    </div>
                    <%--<div class="col-md-4">
                        <asp:Label ID="Label13" runat="server" Text="Case"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilCase" runat="server" ControlToValidate="ddlCase" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="ReqFilCaseAttach" runat="server" ControlToValidate="fuCase" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlCase" runat="server" AutoPostBack="True" Height="28px" Width="80%">
                        </asp:DropDownList>
                        <asp:FileUpload ID="fuCase" runat="server" Width="80%" accept=".jpg,.jpeg,.png"/>
                    </div>--%>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">

                     <div class="col-md-4">
                        <asp:Label ID="Label13" runat="server" Text="Case"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilCase" runat="server" ControlToValidate="ddlCase" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="ReqFilCaseAttach" runat="server" ControlToValidate="fuCase" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">

                        <asp:DropDownList CssClass="text-center" ID="ddlCase" runat="server" AutoPostBack="True" Height="28px" Width="80%">
                            <asp:ListItem>--SELECT CASE--</asp:ListItem>
                        </asp:DropDownList>
                        <asp:FileUpload ID="fuCase" runat="server" accept=".jpg,.jpeg,.png"/>
                       
                        <asp:Label ID="labelfiletype" runat="server" Text=".jpg, .jpeg, .png files" />
                       
                    </div>
                    <%--<div class="col-md-4">
                        <asp:Label ID="Label24" runat="server" Text="Condition and Trend"></asp:Label>
                    <asp:RequiredFieldValidator ID="ReqFilCondAndTrend" runat="server" ControlToValidate="txtConditionAndTrend" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConditionAndTrend" runat="server" Width="80%"></asp:TextBox>
                    </div>--%>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">

                      <div class="col-md-4">
                        <asp:Label ID="Label24" runat="server" Text="Condition and Trend"></asp:Label>
                    <asp:RequiredFieldValidator ID="ReqFilCondAndTrend" runat="server" ControlToValidate="txtConditionAndTrend" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtConditionAndTrend" runat="server" Width="80%"></asp:TextBox>
                    </div>
                    <%--<div class="col-md-4">
                        <asp:Label ID="Label25" runat="server" Text="Occurence Trend"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilOccTrend" runat="server" ControlToValidate="rblOccurenceTrend" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="ReqFilOccTrend2" runat="server" ControlToValidate="txtOccurenceTrend" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:RadioButtonList ID="rblOccurenceTrend" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" Width="80%">
                            <asp:ListItem>Found</asp:ListItem>
                            <asp:ListItem>Not Found</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:TextBox ID="txtOccurenceTrend" runat="server" Width="80%"></asp:TextBox>
                    </div>--%>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label17" runat="server" Text="Occurence Date"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilOccDate" runat="server" ControlToValidate="txtOccurenceDate" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtOccurenceDate" runat="server" TextMode="Date" Width="80%" placeholder="DD-MM-YYYY"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label21" runat="server" Text="Occurence Rate (Pn/N)"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilPn" runat="server" ControlToValidate="txtPn" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="ReqFilN" runat="server" ControlToValidate="txtN" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtPn" runat="server" TextMode="Number" Width="38%"></asp:TextBox> / <asp:TextBox ID="txtN" runat="server" TextMode="Number" Width="39%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label2" runat="server" Text="Wire Type"></asp:Label>
                        <asp:RequiredFieldValidator ID="RelFilWireType" runat="server" ControlToValidate="ddlWireType" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlWireType" runat="server" Height="28px" Width="80%" CssClass="text-center">
                               <asp:ListItem>--SELECT WIRE TYPE--</asp:ListItem>
                               <asp:ListItem>Au</asp:ListItem>
                               <asp:ListItem>Cu</asp:ListItem>
                               <asp:ListItem>Pd Cu</asp:ListItem>
                               <asp:ListItem>Pd alloy</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label5" runat="server" Text="Location"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilLoc" runat="server" ControlToValidate="ddlLocation" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlLocation" runat="server" Height="28px" Width="80%" CssClass="text-center">
                            <asp:ListItem>--SELECT LOCATION--</asp:ListItem>
                            <asp:ListItem>LSI1-1F</asp:ListItem>
                            <asp:ListItem>LSI1-2F</asp:ListItem>
                            <asp:ListItem>LSI2-1F</asp:ListItem>
                            <asp:ListItem>LSI2-2F</asp:ListItem>
                            <asp:ListItem>LSI2-3F</asp:ListItem>
                            <asp:ListItem>LSI3-1F</asp:ListItem>
                            <asp:ListItem>LSI3 (KIONIX)</asp:ListItem>
                            <asp:ListItem>LSI3-2F</asp:ListItem>
                            <asp:ListItem>LSI3-3F</asp:ListItem>
                            <asp:ListItem>LSI3-4F</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label31" runat="server" Text="Rank"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilRank" runat="server" ControlToValidate="ddlRank" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlRank" runat="server" Height="28px" Width="80%" CssClass="text-center">
                            <asp:ListItem>--SELECT RANK--</asp:ListItem>
                            <asp:ListItem>AUTOMOTIVE</asp:ListItem>
                            <asp:ListItem>NORMAL</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label23" runat="server" Text="Detection Category"></asp:Label>
                        <asp:RequiredFieldValidator ID="ReqFilDefect" runat="server" ControlToValidate="ddldefCat" CssClass="auto-style259" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddldefCat" runat="server" Height="28px" Width="80%" CssClass="text-center">
                            <asp:ListItem>--SELECT DETECTION CATEGORY--</asp:ListItem>
                            <asp:ListItem>IN-PROCESS</asp:ListItem>
                            <asp:ListItem>QAT ANALYSIS</asp:ListItem>
                            <asp:ListItem>DEKISOKONAI</asp:ListItem>
                            <asp:ListItem>FYI ANALYSIS</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6" align="center">
                    <asp:Button ID="btnSave" CssClass="btn btn-lg btn-primary" runat="server" OnClientClick="return confirm('Are you sure you want to save this record?')" Text="Submit" Width="100%"/>
                </div>
                <div class="col-md-3"></div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        
                    </div>
                    <div class="col-md-8">
                        
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        </div>
    </asp:Panel>
    <br />
    </asp:Content>
