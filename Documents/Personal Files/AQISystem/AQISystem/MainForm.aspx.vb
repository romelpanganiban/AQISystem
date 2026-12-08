Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Imports Rohm.Common.Utility.LotSlipData
Public Class MainForm
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing
            Response.Redirect("~/Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
        Using cmd = New SqlCommand("dbo.spSelect_DefectList", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            For i = 0 To dt.Rows.Count - 1
                ddlCase.Items.Add(dt.Rows(i).Item("DefectMode"))
            Next
        End Using



        'If Not IsPostBack Then

        '    Using cmd = New SqlCommand("dbo.spGetControlNo", AQIconn)
        '        cmd.CommandType = CommandType.StoredProcedure
        '        cmd.Parameters.AddWithValue("@ProcType", "S")
        '        Dim da = New SqlDataAdapter(cmd)
        '        Dim dt = New DataTable
        '        da.Fill(dt)
        '        If dt.Rows.Count > 0 Then
        '            Dim ControlNumber As String = CInt(dt.Rows(0).Item("ControlNo")) + 1
        '            If ControlNumber.Length = 1 Then
        '                ControlNumber = "000" & ControlNumber
        '            ElseIf ControlNumber.Length = 2 Then
        '                ControlNumber = "00" & ControlNumber
        '            ElseIf ControlNumber.Length = 3 Then
        '                ControlNumber = "0" & ControlNumber
        '            End If
        '            Session("ControlNumber") = ControlNumber
        '            txtControlNo.Text = "S-" & ControlNumber
        '        Else
        '            txtControlNo.Text = "S-0001"
        '            Session("ControlNumber") = "0001"
        '        End If
        '    End Using


        'End If


        txtQRLotSlip.Focus
        txtOccurenceDate.Text = DateTime.Today.ToString("yyyy-MM-dd")
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        fuCasename = Path.GetFileName(fuCase.PostedFile.FileName)
        fuCaseextension = Path.GetExtension(fuCase.PostedFile.FileName)
        fuCasepath = Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & txtControlNo.Text & fuCaseextension
        If ddlLocation.SelectedItem.Text = "--SELECT LOCATION--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid location.')", True)
            Exit Sub
        End If
        If ddlWireType.SelectedItem.Text = "--SELECT WIRE TYPE--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid wire type.')", True)
            Exit Sub
        End If
        If ddlRank.SelectedItem.Text = "--SELECT RANK--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid rank.')", True)
            Exit Sub
        End If
        If ddldefCat.SelectedItem.Text = "--SELECT DETECTION CATEGORY--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid defect.')", True)
            Exit Sub
        End If
        If ddlCase.SelectedItem.Text = "--SELECT CASE--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid case.')", True)
            Exit Sub
        End If
        If ddlDPProcess.SelectedItem.Text = "--SELECT PROCESS--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid discovery process.')", True)
            Exit Sub
        End If
        If ddlFPProcess.SelectedItem.Text = "--SELECT PROCESS--" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a valid feedback process.')", True)
            Exit Sub
        End If
        If txtLotNumber.Text <> "" And txtControlNo.Text <> "" Then

            Try
                If fuCase.HasFile = True Then
                    Dim FileType As String = System.IO.Path.GetExtension(fuCase.FileName)
                    fuCase.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & txtControlNo.Text & FileType)
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please attach evidence for occurence condition')", True)
                    Exit Sub
                End If
                Using cmd = New SqlCommand("dbo.spInsertAQI1V2", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@AddedBy", Session("FirstName") & " " & Session("LastName"))
                    cmd.Parameters.AddWithValue("@DateAdded", Format(Now, "yyyy-MM-dd HH:mm:ss.fff"))
                    cmd.Parameters.AddWithValue("@ControlNumber", txtControlNo.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@Andon", rblAndon.SelectedValue.ToUpper)
                    'cmd.Parameters.AddWithValue("@Andon", rblAndon.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@AndonPerson1", txtConcernedPerson1.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@AndonPerson2", txtConcernedPerson2.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@AndonPerson3", txtConcernedPerson3.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@AndonPerson4", txtConcernedPerson4.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@AndonPerson5", txtConcernedPerson5.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@DPDivDept", txtDPDivDept.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@DPSection", txtDPSection.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@DPProcess", ddlDPProcess.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@DPMachine", txtDPMachine.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@FPDivDept", txtFPDivDept.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@FPSection", txtFPSection.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@FPProcess", ddlFPProcess.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@FPMachine", txtFPMachine.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@OCCase", ddlCase.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@OccDate", Format(Convert.ToDateTime(txtOccurenceDate.Text), "yyyy-MM-dd HH:mm:ss.fff"))
                    cmd.Parameters.AddWithValue("@Package", txtPackage.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@Device", txtDevice.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@LotNumber", txtLotNumber.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@ORPn", Convert.ToInt32(txtPn.Text))
                    cmd.Parameters.AddWithValue("@ORN", Convert.ToInt32(txtN.Text))
                    cmd.Parameters.AddWithValue("@CondAndTrend", txtConditionAndTrend.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@OccurenceTrend", rblOccurenceTrend.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@OccurenceTrendText", txtOccurenceTrend.Text.ToUpper)
                    cmd.Parameters.AddWithValue("@IssuedBy", Session("EmployeeNumber"))
                    cmd.Parameters.AddWithValue("@ProcessIncharge", "")
                    cmd.Parameters.AddWithValue("@AQIStatus", "QC Approval")
                    cmd.Parameters.AddWithValue("@WireType", ddlWireType.Text)
                    cmd.Parameters.AddWithValue("@Location", ddlLocation.Text)
                    cmd.Parameters.AddWithValue("@Rank", ddlRank.Text)
                    cmd.Parameters.AddWithValue("@DetectCategory", ddldefCat.Text) 'added by 13486
                    cmd.Parameters.AddWithValue("@CaseAttached", fuCaseextension)

                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)

                    'constrring.Open()

                    'Using comd = New SqlCommand("update AQI1 set OccCause= '" & "" & "',CountOccCause= '" & "" & "',OutCause= '" & "" & "',CoutOutCause= '" & "" & "', where ControlNumber= '" & Session("ControlNumber") & "'", constrring)
                    '    Dim daa = New SqlDataAdapter(comd)
                    '    Dim dtt = New DataTable
                    '    comd.ExecuteNonQuery()
                    '    daa.Fill(dtt)

                    'End Using
                    'constrring.Close()

                    ' Assuming the first stored procedure returns the LotNumber
                    'Dim lotNumber As String = dt.Rows(0)("LotNumber").ToString()

                    ' Insert control number using the second stored procedure
                    Using cmd1 = New SqlCommand("dbo.spInsertControlNumber", AQIconn)
                        cmd1.CommandType = CommandType.StoredProcedure
                        cmd1.Parameters.AddWithValue("@ProcType", ddlFPProcess.Text)
                        cmd1.Parameters.AddWithValue("@ControlNo", Session("ControlNumber"))
                        Dim da1 = New SqlDataAdapter(cmd1)
                        Dim dt1 = New DataTable
                        da1.Fill(dt1)
                    End Using

                    ' Second stored procedure for holding the lots
                    'Using cmd2 = New SqlCommand("dbo.sprAQISystemRAISLotHold", RAISconn)
                    '    cmd2.CommandType = CommandType.StoredProcedure
                    '    cmd2.Parameters.AddWithValue("@action", "HOLD")
                    '    cmd2.Parameters.AddWithValue("@AssyLotNo", lotNumber)
                    '    cmd2.Parameters.AddWithValue("@HoldDate", Format(Now, "yyyy-MM-dd HH:mm:ss.fff"))
                    '    cmd2.Parameters.AddWithValue("@Empname", Session("FirstName") & " " & Session("LastName"))
                    '    cmd2.Parameters.AddWithValue("@Empno", Session("EmployeeNumber"))
                    '    cmd2.Parameters.AddWithValue("@Division", "")
                    '    cmd2.Parameters.AddWithValue("@Process", ddlFPProcess.Text)
                    '    cmd2.Parameters.AddWithValue("@ReleasebyEmpno", Session("EmployeeNumber"))
                    '    cmd2.Parameters.AddWithValue("@AccountLevel", Session("ERole"))

                    '    Dim da2 = New SqlDataAdapter(cmd2)
                    '    Dim dt2 = New DataTable
                    '    da2.Fill(dt2)
                    'End Using


                End Using

            Catch ex As Exception
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please input required data')", True)
            End Try
        Else
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please input required data')", True)
        End If

        constrring.Close()
        constrring.Open()
        Try


            Using cmd2 = New SqlCommand("select * from AQI1 where ControlNumber= '" & ddlFPProcess.Text & "-" & Session("ControlNumber") & "'", constrring)
                Dim da2 = New SqlDataAdapter(cmd2)
                Dim dt2 = New DataTable
                da2.Fill(dt2)

                If dt2.Rows.Count > 0 Then
                    Dim com As New SqlCommand("UPDATE AQI1 SET CaseAttached= '" & fuCaseextension & "' where='" & ddlFPProcess.Text & "-" & Session("ControlNumber") & "'", constrring)
                    com.ExecuteNonQuery()
                End If
            End Using
        Catch ex As Exception

        End Try
        constrring.Close()

        ''Session.Clear()
        Response.Redirect("~/Dashboard.aspx")

    End Sub
    Protected Sub txtQRLotSlip_TextChanged(sender As Object, e As EventArgs) Handles txtQRLotSlip.TextChanged
            If txtQRLotSlip.Text.Length = 252 Then
                txtQRLotSlip.Text.ToUpper()
                Dim LotSlipData As Collection
                LotSlipData = New Collection
                LotSlipData = GetLotSlipData(txtQRLotSlip.Text)
                txtLotNumber.Text = LotSlipData("LotNumber")
                txtPackage.Text = LotSlipData("PackageName")
            txtDevice.Text = LotSlipData("BCQRCMdlNameTpngDir")
            txtQRLotSlip.Text = ""
                txtQRLotSlip.Enabled = False
            ElseIf txtQRLotSlip.Text.Length = 50 Then
                txtDevice.Text = txtQRLotSlip.Text.Substring(0, 20).Replace(" ", "")
                txtLotNumber.Text = txtQRLotSlip.Text.Substring(20, 10).Replace(" ", "")
                txtPackage.Text = txtQRLotSlip.Text.Substring(40, 10).Replace(" ", "")
                txtQRLotSlip.Text = ""
                txtQRLotSlip.Enabled = False
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please input valid lot slip data')", true)
                txtQRLotSlip.Text = ""
                txtQRLotSlip.Focus
            End If
    End Sub
    Protected Sub btnInputQR_Click(sender As Object, e As EventArgs) Handles btnInputQR.Click
        txtPackage.Text = ""
        txtLotNumber.Text = ""
        txtDevice.Text = ""
        txtQRLotSlip.Text = ""
        txtQRLotSlip.Enabled = True
        txtQRLotSlip.Focus
    End Sub
    Protected Sub rblOccurenceTrend_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rblOccurenceTrend.SelectedIndexChanged
        If rblOccurenceTrend.Text = "Found"
            txtOccurenceTrend.Enabled = True
            ReqFilOccTrend2.Enabled = True
        Else
            txtOccurenceTrend.Enabled = False
            ReqFilOccTrend2.Enabled = False
            txtOccurenceTrend.Text = ""
        End If
    End Sub

    Protected Sub ddlFPProcess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFPProcess.SelectedIndexChanged
        Using cmd = New SqlCommand("dbo.spGetControlNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@ProcType", ddlFPProcess.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count > 0 Then
                Dim ControlNumber As String = CInt(dt.Rows(0).Item("ControlNo") + 1)
                If ControlNumber.Length = 1Then
                    ControlNumber = "000" & ControlNumber
                ElseIf ControlNumber.Length = 2
                    ControlNumber = "00" & ControlNumber
                ElseIf ControlNumber.Length = 3
                    ControlNumber = "0" & ControlNumber
                End If
                Session("ControlNumber") = ControlNumber
                txtControlNo.Text = ddlFPProcess.Text & "-" & ControlNumber
            Else
                txtControlNo.Text = ddlFPProcess.Text & "-0001"
                Session("ControlNumber") = "0001"
            End If
        End Using
        
    End Sub
End Class