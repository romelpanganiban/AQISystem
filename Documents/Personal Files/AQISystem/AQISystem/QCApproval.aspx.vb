Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports WebGrease.Activities

Public Class QCApproval
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing Then
            Response.Redirect("~/Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
        Using cmd = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            Session("ControlNo") = dt.Rows(0).Item("ControlNumber")
        End Using
        ''>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

        AQIconn.Open()

        Using cmd = New SqlCommand("select * from AQI1 where ControlNumber= '" & Session("ControlNo") & "'", AQIconn)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)



            If dt.Rows.Count > 0 Then
                fuCasecolumn = dt.Rows(0).Item("CaseAttached")
                lblpackage.Text = dt.Rows(0).Item("Package")
                lbldevice.Text = dt.Rows(0).Item("Device")
                lbllotnumber.Text = dt.Rows(0).Item("LotNumber")

                lblcontrolnumber.Text = dt.Rows(0).Item("ControlNumber")
                lblmachinee.Text = dt.Rows(0).Item("FPMachine")
                lblocccase.Text = dt.Rows(0).Item("OcCase")
            End If


        End Using
        AQIconn.Close()



        Try
            '"~/AQI SYSTEM/Request - Occurence Case/" & Session("ControlNo") & ".jpg"

            ''added by vincent december  2022
            Dim contno As String = Session("ControlNo")

            ''MARCH 3 2023 VINCENT 
            If contno.Length = 12 Then
                contno = Mid(contno, 7, Len(contno))
            ElseIf contno.Length = 11 Then
                contno = Mid(contno, 6, Len(contno))
            ElseIf contno.Length = 10 Then
                contno = Mid(contno, 5, Len(contno))

            End If
            'Image2.ImageUrl = "~/AQI SYSTEM/Request - Occurence Case/" & Session("ControlNo") & fuCasecolumn
            Image2.ImageUrl = "~/AQI SYSTEM/Request - Occurence Case/" & contno & fuCasecolumn

            ''>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>@@@@@@@@@@@@@@@@@@@@@@@@@@@
        Catch ex As Exception
        End Try



    End Sub
    Protected Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click

        If Not (cbQAT.Checked Or cbXRay.Checked Or cbLotOut.Checked Or cbLotSplit.Checked Or
             cb100Insp.Checked Or cb100Retest.Checked Or cb100Reflow.Checked Or
             cbEPinSort.Checked Or cbLTOther1.Checked Or cbLTOther2.Checked) Then
            lblError.Text = "Please select at least one checkbox."
            lblError.ForeColor = System.Drawing.Color.Red
            Return
        End If

        If Page.IsValid Then
            Using cmd = New SqlCommand("dbo.spUpdateQCApproval", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@DefectMode", rblDefectMode.SelectedValue)
                cmd.Parameters.AddWithValue("@InvOnAffLot", rblInvestigation.Text)
                cmd.Parameters.AddWithValue("@LT100PercentInsp", cb100Insp.Checked)
                cmd.Parameters.AddWithValue("@LTXRay", cbXRay.Checked)
                cmd.Parameters.AddWithValue("@LTEpinSorting", cbEPinSort.Checked)
                cmd.Parameters.AddWithValue("@LTLotSplit", cbLotSplit.Checked)
                cmd.Parameters.AddWithValue("@LTQAT", cbQAT.Checked)
                cmd.Parameters.AddWithValue("@LT100PercentReflow", cb100Reflow.Checked)
                cmd.Parameters.AddWithValue("@LT100PercentRetest", cb100Retest.Checked)
                cmd.Parameters.AddWithValue("@LTLotOut", cbLotOut.Checked)
                cmd.Parameters.AddWithValue("@LTOther1", cbLTOther1.Checked)
                cmd.Parameters.AddWithValue("@LTOther1Text", txtLTOther1.Text)
                cmd.Parameters.AddWithValue("@LTOther2", cbLTOther2.Checked)
                cmd.Parameters.AddWithValue("@LTOther2Text", txtLTOther2.Text)
                cmd.Parameters.AddWithValue("@TAPMRequest", cbPMRequest.Checked)
                cmd.Parameters.AddWithValue("@TABanLabelIssue", cbBanLabelIssue.Checked)
                cmd.Parameters.AddWithValue("@TAMachineStop", cbMachineStop.Checked)
                cmd.Parameters.AddWithValue("@TAShipmentBand", cbShipBan.Checked)
                cmd.Parameters.AddWithValue("@TAOther", cbTAOther1.Checked)
                cmd.Parameters.AddWithValue("@TAOtherText", txtTAOther1.Text)
                cmd.Parameters.AddWithValue("@InstructedBy", Session("EmployeeNumber"))
                'cmd.Parameters.AddWithValue("@ProcessIncharge", Session("EmployeeNumber")) 'add by 13486
                cmd.Parameters.AddWithValue("@AQIStatus", "Process Incharge")
                cmd.Parameters.AddWithValue("@InstructedByTime", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
                cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
            End Using
            Response.Redirect("~\Dashboard.aspx")
        End If
    End Sub
End Class