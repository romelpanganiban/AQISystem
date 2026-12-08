<%@ Page   Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QCEditData.aspx.vb" Inherits="AQISystem.QCEditData" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
<div>
      <div class="col-md-3">&nbsp;</div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        
                        &nbsp;</div>
                    <div class="col-md-8">
                         
                        &nbsp;</div>
                </div>
                <div class="col-md-3">&nbsp;</div>
</div>
    <div>
  <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label1" runat="server" Text="Control No.:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="tbcontrolnumber" runat="server" Width="80%" Enabled="False"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label21" runat="server" Text="Lotnumber"></asp:Label>
                    </div>
                    <div class="col-md-8">ddlCase
                        <asp:TextBox ID="TextBox64" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>

          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label12" runat="server" Text="Package"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox2" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label13" runat="server" Text="Device"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox10" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>

          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label14" runat="server" Text="Issued By"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox14" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label15" runat="server" Text="Process Incharge"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox16" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>

          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label16" runat="server" Text="Process Incharge Time"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox20" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>



          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label2" runat="server" Text="Updated By:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox1" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
          <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label3" runat="server" Text="Andon:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:RadioButtonList ID="rblAndon" runat="server" Width="80%" RepeatDirection="Horizontal">
                            <asp:ListItem>Yes</asp:ListItem>
                            <asp:ListItem>No</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label4" runat="server" Text="Andon Person1:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox3" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label5" runat="server" Text="Andon Person2:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox4" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label6" runat="server" Text="Andon Person3:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox5" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label7" runat="server" Text="Andon Person4:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox6" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label8" runat="server" Text="Andon Person5:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox7" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
          <div class="row">
                <div class="col-md-3">
                </div>
                <div class="col-md-6">
                    <div class="col-md-4">
                    </div>
                    <div class="col-md-8">
                       
                    <asp:Label ID="Label68" runat="server" Text="Discovery Process" Font-Bold="True" Font-Size="Large"></asp:Label>
                       
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3">
                </div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label65" runat="server" Text="LSI Div. Dept:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox8" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label66" runat="server" Text="Section:"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox9" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label67" runat="server" Text="Process"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlDPProcess" runat="server" Width="80%" Height="28px">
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
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label10" runat="server" Text="Machine"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox11" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                    </div>
                    <div class="col-md-8">
                       
                    <asp:Label ID="Label69" runat="server" Text="Feedback Process" Font-Bold="True" Font-Size="Large"></asp:Label>
                       
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label70" runat="server" Text="LSI Div. Dept"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox12" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label71" runat="server" Text="Section"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox13" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label9" runat="server" Text="Process"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlFPProcess" runat="server" Height="28px" Width="80%" AutoPostBack="True">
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
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label11" runat="server" Text="Machine"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox15" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
         <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                    </div>
                    <div class="col-md-8">
                       
                    <asp:Label ID="Label72" runat="server" Text="Occurence Condition" Font-Bold="True" Font-Size="Large"></asp:Label>
                       
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label73" runat="server" Text="Occurence Trend"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:RadioButtonList ID="rblOccurenceTrend" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" Width="80%">
                            <asp:ListItem>Found</asp:ListItem>
                            <asp:ListItem>Not Found</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:TextBox ID="txtOccurenceTrend" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label18" runat="server" Text="FILE "></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox17" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label74" runat="server" Text="Condition and Trend"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox18" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label17" runat="server" Text="Occurence Date"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox19" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
      
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label75" runat="server" Text="Occurence Rate (Pn/N)"></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="txtPn" runat="server" TextMode="Number" Width="38%"></asp:TextBox>
                        /
                        <asp:TextBox ID="txtN" runat="server" TextMode="Number" Width="39%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
        <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label23" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox22" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label24" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox23" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label25" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox24" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label26" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox25" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label27" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox26" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label28" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox27" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label29" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox28" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label30" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox29" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label31" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox30" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label32" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox31" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label33" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox32" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label34" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox33" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label35" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox34" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label36" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox35" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label37" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox36" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label38" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox37" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label39" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox38" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label40" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox39" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label41" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox40" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label42" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox41" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label43" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox42" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label44" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox43" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label45" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox44" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label46" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox45" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label47" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox46" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label48" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox47" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label49" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox48" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label50" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox49" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label51" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox50" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label52" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox51" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label53" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox52" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label54" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox53" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label55" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox54" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label56" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox55" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label57" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox56" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label58" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox57" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label59" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox58" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label60" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox59" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label61" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox60" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label62" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox61" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label63" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox62" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Label ID="Label64" runat="server" Text="Control No."></asp:Label>
                    </div>
                    <div class="col-md-8">
                        <asp:TextBox ID="TextBox63" runat="server" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>

            
</div>
    <div>

        &nbsp;</div>
    <div>

        &nbsp;</div>
    <div>

        &nbsp;</div>

    <div>
         <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-6">
                    <div class="col-md-4">
                        <asp:Button ID="btnUpdate" CssClass="btn btn-lg btn-primary" runat="server" OnClientClick="return confirm('Are you sure you want to Update this record?')" Text="Save" Width="100%"/> 

                    </div>
                    <div class="col-md-8">
                        <asp:Button ID="btncancel" CssClass="btn btn-lg btn-primary" runat="server"  Text="Cancel" Width="53%" BorderColor="White"/>
                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>
</div>
    <div>
         
</div>
</asp:Content>

