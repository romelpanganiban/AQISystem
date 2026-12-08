<%@ Page Title="QC Approval" EnableViewState ="true"  Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="QCApprovaUpdate.aspx.vb" Inherits="AQISystem.QCApprovaUpdate" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <system.web>
    <machineKey validationKey="yourValidationKey" decryptionKey="yourDecryptionKey" validation="SHA1" />
</system.web>


    <style class="text/css">
        .auto-style251 {
            width: 315px;
            height: 20px;
        }
        .auto-style252 {
            width: 197px;
            height: 20px;
        }
        .auto-style253 {
            width: 286px;
            height: 20px;
        }
        .auto-style254 {
            height: 20px;
        }
        .auto-style255 {
            width: 315px;
            height: 23px;
        }
        .auto-style256 {
            width: 197px;
            height: 23px;
        }
        .auto-style257 {
            width: 286px;
            height: 23px;
        }
        .auto-style258 {
            height: 23px;
        }
        .auto-style263 {
            width: 315px;
            height: 21px;
        }
        .auto-style264 {
            width: 197px;
            height: 21px;
        }
        .auto-style265 {
            width: 286px;
            height: 21px;
        }
        .auto-style266 {
            height: 21px;
        }
        .auto-style267 {
            width: 315px;
            height: 19px;
        }
        .auto-style268 {
            width: 197px;
            height: 19px;
        }
        .auto-style269 {
            width: 286px;
            height: 19px;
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
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="Label19" runat="server" Font-Bold="True" Font-Size="Large" Text="Lot Slip Information"></asp:Label>
                </td>
                <td class="auto-style268"></td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">&nbsp;</td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style255"></td>
                <td class="auto-style256">Control Number:</td>
                <td class="auto-style257">
                    <asp:Label ID="lblcontrolnumber" runat="server" Text="Label"></asp:Label>
                </td>
                <td class="auto-style258"></td>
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
                    <asp:TextBox ID="tbpackage" runat="server"></asp:TextBox>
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
                    <asp:TextBox ID="tbdevice" runat="server"></asp:TextBox>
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
                    <asp:TextBox ID="tblotnumber" runat="server"></asp:TextBox>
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
                    <asp:Label ID="Label38" runat="server" Text="Will be updated by:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="lblupdatedby" runat="server" Text="Label"></asp:Label>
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
                    <asp:Label ID="Label12" runat="server" Text="Andon"></asp:Label>
                    :</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:RadioButtonList ID="rbtnandon" runat="server" RepeatDirection="Horizontal" Width="80%">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                    </asp:RadioButtonList>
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
                <td class="auto-style263"></td>
                <td class="auto-style264">
                    <asp:Label ID="Label20" runat="server" Text="Andon Person 1"></asp:Label>
                    :</td>
                <td class="auto-style265">
                    <asp:TextBox ID="tbandonperson1" runat="server" Width="80%"></asp:TextBox>
                </td>
                <td class="auto-style266"></td>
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
                    <asp:Label ID="Label22" runat="server" Text="Andon Person 2:"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbandonperson2" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label23" runat="server" Text="Andon Person 3"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbandonperson3" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label26" runat="server" Text="Andon Person 4"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbandonperson4" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label48" runat="server" Text="Andon Person 5"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbandonperson5" runat="server" Width="80%"></asp:TextBox>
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
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="Label18" runat="server" Font-Bold="True" Font-Size="Large" Text="Discovery Process"></asp:Label>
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
                    <asp:Label ID="Label3" runat="server" Text="LSI Div. Dept"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbdpdivdept" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label6" runat="server" Text="Section"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbdpsection" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label8" runat="server" Text="Process"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:DropDownList ID="cbdpprocess" runat="server" Height="28px" Width="80%">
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
                    <asp:Label ID="Label10" runat="server" Text="Machine"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbdpmachine" runat="server" Width="80%"></asp:TextBox>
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
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="Label49" runat="server" Font-Bold="True" Font-Size="Large" Text="Feedback Process"></asp:Label>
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
                    <asp:Label ID="Label4" runat="server" Text="LSI Div. Dept"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="fpdivdept" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label7" runat="server" Text="Section"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbfpsection" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label9" runat="server" Text="Process"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:DropDownList ID="cbfpprocess" runat="server" AutoPostBack="True" Height="28px" Width="80%">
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
                    </asp:DropDownList>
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
                    <asp:Label ID="Label11" runat="server" Text="Machine"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbfpmachine" runat="server" Width="80%"></asp:TextBox>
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
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:Label ID="Label29" runat="server" Font-Bold="True" Font-Size="Large" Text="Occurence Condition"></asp:Label>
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
                    <asp:Label ID="Label25" runat="server" Text="Occurence Trend"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:RadioButtonList ID="rbtnoccurrencetrend" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" Width="80%">
                        <asp:ListItem>Found</asp:ListItem>
                        <asp:ListItem>Not Found</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">&nbsp;</td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbOccurenceTrend" runat="server" Width="80%"></asp:TextBox>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style251"></td>
                <td class="auto-style252"></td>
                <td class="auto-style253"></td>
                <td class="auto-style254"></td>
            </tr>
            <tr>
                <td class="auto-style251">&nbsp;</td>
                <td class="auto-style252">
                    <asp:Label ID="Label51" runat="server" Text="Case"></asp:Label>
                </td>
                <td class="auto-style253">
                    <asp:DropDownList ID="ddlCase" runat="server" AutoPostBack="True" Height="28px" Width="80%">
                    </asp:DropDownList>
                </td>
                <td class="auto-style254">&nbsp;</td>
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
                    <asp:Label ID="Label24" runat="server" Text="Condition and Trend"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbConditionAndTrend" runat="server" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label17" runat="server" Text="Occurence Date"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbOccurenceDate" runat="server" TextMode="Date" Width="80%"></asp:TextBox>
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
                    <asp:Label ID="Label21" runat="server" Text="Occurence Rate (Pn/N)"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:TextBox ID="tbPn" runat="server" TextMode="Number" Width="38%"></asp:TextBox>
                    /&nbsp;<asp:TextBox ID="tbN" runat="server" TextMode="Number" Width="39%"></asp:TextBox>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style267"></td>
                <td class="auto-style268"></td>
                <td class="auto-style269"></td>
                <td class="auto-style268"></td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label2" runat="server" Text="Wire Type"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:DropDownList ID="cbWireType" runat="server" Height="28px" Width="80%">
                        <asp:ListItem>Au</asp:ListItem>
                        <asp:ListItem>Au</asp:ListItem>
                        <asp:ListItem>Pd</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td class="auto-style268">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style251"></td>
                <td class="auto-style252"></td>
                <td class="auto-style253"></td>
                <td class="auto-style254"></td>
            </tr>
            <tr>
                <td class="modal-sm" style="width: 315px">&nbsp;</td>
                <td class="auto-style273" style="width: 197px">
                    <asp:Label ID="Label5" runat="server" Text="Location"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:DropDownList ID="cbLocation" runat="server" Height="28px" Width="80%">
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
                    <asp:Label ID="Label50" runat="server" Text="Rank"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:DropDownList ID="tbrank" runat="server" Height="28px" Width="80%">
                        <asp:ListItem>AUTOMOTIVE</asp:ListItem>
                        <asp:ListItem>NORMAL</asp:ListItem>
                    </asp:DropDownList>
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
                    <asp:Label ID="Label1" runat="server" Text="Detection Category"></asp:Label>
                </td>
                <td class="modal-sm" style="width: 286px">
                    <asp:DropDownList ID="dpdefcat" runat="server" Height="28px" Width="80%">
                        <asp:ListItem>IN-PROCESS</asp:ListItem>
                        <asp:ListItem>QAT ANALYSIS</asp:ListItem>
                        <asp:ListItem>DEKISOKONAI</asp:ListItem>
                        <asp:ListItem>FYI ANALYSIS</asp:ListItem>
                    </asp:DropDownList>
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
                <td class="auto-style251"></td>
                <td class="auto-style252">
                    &nbsp;</td>
                <td class="auto-style253">
                    &nbsp;</td>
                <td class="auto-style254"></td>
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
                    <asp:Button ID="btnSave2" runat="server" Height="100%" OnClick ="btnSave2_Click"
                        Text="Save" Width="49%" BackColor="#339966" Font-Bold="True" ForeColor="White" CssClass="auto-style250" />
                    <asp:Button ID="btnSave3" runat="server" BackColor="#990000" Font-Bold="True" ForeColor="White" Height="100%" Text="Cancel" Width="45%" CssClass="auto-style250" />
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
