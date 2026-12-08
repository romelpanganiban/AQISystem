Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports GemBox.Spreadsheet
Imports GemBox.Spreadsheet.Drawing
Imports AjaxControlToolkit

Imports System.Linq
Imports System.Web.UI.WebControls

'Imports WebApplicationVB.BootstrapClassA
Public Class LotTreatmentResult
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Public RAISconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("RAISConn").ConnectionString)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("EmployeeNumber") Is Nothing Then
            ' Minor: prefer forward slash in WebForms app paths
            Response.Redirect("~/Login.aspx")
        End If

        Page.MaintainScrollPositionOnPostBack = True

        If Not IsPostBack Then


            If Session("eRole") IsNot Nothing Then

                Dim role As String = Session("eRole").ToString().ToUpper()

                If role = "QC" OrElse role = "QCM" Then
                    btnForSignLotTreatment.Enabled = True
                Else
                    btnForSignLotTreatment.Enabled = False
                End If

            Else
                btnForSignLotTreatment.Enabled = False
            End If






            ' 1) Open ONE connection and reuse it
            Dim connString As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
            Using AQIconn As New SqlConnection(connString)
                AQIconn.Open()
                'BindGridOnly()
                ' ----------------- spGetLOTR + per-lot EHIS + UPDATE -----------------
                Dim dt As New DataTable()
                Using cmd As New SqlCommand("dbo.spGetLOTR", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using

                For i As Integer = 0 To dt.Rows.Count - 1
                    ' Set Lot From / To once
                    If i = 0 Then
                        lblLotFrom.Text = CStr(dt.Rows(i)("LotNumber"))
                    ElseIf i = dt.Rows.Count - 1 Then
                        lblLotTo.Text = CStr(dt.Rows(i)("LotNumber"))
                    End If

                    ' Get EHIS Good/NG for this lot/process
                    Dim dt1 As New DataTable()
                    'Using cmd1 As New SqlCommand("dbo.spGetEHISGoodNG", AQIconn)
                    '    cmd1.CommandType = CommandType.StoredProcedure
                    '    cmd1.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt.Rows(i)("LotNumber"))
                    '    cmd1.Parameters.Add("@Process", SqlDbType.VarChar, 50).Value = CStr(Session("Process"))
                    '    Using da1 As New SqlDataAdapter(cmd1)
                    '        da1.Fill(dt1)
                    '    End Using
                    'End Using

                    ' If there's at least one EHIS row, update LOTR (ExecuteNonQuery for updates)
                    ' EHIS found?

                    If dt1.Rows.Count >= 1 Then

                        ' ✅ FIXED: take latest EHIS only (NO SUM)
                        Dim good As Integer = 0
                        Dim ng As Integer = 0

                        good = Convert.ToInt32(If(IsDBNull(dt1.Rows(0)("GoodQty")), 0, dt1.Rows(0)("GoodQty")))
                        ng = Convert.ToInt32(If(IsDBNull(dt1.Rows(0)("NGQty")), 0, dt1.Rows(0)("NGQty")))

                        Using cmd2 As New SqlCommand("dbo.spUpdateEHISGoodNG", AQIconn)
                            cmd2.CommandType = CommandType.StoredProcedure
                            cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                            cmd2.Parameters.Add("@Process", SqlDbType.VarChar, 50).Value = CStr(Session("Process"))
                            cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt.Rows(i)("LotNumber")).Trim()
                            cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = good
                            cmd2.Parameters.Add("@NGQty", SqlDbType.Int).Value = ng
                            cmd2.ExecuteNonQuery()
                        End Using
                    Else
                        ' No EHIS rows: allow manual only if this row's lot matches the label
                        Dim currentLot As String = CStr(dt.Rows(i)("LotNumber")).Trim()
                        Dim selecedLot As String = CStr(dt.Rows(i)("LotNumber")).Trim()
                        If String.Equals(currentLot, selecedLot, StringComparison.OrdinalIgnoreCase) Then
                            Dim manualGood As Integer = 0
                            Dim manualNg As Integer = 0

                            If Not Integer.TryParse(TextBox1.Text, manualGood) Then manualGood = 0
                            If Not Integer.TryParse(TextBox2.Text, manualNg) Then manualNg = 0

                            If manualGood <> 0 OrElse manualNg <> 0 Then
                                Using cmd2 As New SqlCommand("dbo.spUpdateEHISGoodNG", AQIconn)
                                    cmd2.CommandType = CommandType.StoredProcedure
                                    cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                                    cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = currentLot
                                    cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = manualGood
                                    cmd2.Parameters.Add("@NGQty", SqlDbType.Int).Value = manualNg
                                    cmd2.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End If


                    'If dt1.Rows.Count >= 1 Then
                    '    Using cmd2 As New SqlCommand("dbo.spUpdateLOTRGoodNG", AQIconn)
                    '        cmd2.CommandType = CommandType.StoredProcedure

                    '        ' IMPORTANT: Parameter names must match the SP signature exactly.
                    '        cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                    '        cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt1.Rows(0)("LotNumber"))
                    '        cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = Convert.ToInt32(dt1.Rows(0)("GoodQty"))
                    '        ' If the SP expects @NGQty (NOT @GoodNGQty), change the name here:
                    '        cmd2.Parameters.Add("@GoodNGQty", SqlDbType.Int).Value = Convert.ToInt32(dt1.Rows(0)("NGQty"))

                    '        cmd2.ExecuteNonQuery()
                    '    End Using
                    'End If
                Next

                ' ----------------- spGetLOTRFinal + bind grid -----------------
                Dim dt3 As New DataTable()

                Using cmd3 As New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
                    cmd3.CommandType = CommandType.StoredProcedure
                    cmd3.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                    'cmd3.Parameters.Add("@Process", SqlDbType.VarChar, 20).Value = CStr(Session("Process"))

                    Using da3 As New SqlDataAdapter(cmd3)
                        da3.Fill(dt3)
                    End Using
                End Using

                dgvLotTreatment.DataSource = dt3
                dgvLotTreatment.DataBind()
                For i As Integer = 0 To dt3.Rows.Count - 1
                    If Not Convert.IsDBNull(dt3.Rows(i)("DiscoveryLot")) AndAlso Convert.ToInt32(dt3.Rows(i)("DiscoveryLot")) = 0 Then
                        lblMachineNo.Text = CStr(dt3.Rows(i)("MachineNo"))
                        lblLotNo.Text = CStr(dt3.Rows(i)("LotNumber"))
                        lblProcess.Text = CStr(dt3.Rows(i)("WProcess"))
                        Exit For
                    End If
                Next

                ' ----------------- spGetAQI2 -----------------
                Dim dtAQI2 As New DataTable()
                Using cmd As New SqlCommand("dbo.spGetAQI2", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dtAQI2)
                    End Using
                End Using

                If dtAQI2.Rows.Count > 0 Then
                    Session("SavingAQI2") = False
                    txtBasisOfIdentification.Text = CStr(dtAQI2.Rows(0)("BasisOfID"))
                    If CStr(dtAQI2.Rows(0)("NeceShipOutLots")) = "No" Then
                        rbNecessity.SelectedIndex = 0
                    ElseIf CStr(dtAQI2.Rows(0)("NeceShipOutLots")) = "Need" Then
                        rbNecessity.SelectedIndex = 1
                    Else
                        rbNecessity.SelectedIndex = -1
                    End If
                    txtDateIssued.Text = Format(dtAQI2.Rows(0)("DateIssued"), "yyyy-MM-dd")
                    txtIncharge.Text = CStr(dtAQI2.Rows(0)("InCharge"))

                    cbOtherDocs.Items(0).Selected = Convert.ToBoolean(dtAQI2.Rows(0)("LotSlip"))
                    cbOtherDocs.Items(1).Selected = Convert.ToBoolean(dtAQI2.Rows(0)("WorkRecord"))
                    cbOtherDocs.Items(2).Selected = Convert.ToBoolean(dtAQI2.Rows(0)("PMRecord"))
                    cbOtherDocs.Items(3).Selected = Convert.ToBoolean(dtAQI2.Rows(0)("InspectionRecord"))
                    cbOtherDocs.Items(4).Selected = Convert.ToBoolean(dtAQI2.Rows(0)("DefectAnalysis"))

                    txtOtherDocs.Text = CStr(dtAQI2.Rows(0)("OtherDocsAttached"))

                    If CStr(dtAQI2.Rows(0)("Reliability")) = "OK" Then
                        rbReliability.SelectedIndex = 0
                    ElseIf CStr(dtAQI2.Rows(0)("Reliability")) = "NG" Then
                        rbReliability.SelectedIndex = 1
                    Else
                        rbReliability.SelectedIndex = -1
                    End If
                    txtReliability.Text = CStr(dtAQI2.Rows(0)("ReliabilityText"))

                    If CStr(dtAQI2.Rows(0)("Sorting")) = "OK" Then
                        rbSorting.SelectedIndex = 0
                    ElseIf CStr(dtAQI2.Rows(0)("Sorting")) = "NG" Then
                        rbSorting.SelectedIndex = 1
                    Else
                        rbSorting.SelectedIndex = -1
                    End If
                    txtN.Text = CStr(dtAQI2.Rows(0)("SortingN"))
                    txtPn.Text = CStr(dtAQI2.Rows(0)("SortingPN"))

                    If CStr(dtAQI2.Rows(0)("IDOfOccCause")) = "OK" Then
                        rbIdentificationOfOcc.SelectedIndex = 0
                    ElseIf CStr(dtAQI2.Rows(0)("IDOfOccCause")) = "NG" Then
                        rbIdentificationOfOcc.SelectedIndex = 1
                    Else
                        rbIdentificationOfOcc.SelectedIndex = -1
                    End If
                    txtIdentificationOfOcc.Text = CStr(dtAQI2.Rows(0)("IDOfOccCauseText"))

                    If CStr(dtAQI2.Rows(0)("LiftBanLabel")) = "OK" Then
                        rbLifting.SelectedIndex = 0
                    ElseIf CStr(dtAQI2.Rows(0)("LiftBanLabel")) = "NG" Then
                        rbLifting.SelectedIndex = 1
                    Else
                        rbLifting.SelectedIndex = -1
                    End If
                    txtLifting.Text = CStr(dtAQI2.Rows(0)("LiftBanLabelText"))

                    If CStr(dtAQI2.Rows(0)("LotJudgement")) = "Proceed" Then
                        rbLotJud.SelectedIndex = 0
                    ElseIf CStr(dtAQI2.Rows(0)("LotJudgement")) = "Lot Out" Then
                        rbLotJud.SelectedIndex = 1
                    Else
                        rbLotJud.SelectedIndex = -1
                    End If
                Else
                    Session("SavingAQI2") = True
                End If

                ' ----------------- spGetAQI3 -----------------
                Dim dtAQI3 As New DataTable()
                Using cmd As New SqlCommand("dbo.spGetAQI3", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dtAQI3)
                    End Using
                End Using

                If dtAQI3.Rows.Count > 0 Then
                    Session("SavingAQI3") = False
                    txtOccCause.Text = CStr(dtAQI3.Rows(0)("OccCause"))

                    If CStr(dtAQI3.Rows(0)("OccCauseAnnexDoc")) = "None" Then
                        rbOccurenceCause.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("OccCauseAnnexDoc")) = "Yes" Then
                        rbOccurenceCause.SelectedIndex = 1
                    Else
                        rbOccurenceCause.SelectedIndex = -1
                    End If

                    txtOccCauseNo1.Text = CStr(dtAQI3.Rows(0)("OccCauseNo1"))
                    txtOccCauseNo2.Text = CStr(dtAQI3.Rows(0)("OccCauseNo2"))
                    txtCounterOccCause.Text = CStr(dtAQI3.Rows(0)("CountOccCause"))

                    If CStr(dtAQI3.Rows(0)("CountOccCauseAnnexDoc")) = "With" Then
                        rbCounterOccCause.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("CountOccCauseAnnexDoc")) = "Without" Then
                        rbCounterOccCause.SelectedIndex = 1
                    Else
                        rbCounterOccCause.SelectedIndex = -1
                    End If

                    txtOutflowCause.Text = CStr(dtAQI3.Rows(0)("OutCause"))

                    If CStr(dtAQI3.Rows(0)("OutCauseAnnexDoc")) = "None" Then
                        rbOutflowCause.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("OutCauseAnnexDoc")) = "Yes" Then
                        rbOutflowCause.SelectedIndex = 1
                    Else
                        rbOutflowCause.SelectedIndex = -1
                    End If

                    txtOutFlowNo1.Text = CStr(dtAQI3.Rows(0)("OutCauseNo1"))
                    txtOutFlowNo2.Text = CStr(dtAQI3.Rows(0)("OutCauseNo2"))
                    txtCounterOutflowCause.Text = CStr(dtAQI3.Rows(0)("CountOutCause"))

                    If CStr(dtAQI3.Rows(0)("CountOutCauseAnnexDoc")) = "With" Then
                        rbCounterOutflowCause.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("CountOutCauseAnnexDoc")) = "Without" Then
                        rbCounterOutflowCause.SelectedIndex = 1
                    Else
                        rbCounterOutflowCause.SelectedIndex = -1
                    End If

                    txtInchargeOccCause.Text = CStr(dtAQI3.Rows(0)("Incharge1"))
                    txtDeadlineOccCause.Text = Format(dtAQI3.Rows(0)("Deadline1"), "yyyy-MM-dd")
                    txtInchargeOutFlow.Text = CStr(dtAQI3.Rows(0)("Incharge2"))
                    txtDeadlineOutFlow.Text = Format(dtAQI3.Rows(0)("Deadline2"), "yyyy-MM-dd")

                    ddOccCauseMan.Text = CStr(dtAQI3.Rows(0)("OccCauseMan"))
                    ddOccCauseMachine.Text = CStr(dtAQI3.Rows(0)("OccCauseMachine"))
                    ddOccCauseMethod.Text = CStr(dtAQI3.Rows(0)("OccCauseMethod"))
                    ddOccCauseMaterial.Text = CStr(dtAQI3.Rows(0)("OccCauseMaterial"))
                    ddOutCauseMan.Text = CStr(dtAQI3.Rows(0)("OutCauseMan"))
                    ddOutCauseMachine.Text = CStr(dtAQI3.Rows(0)("OutCauseMachine"))
                    ddOutCauseMethod.Text = CStr(dtAQI3.Rows(0)("OutCauseMethod"))
                    ddOutCauseMaterial.Text = CStr(dtAQI3.Rows(0)("OutCauseMaterial"))

                    If CStr(dtAQI3.Rows(0)("EffectConfirmation")) = "Need" Then
                        rbEffectConfirm.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("EffectConfirmation")) = "No Need" Then
                        rbEffectConfirm.SelectedIndex = 1
                    Else
                        rbEffectConfirm.SelectedIndex = -1
                    End If

                    txtDetails.Text = CStr(dtAQI3.Rows(0)("DetailOfImp"))
                    txtConfResult.Text = CStr(dtAQI3.Rows(0)("ConfirmResult"))
                    txtDateDoneEffect.Text = Format(dtAQI3.Rows(0)("DateDone"), "yyyy-MM-dd")
                    txtInchargeEffect.Text = CStr(dtAQI3.Rows(0)("InCharge"))

                    If CStr(dtAQI3.Rows(0)("Judgement")) = "Passed" Then
                        rbJudgementEffect.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("Judgement")) = "Failed" Then
                        rbJudgementEffect.SelectedIndex = 1
                    Else
                        rbJudgementEffect.SelectedIndex = -1
                    End If

                    If CStr(dtAQI3.Rows(0)("EffCheckLongRun")) = "Need" Then
                        rbEffectLongRun.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("EffCheckLongRun")) = "No Need" Then
                        rbEffectLongRun.SelectedIndex = 1
                    Else
                        rbEffectLongRun.SelectedIndex = -1
                    End If

                    If CStr(dtAQI3.Rows(0)("Standardization")) = "Need" Then
                        rbStandard.SelectedIndex = 0
                    ElseIf CStr(dtAQI3.Rows(0)("Standardization")) = "No Need" Then
                        rbStandard.SelectedIndex = 1
                    Else
                        rbStandard.SelectedIndex = -1
                    End If
                Else
                    Session("SavingAQI3") = True
                End If

            End Using ' <-- END SqlConnection scope

        End If ' Not IsPostBack

        ' Highlight row AFTER the grid is bound (on first load) or if ViewState has kept rows
        For i As Integer = 0 To dgvLotTreatment.Rows.Count - 1
            If dgvLotTreatment.Rows(i).Cells(5).Text = CStr(Session("LotNumber")) Then
                dgvLotTreatment.Rows(i).BackColor = System.Drawing.Color.Yellow
                Exit For
            End If
        Next

        If CStr(Session("ERole")) = "QC" OrElse CStr(Session("ERole")) = "ADMINISTRATOR" OrElse CStr(Session("ERole")) = "QCM" Then
            dgvLotTreatment.Columns(1).Visible = True
        Else
            dgvLotTreatment.Columns(1).Visible = False
        End If
    End Sub


    Private Sub BindGridOnly()

        Dim connString As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString

        Using conn As New SqlConnection(connString)
            conn.Open()

            Dim dt As New DataTable()
            Using cmd As New SqlCommand("dbo.spGetLOTRFinal", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                'cmd.Parameters.Add("@Process", SqlDbType.VarChar, 20).Value = CStr(Session("Process"))

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dgvLotTreatment.DataSource = dt
            dgvLotTreatment.DataBind()
        End Using

    End Sub


    Protected Sub btnSyncEHIS_Click(sender As Object, e As EventArgs)


        'Dim connString As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
        'Using AQIconn As New SqlConnection(connString)
        '    AQIconn.Open()

        '    ' ----------------- spGetLOTR + per-lot EHIS + UPDATE -----------------
        '    Dim dt As New DataTable()
        '    Using cmd As New SqlCommand("dbo.spGetLOTR", AQIconn)
        '        cmd.CommandType = CommandType.StoredProcedure
        '        cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
        '        Using da As New SqlDataAdapter(cmd)
        '            da.Fill(dt)
        '        End Using
        '    End Using

        '    For i As Integer = 0 To dt.Rows.Count - 1
        '        ' Set Lot From / To once
        '        If i = 0 Then
        '            lblLotFrom.Text = CStr(dt.Rows(i)("LotNumber"))
        '        ElseIf i = dt.Rows.Count - 1 Then
        '            lblLotTo.Text = CStr(dt.Rows(i)("LotNumber"))
        '        End If

        '        ' Get EHIS Good/NG for this lot/process
        '        Dim dt1 As New DataTable()
        '        Using cmd1 As New SqlCommand("dbo.spGetEHISGoodNG", AQIconn)
        '            cmd1.CommandType = CommandType.StoredProcedure
        '            cmd1.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt.Rows(i)("LotNumber"))
        '            cmd1.Parameters.Add("@Process", SqlDbType.VarChar, 50).Value = CStr(Session("Process"))
        '            Using da1 As New SqlDataAdapter(cmd1)
        '                da1.Fill(dt1)
        '            End Using
        '        End Using

        '        ' If there's at least one EHIS row, update LOTR (ExecuteNonQuery for updates)
        '        ' EHIS found?

        '        If dt1.Rows.Count >= 1 Then

        '            ' ✅ FIXED: take latest EHIS only (NO SUM)
        '            Dim good As Integer = 0
        '            Dim ng As Integer = 0

        '            good = Convert.ToInt32(If(IsDBNull(dt1.Rows(0)("GoodQty")), 0, dt1.Rows(0)("GoodQty")))
        '            ng = Convert.ToInt32(If(IsDBNull(dt1.Rows(0)("NGQty")), 0, dt1.Rows(0)("NGQty")))

        '            Using cmd2 As New SqlCommand("dbo.spUpdateEHISGoodNG", AQIconn)
        '                cmd2.CommandType = CommandType.StoredProcedure
        '                cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
        '                cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt.Rows(i)("LotNumber")).Trim()
        '                cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = good
        '                cmd2.Parameters.Add("@NGQty", SqlDbType.Int).Value = ng
        '                cmd2.ExecuteNonQuery()
        '            End Using


        '        Else
        '            ' No EHIS rows: allow manual only if this row's lot matches the label
        '            Dim currentLot As String = CStr(dt.Rows(i)("LotNumber")).Trim()
        '            Dim selecedLot As String = CStr(dt.Rows(i)("LotNumber")).Trim()
        '            If String.Equals(currentLot, selecedLot, StringComparison.OrdinalIgnoreCase) Then
        '                Dim manualGood As Integer = 0
        '                Dim manualNg As Integer = 0

        '                If Not Integer.TryParse(TextBox1.Text, manualGood) Then manualGood = 0
        '                If Not Integer.TryParse(TextBox2.Text, manualNg) Then manualNg = 0

        '                If manualGood <> 0 OrElse manualNg <> 0 Then
        '                    Using cmd2 As New SqlCommand("dbo.spUpdateEHISGoodNG", AQIconn)
        '                        cmd2.CommandType = CommandType.StoredProcedure
        '                        cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
        '                        cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = currentLot
        '                        cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = manualGood
        '                        cmd2.Parameters.Add("@NGQty", SqlDbType.Int).Value = manualNg
        '                        cmd2.ExecuteNonQuery()
        '                    End Using
        '                End If
        '            End If
        '        End If


        '        'If dt1.Rows.Count >= 1 Then
        '        '    Using cmd2 As New SqlCommand("dbo.spUpdateLOTRGoodNG", AQIconn)
        '        '        cmd2.CommandType = CommandType.StoredProcedure

        '        '        ' IMPORTANT: Parameter names must match the SP signature exactly.
        '        '        cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
        '        '        cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt1.Rows(0)("LotNumber"))
        '        '        cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = Convert.ToInt32(dt1.Rows(0)("GoodQty"))
        '        '        ' If the SP expects @NGQty (NOT @GoodNGQty), change the name here:
        '        '        cmd2.Parameters.Add("@GoodNGQty", SqlDbType.Int).Value = Convert.ToInt32(dt1.Rows(0)("NGQty"))

        '        '        cmd2.ExecuteNonQuery()
        '        '    End Using
        '        'End If
        '    Next




    Dim connString As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString

    Using conn As New SqlConnection(connString)
        conn.Open()

        Dim dtEHIS As New DataTable()
        Using cmd As New SqlCommand("dbo.spGetEHISGoodNG", conn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = lblLotNo.Text
            cmd.Parameters.Add("@Process", SqlDbType.VarChar, 20).Value = Session("Process")

            Using da As New SqlDataAdapter(cmd)
                da.Fill(dtEHIS)
            End Using
        End Using

        If dtEHIS.Rows.Count > 0 Then
            Dim good As Integer = Convert.ToInt32(dtEHIS.Rows(0)("GoodQty"))
            Dim ng As Integer = Convert.ToInt32(dtEHIS.Rows(0)("NGQty"))

            Using cmd As New SqlCommand("dbo.spUpdateEHISGoodNG", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                cmd.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = lblLotNo.Text
                cmd.Parameters.Add("@GoodQty", SqlDbType.Int).Value = good
                cmd.Parameters.Add("@NGQty", SqlDbType.Int).Value = ng
                cmd.ExecuteNonQuery()
            End Using
        End If

    End Using

    BindGridOnly()

End Sub



    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '    If Session("EmployeeNumber") = Nothing Then
    '        Response.Redirect("~\Login.aspx")
    '    End If
    '    Page.MaintainScrollPositionOnPostBack = True
    '    If Not IsPostBack Then

    '        Using cmd = New SqlCommand("dbo.spGetLOTR", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            'dgvLotTreatment.DataSource = dt
    '            For i = 0 To dt.Rows.Count - 1
    '                Using cmd1 = New SqlCommand("dbo.spGetEHISGoodNG", AQIconn)
    '                    cmd1.CommandType = CommandType.StoredProcedure
    '                    cmd1.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt.Rows(i)("LotNumber"))
    '                    cmd1.Parameters.Add("@Process", SqlDbType.VarChar, 50).Value = CStr(Session("Process"))

    '                    Dim dt1 As New DataTable()
    '                    Using da1 As New SqlDataAdapter(cmd1)
    '                        da1.Fill(dt1)
    '                    End Using

    '                    ' Set Lot From / To once
    '                    If i = 0 Then
    '                        lblLotFrom.Text = CStr(dt.Rows(i)("LotNumber"))
    '                    ElseIf i = dt.Rows.Count - 1 Then
    '                        lblLotTo.Text = CStr(dt.Rows(i)("LotNumber"))
    '                    End If

    '                    ' If there is at least one EHIS row, perform the update
    '                    If dt1.Rows.Count >= 1 Then
    '                        Using cmd2 = New SqlCommand("dbo.spUpdateLOTRGoodNG", AQIconn)
    '                            cmd2.CommandType = CommandType.StoredProcedure

    '                            ' IMPORTANT: Make sure these parameter names match the SP exactly.
    '                            cmd2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
    '                            cmd2.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = CStr(dt1.Rows(0)("LotNumber"))
    '                            cmd2.Parameters.Add("@GoodQty", SqlDbType.Int).Value = CInt(dt1.Rows(0)("GoodQty"))
    '                            ' If SP expects @NGQty (not @GoodNGQty), change this name accordingly:
    '                            cmd2.Parameters.Add("@GoodNGQty", SqlDbType.Int).Value = CInt(dt1.Rows(0)("NGQty"))

    '                            ' Use ExecuteNonQuery for UPDATE
    '                            cmd2.ExecuteNonQuery()
    '                        End Using
    '                    End If
    '                End Using
    '            Next
    '            Using cmd3 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
    '                cmd3.CommandType = CommandType.StoredProcedure
    '                cmd3.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))

    '                Dim dt3 As New DataTable()
    '                Using da3 As New SqlDataAdapter(cmd3)
    '                    da3.Fill(dt3)
    '                End Using

    '                dgvLotTreatment.DataSource = dt3
    '                dgvLotTreatment.DataBind()

    '                For i = 0 To dt3.Rows.Count - 1
    '                    ' Be defensive with NULLs/DB types
    '                    If Not Convert.IsDBNull(dt3.Rows(i)("DiscoveryLot")) AndAlso Convert.ToInt32(dt3.Rows(i)("DiscoveryLot")) = 0 Then
    '                        lblMachineNo.Text = CStr(dt3.Rows(i)("MachineNo"))
    '                        lblLotNo.Text = CStr(dt3.Rows(i)("LotNumber"))
    '                        lblProcess.Text = CStr(dt3.Rows(i)("WProcess"))
    '                    End If
    '                Next
    '            End Using
    '            'For i = 0 To dt.Rows.Count - 1
    '            '    Using cmd1 = New SqlCommand("dbo.spGetEHISGoodNG", AQIconn)
    '            '        cmd1.CommandType = CommandType.StoredProcedure
    '            '        cmd1.Parameters.AddWithValue("@LotNumber", dt.Rows(i).Item("LotNumber"))
    '            '        cmd1.Parameters.AddWithValue("@Process", Session("Process"))
    '            '        Dim da1 = New SqlDataAdapter(cmd1)
    '            '        Dim dt1 = New DataTable
    '            '        da1.Fill(dt1)
    '            '        If i = 0 Then
    '            '            lblLotFrom.Text = dt.Rows(i).Item("LotNumber")
    '            '        ElseIf i = dt.Rows.Count - 1 Then
    '            '            lblLotTo.Text = dt.Rows(i).Item("LotNumber")
    '            '        End If
    '            '        If dt1.Rows.Count > 1 Then

    '            '            Using cmd2 = New SqlCommand("dbo.spUpdateLOTRGoodNG", AQIconn)
    '            '                cmd2.CommandType = CommandType.StoredProcedure
    '            '                cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '            '                cmd2.Parameters.AddWithValue("@LotNumber", dt1.Rows(0).Item("LotNumber"))
    '            '                cmd2.Parameters.AddWithValue("@GoodQty", dt1.Rows(0).Item("GoodQty"))
    '            '                cmd2.Parameters.AddWithValue("@GoodNGQty", dt1.Rows(0).Item("NGQty"))
    '            '                Dim da2 = New SqlDataAdapter(cmd2)
    '            '                Dim dt2 = New DataTable
    '            '                da2.Fill(dt2)
    '            '            End Using
    '            '        End If
    '            '    End Using
    '            'Next
    '            'Using cmd3 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
    '            '    cmd3.CommandType = CommandType.StoredProcedure
    '            '    cmd3.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '            '    Dim da3 = New SqlDataAdapter(cmd3)
    '            '    Dim dt3 = New DataTable
    '            '    da3.Fill(dt3)
    '            '    dgvLotTreatment.DataSource = dt3
    '            '    dgvLotTreatment.DataBind()
    '            '    For i = 0 To dt3.Rows.Count - 1
    '            '        If dt3.Rows(i).Item("DiscoveryLot") = 0 Then
    '            '            lblMachineNo.Text = dt3.Rows(i).Item("MachineNo")
    '            '            lblLotNo.Text = dt3.Rows(i).Item("LotNumber")
    '            '            lblProcess.Text = dt3.Rows(i).Item("WProcess")
    '            '        End If
    '            '    Next
    '            'End Using
    '        End Using
    '        Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            If dt.Rows.Count > 0 Then
    '                Session("SavingAQI2") = False
    '                txtBasisOfIdentification.Text = dt.Rows(0).Item("BasisOfID")
    '                If dt.Rows(0).Item("NeceShipOutLots") = "No" Then
    '                    rbNecessity.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("NeceShipOutLots") = "Need" Then
    '                    rbNecessity.SelectedIndex = 1
    '                Else
    '                    rbNecessity.SelectedIndex = -1
    '                End If
    '                txtDateIssued.Text = Format(dt.Rows(0).Item("DateIssued"), "yyyy-MM-dd")
    '                txtIncharge.Text = dt.Rows(0).Item("InCharge")
    '                If dt.Rows(0).Item("LotSlip") = True Then
    '                    cbOtherDocs.Items(0).Selected = True
    '                Else
    '                    cbOtherDocs.Items(0).Selected = False
    '                End If
    '                If dt.Rows(0).Item("WorkRecord") = True Then
    '                    cbOtherDocs.Items(1).Selected = True
    '                Else
    '                    cbOtherDocs.Items(1).Selected = False
    '                End If
    '                If dt.Rows(0).Item("PMRecord") = True Then
    '                    cbOtherDocs.Items(2).Selected = True
    '                Else
    '                    cbOtherDocs.Items(2).Selected = False
    '                End If
    '                If dt.Rows(0).Item("InspectionRecord") = True Then
    '                    cbOtherDocs.Items(3).Selected = True
    '                Else
    '                    cbOtherDocs.Items(3).Selected = False
    '                End If
    '                If dt.Rows(0).Item("DefectAnalysis") = True Then
    '                    cbOtherDocs.Items(4).Selected = True
    '                Else
    '                    cbOtherDocs.Items(4).Selected = False
    '                End If
    '                txtOtherDocs.Text = dt.Rows(0).Item("OtherDocsAttached")

    '                'odtOthers1.value = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & odtOthers1.PostedFile.FileName)
    '                If dt.Rows(0).Item("Reliability") = "OK" Then
    '                    rbReliability.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("Reliability") = "NG" Then
    '                    rbReliability.SelectedIndex = 1
    '                Else
    '                    rbReliability.SelectedIndex = -1
    '                End If
    '                txtReliability.Text = dt.Rows(0).Item("ReliabilityText")
    '                If dt.Rows(0).Item("Sorting") = "OK" Then
    '                    rbSorting.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("Sorting") = "NG" Then
    '                    rbSorting.SelectedIndex = 1
    '                Else
    '                    rbSorting.SelectedIndex = -1
    '                End If
    '                txtN.Text = dt.Rows(0).Item("SortingN")
    '                txtPn.Text = dt.Rows(0).Item("SortingPN")
    '                If dt.Rows(0).Item("IDOfOccCause") = "OK" Then
    '                    rbIdentificationOfOcc.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("IDOfOccCause") = "NG" Then
    '                    rbIdentificationOfOcc.SelectedIndex = 1
    '                Else
    '                    rbIdentificationOfOcc.SelectedIndex = -1
    '                End If
    '                txtIdentificationOfOcc.Text = dt.Rows(0).Item("IDOfOccCauseText")
    '                If dt.Rows(0).Item("LiftBanLabel") = "OK" Then
    '                    rbLifting.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("LiftBanLabel") = "NG" Then
    '                    rbLifting.SelectedIndex = 1
    '                Else
    '                    rbLifting.SelectedIndex = -1
    '                End If
    '                txtLifting.Text = dt.Rows(0).Item("LiftBanLabelText")
    '                If dt.Rows(0).Item("LotJudgement") = "Proceed" Then
    '                    rbLotJud.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("LotJudgement") = "Lot Out" Then
    '                    rbLotJud.SelectedIndex = 1
    '                Else
    '                    rbLotJud.SelectedIndex = -1
    '                End If
    '            Else
    '                Session("SavingAQI2") = True
    '            End If
    '        End Using
    '        Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            If dt.Rows.Count > 0 Then
    '                Session("SavingAQI3") = False
    '                txtOccCause.Text = dt.Rows(0).Item("OccCause")
    '                If dt.Rows(0).Item("OccCauseAnnexDoc") = "None" Then
    '                    rbOccurenceCause.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("OccCauseAnnexDoc") = "Yes" Then
    '                    rbOccurenceCause.SelectedIndex = 1
    '                Else
    '                    rbOccurenceCause.SelectedIndex = -1
    '                End If
    '                txtOccCauseNo1.Text = dt.Rows(0).Item("OccCauseNo1")
    '                txtOccCauseNo2.Text = dt.Rows(0).Item("OccCauseNo2")
    '                txtCounterOccCause.Text = dt.Rows(0).Item("CountOccCause")
    '                If dt.Rows(0).Item("CountOccCauseAnnexDoc") = "With" Then
    '                    rbCounterOccCause.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("CountOccCauseAnnexDoc") = "Without" Then
    '                    rbCounterOccCause.SelectedIndex = 1
    '                Else
    '                    rbCounterOccCause.SelectedIndex = -1
    '                End If
    '                txtOutflowCause.Text = dt.Rows(0).Item("OutCause")
    '                If dt.Rows(0).Item("OutCauseAnnexDoc") = "None" Then
    '                    rbOutflowCause.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("OutCauseAnnexDoc") = "Yes" Then
    '                    rbOutflowCause.SelectedIndex = 1
    '                Else
    '                    rbOutflowCause.SelectedIndex = -1
    '                End If
    '                txtOutFlowNo1.Text = dt.Rows(0).Item("OutCauseNo1")
    '                txtOutFlowNo2.Text = dt.Rows(0).Item("OutCauseNo2")
    '                txtCounterOutflowCause.Text = dt.Rows(0).Item("CountOutCause")
    '                If dt.Rows(0).Item("CountOutCauseAnnexDoc") = "With" Then
    '                    rbCounterOutflowCause.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("CountOutCauseAnnexDoc") = "Without" Then
    '                    rbCounterOutflowCause.SelectedIndex = 1
    '                Else
    '                    rbCounterOutflowCause.SelectedIndex = -1
    '                End If
    '                txtInchargeOccCause.Text = dt.Rows(0).Item("Incharge1")
    '                txtDeadlineOccCause.Text = Format(dt.Rows(0).Item("Deadline1"), "yyyy-MM-dd")
    '                txtInchargeOutFlow.Text = dt.Rows(0).Item("Incharge2")
    '                txtDeadlineOutFlow.Text = Format(dt.Rows(0).Item("Deadline2"), "yyyy-MM-dd")
    '                ddOccCauseMan.Text = dt.Rows(0).Item("OccCauseMan")
    '                ddOccCauseMachine.Text = dt.Rows(0).Item("OccCauseMachine")
    '                ddOccCauseMethod.Text = dt.Rows(0).Item("OccCauseMethod")
    '                ddOccCauseMaterial.Text = dt.Rows(0).Item("OccCauseMaterial")
    '                ddOutCauseMan.Text = dt.Rows(0).Item("OutCauseMan")
    '                ddOutCauseMachine.Text = dt.Rows(0).Item("OutCauseMachine")
    '                ddOutCauseMethod.Text = dt.Rows(0).Item("OutCauseMethod")
    '                ddOutCauseMaterial.Text = dt.Rows(0).Item("OutCauseMaterial")
    '                If dt.Rows(0).Item("EffectConfirmation") = "Need" Then
    '                    rbEffectConfirm.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("EffectConfirmation") = "No Need" Then
    '                    rbEffectConfirm.SelectedIndex = 1
    '                Else
    '                    rbEffectConfirm.SelectedIndex = -1
    '                End If
    '                txtDetails.Text = dt.Rows(0).Item("DetailOfImp")
    '                txtConfResult.Text = dt.Rows(0).Item("ConfirmResult")
    '                txtDateDoneEffect.Text = Format(dt.Rows(0).Item("DateDone"), "yyyy-MM-dd")
    '                txtInchargeEffect.Text = dt.Rows(0).Item("InCharge")
    '                If dt.Rows(0).Item("Judgement") = "Passed" Then
    '                    rbJudgementEffect.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("Judgement") = "Failed" Then
    '                    rbJudgementEffect.SelectedIndex = 1
    '                Else
    '                    rbJudgementEffect.SelectedIndex = -1
    '                End If
    '                If dt.Rows(0).Item("EffCheckLongRun") = "Need" Then
    '                    rbEffectLongRun.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("EffCheckLongRun") = "No Need" Then
    '                    rbEffectLongRun.SelectedIndex = 1
    '                Else
    '                    rbEffectLongRun.SelectedIndex = -1
    '                End If
    '                If dt.Rows(0).Item("Standardization") = "Need" Then
    '                    rbStandard.SelectedIndex = 0
    '                ElseIf dt.Rows(0).Item("Standardization") = "No Need" Then
    '                    rbStandard.SelectedIndex = 1
    '                Else
    '                    rbStandard.SelectedIndex = -1
    '                End If
    '            Else
    '                Session("SavingAQI3") = True
    '            End If
    '        End Using
    '    End If
    '    For i = 0 To dgvLotTreatment.Rows.Count - 1
    '        If dgvLotTreatment.Rows(i).Cells(5).Text = Session("LotNumber") Then
    '            dgvLotTreatment.Rows(i).BackColor = System.Drawing.Color.Yellow
    '            Exit For
    '        End If
    '    Next
    '    'Dim RowCount As Integer
    '    'RowCount = (dgvLotTreatment.Rows.Count - 1) / 2
    '    'dgvLotTreatment.Rows(RowCount).BackColor = System.Drawing.Color.Yellow
    '    If Session("ERole") = "QC" Or Session("ERole") = "ADMINISTRATOR" Or Session("ERole") = "QCM" Then
    '        dgvLotTreatment.Columns(1).Visible = True
    '    Else
    '        dgvLotTreatment.Columns(1).Visible = False
    '    End If
    'End Sub
    Protected Sub dgvLotTreatment_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "Release" Then

            Using cmd = New SqlCommand("dbo.spGetLOTRSingle", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                'LOT RELEASE FUNCTION
                Dim LotNumber As String = dt.Rows(0).Item("LotNumber")
                Using cmd2 = New SqlCommand("dbo.sprAQISystemRAISLotHold", RAISconn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@action", "RELEASE")
                    cmd2.Parameters.AddWithValue("@AssyLotNo", LotNumber)
                    cmd2.Parameters.AddWithValue("@HoldDate", Format(Now, "yyyy-MM-dd HH:mm:ss.fff"))
                    cmd2.Parameters.AddWithValue("@Empname", Session("FirstName") & " " & Session("LastName"))
                    cmd2.Parameters.AddWithValue("@Empno", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@Division", "")
                    cmd2.Parameters.AddWithValue("@Process", Session("ProcType1"))
                    cmd2.Parameters.AddWithValue("@ReleasebyEmpno", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@AccountLevel", Session("ERole"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    'ADD RELEASE BY ON dbo.LOTR
                    Using cmd3 = New SqlCommand("dbo.spUpdateLOTRReleaseBy", AQIconn)
                        cmd3.CommandType = CommandType.StoredProcedure
                        cmd3.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                        cmd3.Parameters.AddWithValue("@ReleaseBy", Session("EmployeeNumber"))
                        cmd3.Parameters.AddWithValue("@LotNumber", LotNumber)
                        Dim da3 = New SqlDataAdapter(cmd3)
                        Dim dt3 = New DataTable
                        da3.Fill(dt3)
                    End Using
                End Using
            End Using
            Response.Redirect("~\LotTreatmentResult.aspx")
        End If

        If e.CommandName = "SelectLot" Then
            Dim lot As String = e.CommandArgument.ToString().Trim()

            lblLotNumber.Text = lot
            Session("SelectedLot") = lot

            ' Prefill: from DataKeys or DB (optional)
            TextBox1.Text = "0"
            TextBox2.Text = "0"
            txtHasuuQty.Text = "0"
            txtNGQty.Text = "0"
            txtRemarks.Text = ""

            ' Enable fields you need AND the Save button
            modalPan.Visible = True
            TextBox1.Enabled = True
            TextBox2.Enabled = True
            rbHasuuSplit.Enabled = True
            rbHasuuRecalled.Enabled = True
            txtHasuuQty.Enabled = True
            txtNGQty.Enabled = True
            txtRemarks.Enabled = True
            btnSave.Enabled = True
        End If
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        ' Decide which lot to save
        Dim lot As String = CStr(Session("SelectedLot"))
        If String.IsNullOrWhiteSpace(lot) Then
            lot = If(lblLotNumber.Text, "").Trim()
        End If
        If String.IsNullOrWhiteSpace(lot) Then Exit Sub

        ' Read Hasuu fields
        Dim hasuuSplit As String = rbHasuuSplit.SelectedValue
        Dim hasuuRecalled As String = rbHasuuRecalled.SelectedValue

        Dim hasuuGood As Integer = 0
        Dim hasuuNg As Integer = 0
        Integer.TryParse(txtHasuuQty.Text, hasuuGood)
        Integer.TryParse(txtNGQty.Text, hasuuNg)

        Dim remarks As String = If(txtRemarks.Text, String.Empty)

        ' Manual Good / NG (EHIS DB PROCESS)
        Dim good As Integer = 0
        Dim ng As Integer = 0
        Integer.TryParse(TextBox1.Text, good)
        Integer.TryParse(TextBox2.Text, ng)

        Dim process As String = CStr(Session("Process"))

        Dim connString As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString

        Using conn As New SqlConnection(connString)
            conn.Open()

            ' UPDATE EHIS (PROCESS-BASED) + SYNC LOTR
            Using cmdGN As New SqlCommand("dbo.spUpdateEHISGoodNG", conn)
                cmdGN.CommandType = CommandType.StoredProcedure
                cmdGN.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                cmdGN.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = lot
                cmdGN.Parameters.Add("@Process", SqlDbType.VarChar, 20).Value = process
                cmdGN.Parameters.Add("@GoodQty", SqlDbType.Int).Value = good
                cmdGN.Parameters.Add("@NGQty", SqlDbType.Int).Value = ng
                cmdGN.ExecuteNonQuery()
            End Using

            ' Save Hasuu-related fields (LOTR)
            Using cmd As New SqlCommand("dbo.spUpdateLOTRData", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
                cmd.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = lot
                cmd.Parameters.Add("@HasuuSplit", SqlDbType.VarChar, 10).Value = hasuuSplit
                cmd.Parameters.Add("@HasuuRecalled", SqlDbType.VarChar, 10).Value = hasuuRecalled
                cmd.Parameters.Add("@HasuuGoodQty", SqlDbType.Int).Value = hasuuGood
                cmd.Parameters.Add("@HasuuGoodNGQty", SqlDbType.Int).Value = hasuuNg
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 400).Value = remarks
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' Redirect after save (no double-submit)
        Response.Redirect("~/LotTreatmentResult.aspx", False)
        Context.ApplicationInstance.CompleteRequest()

    End Sub


    'Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '    ' Decide which lot to save (from Session or the label)
    '    Dim lot As String = CStr(Session("SelectedLot"))
    '    If String.IsNullOrWhiteSpace(lot) Then lot = (If(lblLotNumber.Text, "")).Trim()
    '    If String.IsNullOrWhiteSpace(lot) Then
    '        ' Optionally show a message: please select a lot first
    '        Exit Sub
    '    End If

    '    ' Read values from the panel controls
    '    Dim hasuuSplit As String = rbHasuuSplit.SelectedValue ' use SelectedValue, not Text
    '    Dim hasuuRecalled As String = rbHasuuRecalled.SelectedValue
    '    Dim hasuuGood As Integer, hasuuNg As Integer
    '    Integer.TryParse(txtHasuuQty.Text, hasuuGood)
    '    Integer.TryParse(txtNGQty.Text, hasuuNg)
    '    Dim remarks As String = txtRemarks.Text

    '    Dim connString As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
    '    Using conn As New SqlConnection(connString)
    '        conn.Open()

    '        'If you Then also want To save manual Good/NG from TextBox1/2, Do it first
    '        Dim good As Integer, ng As Integer
    '            Integer.TryParse(TextBox1.Text, good)
    '            Integer.TryParse(TextBox2.Text, ng)
    '        Using cmdGN As New SqlCommand("dbo.spUpdateEHISGoodNG", conn)
    '            cmdGN.CommandType = CommandType.StoredProcedure
    '            cmdGN.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
    '            cmdGN.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = lot
    '            cmdGN.Parameters.Add("@GoodQty", SqlDbType.Int).Value = good
    '            cmdGN.Parameters.Add("@NGQty", SqlDbType.Int).Value = ng   ' or @NGQty if your SP expects that name
    '            cmdGN.ExecuteNonQuery()
    '        End Using

    '        ' Save Hasuu-related fields
    '        Using cmd As New SqlCommand("dbo.spUpdateLOTRData", conn)
    '                cmd.CommandType = CommandType.StoredProcedure
    '                cmd.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = CInt(Session("AQI1ID"))
    '                cmd.Parameters.Add("@LotNumber", SqlDbType.VarChar, 50).Value = lot
    '                cmd.Parameters.Add("@HasuuSplit", SqlDbType.VarChar, 10).Value = hasuuSplit
    '                cmd.Parameters.Add("@HasuuRecalled", SqlDbType.VarChar, 10).Value = hasuuRecalled
    '                cmd.Parameters.Add("@HasuuGoodQty", SqlDbType.Int).Value = hasuuGood
    '                cmd.Parameters.Add("@HasuuGoodNGQty", SqlDbType.Int).Value = hasuuNg
    '                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 400).Value = If(remarks, String.Empty)
    '                cmd.ExecuteNonQuery()
    '            End Using
    '    End Using

    '    ' Rebind or navigate
    '    Response.Redirect("~/LotTreatmentResult.aspx", False) ' False to avoid ThreadAbortException
    '    Context.ApplicationInstance.CompleteRequest()
    'End Sub
    'Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '    Using cmd = New SqlCommand("dbo.spUpdateLOTRData", AQIconn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '        cmd.Parameters.AddWithValue("@LotNumber", lblLotNumber.Text)
    '        cmd.Parameters.AddWithValue("@HasuuSplit", rbHasuuSplit.Text)
    '        cmd.Parameters.AddWithValue("@HasuuRecalled", rbHasuuRecalled.Text)
    '        cmd.Parameters.AddWithValue("@HasuuGoodQty", txtHasuuQty.Text)
    '        cmd.Parameters.AddWithValue("@HasuuGoodNGQty", txtNGQty.Text)
    '        cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text)
    '        Dim da = New SqlDataAdapter(cmd)
    '        Dim dt = New DataTable
    '        da.Fill(dt)
    '        Response.Redirect("~\LotTreatmentResult.aspx")
    '    End Using
    'End Sub
    Protected Sub dgvLotTreatment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles dgvLotTreatment.SelectedIndexChanged
        'Lot Number
        lblLotNumber.Text = dgvLotTreatment.SelectedDataKey(0)
        'Hasuu Split
        If dgvLotTreatment.SelectedDataKey(1) = "Yes" Then
            rbHasuuSplit.SelectedIndex = 1
        ElseIf dgvLotTreatment.SelectedDataKey(1) = "No" Then
            rbHasuuSplit.SelectedIndex = 0
        Else
            rbHasuuSplit.SelectedIndex = -1
        End If
        'Hasuu Recalled
        If dgvLotTreatment.SelectedDataKey(2) = "Not Done" Then
            rbHasuuRecalled.SelectedIndex = 1
        ElseIf dgvLotTreatment.SelectedDataKey(2) = "Done" Then
            rbHasuuRecalled.SelectedIndex = 0
        Else
            rbHasuuRecalled.SelectedIndex = -1
        End If
        'Hasuu Qty
        txtHasuuQty.Text = dgvLotTreatment.SelectedDataKey(3)
        'NG Qty
        txtNGQty.Text = dgvLotTreatment.SelectedDataKey(4)
        'Remarks
        txtRemarks.Text = dgvLotTreatment.SelectedDataKey(5)
        'Enable Objects
        btnSave.Enabled = True
        rbHasuuRecalled.Enabled = True
        rbHasuuSplit.Enabled = True
        txtHasuuQty.Enabled = True
        txtNGQty.Enabled = True
        txtRemarks.Enabled = True
        ModalPopupExtender1.Show()
    End Sub
    'Protected Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click


    '    AQIconn.Open()

    '    Using cmd1 = New SqlCommand("select * from AQI2 where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)
    '        Dim da1 = New SqlDataAdapter(cmd1)
    '        Dim dt1 = New DataTable
    '        da1.Fill(dt1)

    '        If dt1.Rows.Count > 0 Then
    '            ''>>>>>>>>>>UPDATE

    '            odtothers1name = Path.GetFileName(odtOthers1.PostedFile.FileName)
    '            odtothers1extension = Path.GetExtension(odtOthers1.PostedFile.FileName)
    '            odtothers1path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others1 - " & Session("ControlNo") & odtothers1extension

    '            odtothers2name = Path.GetFileName(odtOthers2.PostedFile.FileName)
    '            odtothers2extension = Path.GetExtension(odtOthers2.PostedFile.FileName)
    '            odtothers2path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others2 - " & Session("ControlNo") & odtothers2extension

    '            odtothers3name = Path.GetFileName(odtOthers3.PostedFile.FileName)
    '            odtothers3extension = Path.GetExtension(odtOthers3.PostedFile.FileName)
    '            odtothers3path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others3 - " & Session("ControlNo") & odtothers3extension

    '            odtothers4name = Path.GetFileName(odtOthers4.PostedFile.FileName)
    '            odtothers4extension = Path.GetExtension(odtOthers4.PostedFile.FileName)
    '            odtothers4path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others4 - " & Session("ControlNo") & odtothers4extension

    '            odtothers5name = Path.GetFileName(odtOthers5.PostedFile.FileName)
    '            odtothers5extension = Path.GetExtension(odtOthers5.PostedFile.FileName)
    '            odtothers5path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others5 - " & Session("ControlNo") & odtothers5extension

    '            fuRDAname = Path.GetFileName(fuRDA.PostedFile.FileName)
    '            fuRDAextension = Path.GetExtension(fuRDA.PostedFile.FileName)
    '            fuRDApath = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "RDA - " & Session("ControlNo") & fuRDAextension

    '            fuReliabilityname = Path.GetFileName(fuReliability.PostedFile.FileName)
    '            fuReliabilityextension = Path.GetExtension(fuReliability.PostedFile.FileName)
    '            fuReliabilitypath = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Reliability - " & Session("ControlNo") & fuReliabilityextension


    '            If odtOthers1.HasFile = False Then
    '                odtothers1path = dt1.Rows(0).Item("Others1Doc")
    '            End If
    '            If odtOthers2.HasFile = False Then
    '                odtothers2path = dt1.Rows(0).Item("Others2Doc")
    '            End If
    '            If odtOthers3.HasFile = False Then
    '                odtothers3path = dt1.Rows(0).Item("Others3Doc")
    '            End If
    '            If odtOthers4.HasFile = False Then
    '                odtothers4path = dt1.Rows(0).Item("Others4Doc")
    '            End If
    '            If odtOthers5.HasFile = False Then
    '                odtothers5path = dt1.Rows(0).Item("Others5Doc")
    '            End If


    '            If fuRDA.HasFile = False Then
    '                fuRDApath = dt1.Rows(0).Item("RecordingDocumentAttached")
    '            End If
    '            If fuReliability.HasFile = False Then
    '                fuReliabilitypath = dt1.Rows(0).Item("ReliabilityDucumentAttached")
    '            End If


    '            AQIconn.Open()
    '            Dim com As New SqlCommand("update AQI2 set          
    '                DateUpdated = '" & Now & "',
    '                AffLotsFrom= '" & lblLotFrom.Text & "',
    '                AffLotsTo= '" & lblLotTo.Text & "',
    '                BasisOfID= '" & txtBasisOfIdentification.Text & "',
    '                NeceShipOutLots= '" & rbNecessity.Text & "',
    '                DateIssued= '" & txtDateIssued.Text & "',
    '                InCharge= '" & txtIncharge.Text & "',
    '                LotSlip= '" & cbOtherDocs.Items(0).Selected & "',
    '                WorkRecord= '" & cbOtherDocs.Items(1).Selected & "',
    '                PMRecord= '" & cbOtherDocs.Items(2).Selected & "',
    '                InspectionRecord= '" & cbOtherDocs.Items(3).Selected & "',
    '                DefectAnalysis= '" & cbOtherDocs.Items(4).Selected & "',
    '                OtherDocsAttached= '" & txtOtherDocs.Text & "',
    '                TreatmentInCharge= '" & Session("EmployeeNumber") & "',
    '                TreatmentInChargeTime= '" & Format(Date.Now, "yyyy-MM-dd HH:mm:ss") & "',
    '                Reliability= '" & rbReliability.Text & "',
    '                ReliabilityText= '" & txtReliability.Text & "',
    '                Sorting= '" & rbSorting.Text & "',
    '                SortingN= '" & txtN.Text & "',
    '                SortingPN= '" & txtPn.Text & "',
    '                IDOfOccCause= '" & rbIdentificationOfOcc.Text & "',
    '                IDOfOccCauseText= '" & txtIdentificationOfOcc.Text & "',
    '                LiftBanLabel= '" & rbLifting.Text & "',
    '                LiftBanLabelText= '" & txtLifting.Text & "',
    '                LotJudgement= '" & rbLotJud.Text & "',
    '                Others1Doc= '" & odtothers1path & "',
    '                Others2Doc= '" & odtothers2path & "',
    '                Others3Doc= '" & odtothers3path & "',
    '                Others4Doc= '" & odtothers4path & "',
    '                Others5Doc= '" & odtothers5path & "',
    '                RecordingDocumentAttached= '" & fuRDApath & "',
    '                ReliabilityDucumentAttached= '" & fuReliabilitypath & "' where AQI1ID= '" & Session("AQI1ID") & "' ", AQIconn)

    '            com.ExecuteNonQuery()
    '            AQIconn.Close()




    '            If odtOthers1.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers1.FileName)
    '                odtOthers1.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others1 - " & Session("ControlNo") & FileType)
    '            End If

    '            If odtOthers2.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers2.FileName)
    '                odtOthers2.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others2 - " & Session("ControlNo") & FileType)
    '            End If

    '            If odtOthers3.HasFile = True Then

    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers3.FileName)
    '                odtOthers3.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others3 - " & Session("ControlNo") & FileType)
    '            End If
    '            If odtOthers4.HasFile = True Then

    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers4.FileName)
    '                odtOthers4.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others4 - " & Session("ControlNo") & FileType)
    '            End If
    '            If odtOthers5.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers5.FileName)
    '                odtOthers5.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others5 - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuRDA.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuRDA.FileName)
    '                fuRDA.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "RDA - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuReliability.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuReliability.FileName)
    '                fuReliability.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Reliability - " & Session("ControlNo") & FileType)
    '            End If

    '            Response.Redirect("~\LotTreatmentResult.aspx")



    '        Else



    '            ''<>>>>>>>>>>>>INSERT
    '            odtothers1name = Path.GetFileName(odtOthers1.PostedFile.FileName)
    '            odtothers1extension = Path.GetExtension(odtOthers1.PostedFile.FileName)
    '            odtothers1path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others1 - " & Session("ControlNo") & odtothers1extension

    '            odtothers2name = Path.GetFileName(odtOthers2.PostedFile.FileName)
    '            odtothers2extension = Path.GetExtension(odtOthers2.PostedFile.FileName)
    '            odtothers2path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others2 - " & Session("ControlNo") & odtothers2extension

    '            odtothers3name = Path.GetFileName(odtOthers3.PostedFile.FileName)
    '            odtothers3extension = Path.GetExtension(odtOthers3.PostedFile.FileName)
    '            odtothers3path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others3 - " & Session("ControlNo") & odtothers3extension

    '            odtothers4name = Path.GetFileName(odtOthers4.PostedFile.FileName)
    '            odtothers4extension = Path.GetExtension(odtOthers4.PostedFile.FileName)
    '            odtothers4path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others4 - " & Session("ControlNo") & odtothers4extension

    '            odtothers5name = Path.GetFileName(odtOthers5.PostedFile.FileName)
    '            odtothers5extension = Path.GetExtension(odtOthers5.PostedFile.FileName)
    '            odtothers5path = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others5 - " & Session("ControlNo") & odtothers5extension

    '            fuRDAname = Path.GetFileName(fuRDA.PostedFile.FileName)
    '            fuRDAextension = Path.GetExtension(fuRDA.PostedFile.FileName)
    '            fuRDApath = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "RDA - " & Session("ControlNo") & fuRDAextension

    '            fuReliabilityname = Path.GetFileName(fuReliability.PostedFile.FileName)
    '            fuReliabilityextension = Path.GetExtension(fuReliability.PostedFile.FileName)
    '            fuReliabilitypath = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Reliability - " & Session("ControlNo") & fuReliabilityextension

    '            AQIconn.Open()

    '            Dim com As New SqlCommand("insert into AQI2 values (
    '                '" & Session("FirstName") & " " & Session("LastName") & "',
    '                '" & Now & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & Session("AQI1ID") & "',
    '                '" & lblLotFrom.Text & "',
    '                '" & lblLotTo.Text & "',
    '                '" & txtBasisOfIdentification.Text & "',
    '                '" & rbNecessity.Text & "',
    '                '" & "" & "',
    '                '" & txtDateIssued.Text & "',
    '                '" & txtIncharge.Text & "',
    '                '" & cbOtherDocs.Items(0).Selected & "',
    '                '" & cbOtherDocs.Items(1).Selected & "',
    '                '" & cbOtherDocs.Items(2).Selected & "',
    '                '" & cbOtherDocs.Items(3).Selected & "',
    '                '" & cbOtherDocs.Items(4).Selected & "',
    '                '" & txtOtherDocs.Text & "',
    '                '" & Session("EmployeeNumber") & "',
    '                '" & Format(Date.Now, "yyyy-MM-dd HH:mm:ss") & "',
    '                '" & rbReliability.Text & "',
    '                '" & txtReliability.Text & "',
    '                '" & rbSorting.Text & "',
    '                '" & txtN.Text & "',
    '                '" & txtPn.Text & "',
    '                '" & rbIdentificationOfOcc.Text & "',
    '                '" & txtIdentificationOfOcc.Text & "',
    '                '" & rbLifting.Text & "',
    '                '" & txtLifting.Text & "',
    '                '" & rbLotJud.Text & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & odtothers1path & "',
    '                '" & odtothers2path & "',
    '                '" & odtothers3path & "',
    '                '" & odtothers4path & "',
    '                '" & odtothers5path & "',
    '                '" & fuRDApath & "',
    '                '" & fuReliabilitypath & "') ", AQIconn)

    '            com.ExecuteNonQuery()
    '            AQIconn.Close()



    '            If odtOthers1.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers1.FileName)
    '                odtOthers1.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others1 - " & Session("ControlNo") & FileType)
    '            End If

    '            If odtOthers2.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers2.FileName)
    '                odtOthers2.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others2 - " & Session("ControlNo") & FileType)
    '            End If

    '            If odtOthers3.HasFile = True Then

    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers3.FileName)
    '                odtOthers3.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others3 - " & Session("ControlNo") & FileType)
    '            End If
    '            If odtOthers4.HasFile = True Then

    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers4.FileName)
    '                odtOthers4.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others4 - " & Session("ControlNo") & FileType)
    '            End If
    '            If odtOthers5.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(odtOthers5.FileName)
    '                odtOthers5.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others5 - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuRDA.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuRDA.FileName)
    '                fuRDA.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "RDA - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuReliability.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuReliability.FileName)
    '                fuReliability.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Reliability - " & Session("ControlNo") & FileType)
    '            End If

    '            Response.Redirect("~\LotTreatmentResult.aspx")
    '        End If
    '    End Using
    'End Sub

    Protected Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click
        Dim aqiConnStr As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString

        ' Build target paths based on posted files (extensions may be empty if no file selected)
        Dim controlNo As String = If(Session("ControlNo") IsNot Nothing, Convert.ToString(Session("ControlNo")), String.Empty)
        Dim basePath As String = Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/")

        Dim odtothers1path As String = basePath & "Others1 - " & controlNo & If(odtOthers1.HasFile, Path.GetExtension(odtOthers1.PostedFile.FileName), String.Empty)
        Dim odtothers2path As String = basePath & "Others2 - " & controlNo & If(odtOthers2.HasFile, Path.GetExtension(odtOthers2.PostedFile.FileName), String.Empty)
        Dim odtothers3path As String = basePath & "Others3 - " & controlNo & If(odtOthers3.HasFile, Path.GetExtension(odtOthers3.PostedFile.FileName), String.Empty)
        Dim odtothers4path As String = basePath & "Others4 - " & controlNo & If(odtOthers4.HasFile, Path.GetExtension(odtOthers4.PostedFile.FileName), String.Empty)
        Dim odtothers5path As String = basePath & "Others5 - " & controlNo & If(odtOthers5.HasFile, Path.GetExtension(odtOthers5.PostedFile.FileName), String.Empty)
        Dim fuRDApath As String = basePath & "RDA - " & controlNo & If(fuRDA.HasFile, Path.GetExtension(fuRDA.PostedFile.FileName), String.Empty)
        Dim fuReliabilitypath As String = basePath & "Reliability - " & controlNo & If(fuReliability.HasFile, Path.GetExtension(fuReliability.PostedFile.FileName), String.Empty)

        Using AQIconn As New SqlConnection(aqiConnStr)
            AQIconn.Open()

            ' Get existing row if any
            Dim dtExisting As New DataTable()
            Using cmdCheck As New SqlCommand("SELECT * FROM AQI2 WHERE AQI1ID = @AQI1ID", AQIconn)
                cmdCheck.Parameters.AddWithValue("@AQI1ID", Convert.ToString(Session("AQI1ID")))
                Using da As New SqlDataAdapter(cmdCheck)
                    da.Fill(dtExisting)
                End Using
            End Using

            ' If updating and no new files were uploaded, keep existing path
            If dtExisting.Rows.Count > 0 Then
                If Not odtOthers1.HasFile Then odtothers1path = If(IsDBNull(dtExisting.Rows(0).Item("Others1Doc")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("Others1Doc")))
                If Not odtOthers2.HasFile Then odtothers2path = If(IsDBNull(dtExisting.Rows(0).Item("Others2Doc")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("Others2Doc")))
                If Not odtOthers3.HasFile Then odtothers3path = If(IsDBNull(dtExisting.Rows(0).Item("Others3Doc")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("Others3Doc")))
                If Not odtOthers4.HasFile Then odtothers4path = If(IsDBNull(dtExisting.Rows(0).Item("Others4Doc")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("Others4Doc")))
                If Not odtOthers5.HasFile Then odtothers5path = If(IsDBNull(dtExisting.Rows(0).Item("Others5Doc")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("Others5Doc")))
                If Not fuRDA.HasFile Then fuRDApath = If(IsDBNull(dtExisting.Rows(0).Item("RecordingDocumentAttached")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("RecordingDocumentAttached")))
                If Not fuReliability.HasFile Then fuReliabilitypath = If(IsDBNull(dtExisting.Rows(0).Item("ReliabilityDucumentAttached")), String.Empty, Convert.ToString(dtExisting.Rows(0).Item("ReliabilityDucumentAttached")))
            End If

            ' Build a dictionary of columnName -> value that we will insert/update
            Dim values As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
                {"AddedBy", (Convert.ToString(Session("FirstName")) & " " & Convert.ToString(Session("LastName"))).Trim()},
                {"DateAdded", DateTime.Now},
                {"DateUpdated", DateTime.Now},
                {"AQI1ID", Convert.ToString(Session("AQI1ID"))},
                {"AffLotsFrom", lblLotFrom.Text},
                {"AffLotsTo", lblLotTo.Text},
                {"BasisOfID", txtBasisOfIdentification.Text},
                {"NeceShipOutLots", rbNecessity.Text},
                {"DateIssued", txtDateIssued.Text},
                {"InCharge", txtIncharge.Text},
                {"LotSlip", cbOtherDocs.Items(0).Selected},
                {"WorkRecord", cbOtherDocs.Items(1).Selected},
                {"PMRecord", cbOtherDocs.Items(2).Selected},
                {"InspectionRecord", cbOtherDocs.Items(3).Selected},
                {"DefectAnalysis", cbOtherDocs.Items(4).Selected},
                {"OtherDocsAttached", txtOtherDocs.Text},
                {"TreatmentInCharge", Convert.ToString(Session("EmployeeNumber"))},
                {"TreatmentInChargeTime", DateTime.Now},
                {"Reliability", rbReliability.Text},
                {"ReliabilityText", txtReliability.Text},
                {"Sorting", rbSorting.Text},
                {"SortingN", txtN.Text},
                {"SortingPN", txtPn.Text},
                {"IDOfOccCause", rbIdentificationOfOcc.Text},
                {"IDOfOccCauseText", txtIdentificationOfOcc.Text},
                {"LiftBanLabel", rbLifting.Text},
                {"LiftBanLabelText", txtLifting.Text},
                {"LotJudgement", rbLotJud.Text},
                {"Others1Doc", odtothers1path},
                {"Others2Doc", odtothers2path},
                {"Others3Doc", odtothers3path},
                {"Others4Doc", odtothers4path},
                {"Others5Doc", odtothers5path},
                {"RecordingDocumentAttached", fuRDApath},
                {"ReliabilityDucumentAttached", fuReliabilitypath}
            }

            ' Get column max lengths for AQI2
            Dim colMax As Dictionary(Of String, Integer?) = GetColumnMaxLengths(AQIconn, "AQI2")

            ' Validate and trim values that are too long
            Dim trimmedColumns As List(Of String) = ValidateAndTrimValues(values, colMax)
            If trimmedColumns.Count > 0 Then
                Trace.Warn("Trimmed columns due to max length: " & String.Join(", ", trimmedColumns.ToArray()))
            End If

            ' Now perform either UPDATE (if exists) or INSERT (if not)
            If dtExisting.Rows.Count > 0 Then
                ' UPDATE
                Dim setClauses As New List(Of String)
                For Each kvp In values
                    If StringComparer.OrdinalIgnoreCase.Equals(kvp.Key, "AQI1ID") Then
                        Continue For
                    End If
                    setClauses.Add("[" & kvp.Key & "] = @" & kvp.Key)
                Next

                Dim sqlUpdate As String = "UPDATE AQI2 SET " & String.Join(", ", setClauses) & " WHERE AQI1ID = @AQI1ID"
                Using cmdUpd As New SqlCommand(sqlUpdate, AQIconn)
                    For Each kvp In values
                        cmdUpd.Parameters.AddWithValue("@" & kvp.Key, If(kvp.Value Is Nothing, DBNull.Value, kvp.Value))
                    Next
                    cmdUpd.ExecuteNonQuery()
                End Using
            Else
                ' INSERT
                Dim cols As New List(Of String)
                Dim params As New List(Of String)
                For Each kvp In values
                    cols.Add("[" & kvp.Key & "]")
                    params.Add("@" & kvp.Key)
                Next

                Dim sqlInsert As String = "INSERT INTO AQI2 (" & String.Join(", ", cols) & ") VALUES (" & String.Join(", ", params) & ")"
                Using cmdIns As New SqlCommand(sqlInsert, AQIconn)
                    For Each kvp In values
                        cmdIns.Parameters.AddWithValue("@" & kvp.Key, If(kvp.Value Is Nothing, DBNull.Value, kvp.Value))
                    Next
                    cmdIns.ExecuteNonQuery()
                End Using
            End If
        End Using

        ' Save uploaded files (after DB operations)
        Try
            If odtOthers1.HasFile Then odtOthers1.PostedFile.SaveAs(basePath & "Others1 - " & controlNo & Path.GetExtension(odtOthers1.FileName))
            If odtOthers2.HasFile Then odtOthers2.PostedFile.SaveAs(basePath & "Others2 - " & controlNo & Path.GetExtension(odtOthers2.FileName))
            If odtOthers3.HasFile Then odtOthers3.PostedFile.SaveAs(basePath & "Others3 - " & controlNo & Path.GetExtension(odtOthers3.FileName))
            If odtOthers4.HasFile Then odtOthers4.PostedFile.SaveAs(basePath & "Others4 - " & controlNo & Path.GetExtension(odtOthers4.FileName))
            If odtOthers5.HasFile Then odtOthers5.PostedFile.SaveAs(basePath & "Others5 - " & controlNo & Path.GetExtension(odtOthers5.FileName))
            If fuRDA.HasFile Then fuRDA.PostedFile.SaveAs(basePath & "RDA - " & controlNo & Path.GetExtension(fuRDA.FileName))
            If fuReliability.HasFile Then fuReliability.PostedFile.SaveAs(basePath & "Reliability - " & controlNo & Path.GetExtension(fuReliability.FileName))
        Catch ex As Exception
            Trace.Warn("File save error: " & ex.Message)
        End Try

        Response.Redirect("~\LotTreatmentResult.aspx")
    End Sub

    ' --- Helpers ---

    Private Function GetColumnMaxLengths(conn As SqlConnection, tableName As String) As Dictionary(Of String, Integer?)
        Dim dict As New Dictionary(Of String, Integer?)(StringComparer.OrdinalIgnoreCase)
        Dim sql As String = "SELECT COLUMN_NAME, CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TableName"
        Using cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TableName", tableName)
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    Dim colName As String = Convert.ToString(rdr("COLUMN_NAME"))
                    Dim maxLen As Integer? = Nothing
                    If Not IsDBNull(rdr("CHARACTER_MAXIMUM_LENGTH")) Then
                        maxLen = Convert.ToInt32(rdr("CHARACTER_MAXIMUM_LENGTH"))
                    End If
                    dict(colName) = maxLen
                End While
            End Using
        End Using
        Return dict
    End Function

    Private Function ValidateAndTrimValues(values As Dictionary(Of String, Object), colMax As Dictionary(Of String, Integer?)) As List(Of String)
        Dim trimmed As New List(Of String)
        For Each key In values.Keys.ToList()
            Dim val As Object = values(key)
            If val Is Nothing OrElse TypeOf val Is DBNull Then Continue For
            If TypeOf val Is String Then
                Dim s As String = Convert.ToString(val)
                If colMax.ContainsKey(key) Then
                    Dim maxLenNullable As Integer? = colMax(key)
                    If maxLenNullable.HasValue AndAlso maxLenNullable.Value > 0 Then
                        Dim maxLen As Integer = maxLenNullable.Value
                        If s.Length > maxLen Then
                            values(key) = s.Substring(0, maxLen)
                            trimmed.Add(key)
                        End If
                    End If
                End If
            End If
        Next
        Return trimmed
    End Function
    Protected Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        ModalPopupExtender1.Hide()
        Response.Redirect("~\LotTreatmentResult.aspx")
    End Sub
    Protected Sub btnCancelLTR_Click(sender As Object, e As EventArgs) Handles btnCancelLTR.Click
        ModalPopupExtender2.Hide()
        Response.Redirect("~\LotTreatmentResult.aspx")
    End Sub

    Private Sub LoadLTData()

        Using cmd As New SqlCommand("SELECT * FROM AQI2 WHERE AQI1ID=@AQI1ID", AQIconn)

            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            If dt.Rows.Count > 0 Then
                'txtIssue.Text = dt.Rows(0)("Issue").ToString()
                txtIncharge.Text = dt.Rows(0)("InCharge").ToString()
                'txtLotSlip.Text = dt.Rows(0)("LotSlip").ToString()
                ' 👉 bind ALL fields you want to retain
            End If

        End Using

    End Sub

    Protected Sub btnLTR_Click(sender As Object, e As EventArgs) Handles btnLTR.Click

        Dim role As String = Session("ERole").ToString()


        If role = "PM" Or role = "PMS" Or role = "PMD" Then
            MessageBox(role & " can only access Lot Treatment")
            Exit Sub
        End If


        If role = "QC" Or role = "QCM" Then
            tblSorting.Visible = True
        Else
            tblSorting.Visible = False
        End If

        ' Existing logic
        Using cmd = New SqlCommand("dbo.spCheckLTForSign", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            If dt.Rows.Count > 0 Then
                If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is already done : For signatory')", True)
                    Exit Sub
                End If
            End If
        End Using

        LoadLTData()
        ModalPopupExtender2.Show()

    End Sub
    'Protected Sub btn4mAnalysis_Click(sender As Object, e As EventArgs) Handles btn4mAnalysis.Click
    '    ''added by vincent dec 27 2022


    '    AQIconn.Open()
    '    Using com1 As New SqlCommand("select ControlNumber from AQI1 where ID='" & Session("AQI1ID") & "'", AQIconn)
    '        Dim ds = New SqlDataAdapter(com1)
    '        Dim dt1 = New DataTable

    '        ds.Fill(dt1)

    '        com1.ExecuteNonQuery()
    '        If dt1.Rows.Count > 0 Then

    '            controlnumber = dt1.Rows(0).Item("ControlNumber")

    '            Using com2 As New SqlCommand("select   OccCause, CountOccCause, OutCause, CountOutCause from AQI3 where AQI1ID='" & Session("AQI1ID") & "'", AQIconn)
    '                Dim ds2 = New SqlDataAdapter(com2)
    '                Dim dt2 = New DataTable

    '                ds2.Fill(dt2)

    '                com2.ExecuteNonQuery()
    '                If dt2.Rows.Count <= 0 Then
    '                    txtOccCause.Text = ""
    '                    txtCounterOccCause.Text = ""
    '                    txtOutflowCause.Text = ""
    '                    txtCounterOutflowCause.Text = ""
    '                Else
    '                    txtOccCause.Text = dt2.Rows(0).Item("OccCause")
    '                    txtCounterOccCause.Text = dt2.Rows(0).Item("CountOccCause")
    '                    txtOutflowCause.Text = dt2.Rows(0).Item("OutCause")
    '                    txtCounterOutflowCause.Text = dt2.Rows(0).Item("CountOutCause")
    '                End If

    '                '' MessageBox(dt2.Rows(0).Item("CountOutCause"))
    '            End Using

    '        End If

    '        Dim leng As Integer = controlnumber.Length

    '        If leng = 7 Then
    '            processCN = controlnumber.Substring(0, 2)    ' getting control number to search cause description ex.( WB, INSP, EDS)
    '            'Response.Write(Left(controlnumber, 2))
    '        ElseIf leng = 8 Then
    '            processCN = controlnumber.Substring(0, 3)
    '            'Response.Write(Left(controlnumber, 3))
    '        ElseIf leng = 9 Then
    '            processCN = controlnumber.Substring(0, 4)
    '            'Response.Write(Left(controlnumber, 3))

    '        End If

    '        'MessageBox(processCN)
    '        ''processCN <------------ will get the current process CONTROL NUMBER


    '        'Using com As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' order by Cause_Description asc", AQIconn)
    '        '    Dim sd As New SqlDataAdapter(com)
    '        '    Dim dt As New DataTable
    '        '    sd.Fill(dt)

    '        '    com.ExecuteNonQuery()

    '        '    txtOccCause.DataSource = dt
    '        '    txtOccCause.DataTextField = "Cause_Description"
    '        '    txtOccCause.DataBind()

    '        '    txtCounterOccCause.DataSource = dt
    '        '    txtCounterOccCause.DataTextField = "Cause_Description"
    '        '    txtCounterOccCause.DataBind()

    '        '    txtOutflowCause.DataSource = dt
    '        '    txtOutflowCause.DataTextField = "Cause_Description"
    '        '    txtOutflowCause.DataBind()

    '        '    txtCounterOutflowCause.DataSource = dt
    '        '    txtCounterOutflowCause.DataTextField = "Cause_Description"
    '        '    txtCounterOutflowCause.DataBind()

    '        'End Using


    '        'txtOccCause.Items.Insert(0, New ListItem(""))
    '        'txtCounterOccCause.Items.Insert(0, New ListItem(""))
    '        'txtOutflowCause.Items.Insert(0, New ListItem(""))
    '        'txtCounterOutflowCause.Items.Insert(0, New ListItem(""))
    '        Using com As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' ORDER BY Cause_Description ASC", AQIconn)
    '            Dim sd As New SqlDataAdapter(com)
    '            Dim dt As New DataTable
    '            sd.Fill(dt)

    '            ' Bind data to dropdowns
    '            txtOccCause.DataSource = dt
    '            txtOccCause.DataTextField = "Cause_Description"
    '            txtOccCause.DataValueField = "Cause_Description"
    '            txtOccCause.DataBind()

    '            txtCounterOccCause.DataSource = dt
    '            txtCounterOccCause.DataTextField = "Cause_Description"
    '            txtCounterOccCause.DataBind()

    '            txtOutflowCause.DataSource = dt
    '            txtOutflowCause.DataTextField = "Cause_Description"
    '            txtOutflowCause.DataBind()

    '            txtCounterOutflowCause.DataSource = dt
    '            txtCounterOutflowCause.DataTextField = "Cause_Description"
    '            txtCounterOutflowCause.DataBind()

    '            ' Add default item to each dropdown
    '            txtOccCause.Items.Insert(0, New ListItem("-- Select Cause --", ""))
    '            txtCounterOccCause.Items.Insert(0, New ListItem("-- Select Cause --", ""))
    '            txtOutflowCause.Items.Insert(0, New ListItem("-- Select Cause --", ""))
    '            txtCounterOutflowCause.Items.Insert(0, New ListItem("-- Select Cause --", ""))

    '            ' Example: Set SelectedValue safely

    '            Dim selectedValue As String = "SomeCause".Trim().ToLower()

    '            Dim item = txtOccCause.Items.Cast(Of ListItem)().FirstOrDefault(Function(i) i.Value.Trim().ToLower() = selectedValue)

    '            If item IsNot Nothing Then
    '                txtOccCause.SelectedValue = item.Value
    '            Else
    '                txtOccCause.SelectedIndex = 0
    '            End If

    '        End Using
    '    End Using
    '    AQIconn.Close()

    '    Using cmd = New SqlCommand("dbo.spCheck4MForSign", AQIconn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '        Dim da = New SqlDataAdapter(cmd)
    '        Dim dt = New DataTable
    '        da.Fill(dt)
    '        If dt.Rows.Count > 0 Then

    '            If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M is already done : For signatory')", True)
    '                Exit Sub
    '            End If
    '        End If
    '    End Using
    '    ModalPopupExtender3.Show()
    'End Sub


    'added by 13486

    Protected Sub btn4mAnalysis_Click(sender As Object, e As EventArgs) Handles btn4mAnalysis.Click

        Dim controlnumber As String = ""
        Dim processCN As String = ""

        AQIconn.Open()

        ' ✅ Get ControlNumber
        Using com1 As New SqlCommand("SELECT ControlNumber FROM AQI1 WHERE ID = @ID", AQIconn)

            com1.Parameters.Add("@ID", SqlDbType.Int).Value = Session("AQI1ID")

            Dim dt1 As New DataTable
            Using da As New SqlDataAdapter(com1)
                da.Fill(dt1)
            End Using

            If dt1.Rows.Count = 0 Then
                AQIconn.Close()
                MessageBox("No Control Number found")
                Exit Sub
            End If

            controlnumber = dt1.Rows(0)("ControlNumber").ToString().Trim()

            ' ✅ Calculate Process
            Select Case controlnumber.Length
                Case 7 : processCN = controlnumber.Substring(0, 2)
                Case 8 : processCN = controlnumber.Substring(0, 3)
                Case 9 : processCN = controlnumber.Substring(0, 4)
                Case Else : processCN = ""
            End Select

            processCN = processCN.Trim()

            ' ✅ SAVE TO SESSION (CRITICAL)
            Session("processCN") = processCN

            ' ✅ DEBUG (remove later)
            'MessageBox("processCN = [" & processCN & "]")

            ' ✅ Load dropdown data using FILTER
            'Using com As New SqlCommand("
            'SELECT Cause_Description 
            'FROM AQI4MCAUSE_TABLE
            'WHERE LTRIM(RTRIM(Process)) = @Process
            'ORDER BY Cause_Description", AQIconn)
            Using com As New SqlCommand("
                SELECT Cause_Description 
                FROM AQI4MCAUSE_TABLE
                WHERE LTRIM(RTRIM(Process)) LIKE @Process + '%'
                ORDER BY Cause_Description", AQIconn)

                com.Parameters.Add("@Process", SqlDbType.NVarChar, 50).Value = processCN.Trim()

                Dim dt As New DataTable
                Using da As New SqlDataAdapter(com)
                    da.Fill(dt)
                End Using

                BindCombo(txtOccCause, dt)
                'BindCombo(txtCounterOccCause, dt)
                BindCombo(txtOutflowCause, dt)
                'BindCombo(txtCounterOutflowCause, dt)

            End Using

            ' ✅ Load saved selection
            Using com2 As New SqlCommand("
            SELECT OccCause, CountOccCause, OutCause, CountOutCause 
            FROM AQI3 
            WHERE AQI1ID = @AQI1ID", AQIconn)

                com2.Parameters.Add("@AQI1ID", SqlDbType.Int).Value = Session("AQI1ID")

                Dim dt2 As New DataTable
                Using da2 As New SqlDataAdapter(com2)
                    da2.Fill(dt2)
                End Using

                If dt2.Rows.Count > 0 Then

                    Dim row = dt2.Rows(0)

                    SetComboBoxSelectedValue(txtOccCause, row("OccCause").ToString())
                    'SetComboBoxSelectedValue(txtCounterOccCause, row("CountOccCause").ToString())
                    SetComboBoxSelectedValue(txtOutflowCause, row("OutCause").ToString())
                    'SetComboBoxSelectedValue(txtCounterOutflowCause, row("CountOutCause").ToString())

                End If

            End Using

        End Using

        AQIconn.Close()

        ModalPopupExtender3.Show()

    End Sub
    Private Sub BindCombo(cb As ComboBox, dt As DataTable)

        cb.Items.Clear() ' ✅ IMPORTANT

        cb.DataSource = dt
        cb.DataTextField = "Cause_Description"
        cb.DataValueField = "Cause_Description"
        cb.DataBind()

        cb.Items.Insert(0, New ListItem("-- Select Cause --", ""))

    End Sub
    'Private Sub BindCombo(cb As ComboBox, dt As DataTable)

    '    cb.DataSource = dt
    '    cb.DataTextField = "Cause_Description"
    '    cb.DataValueField = "Cause_Description"
    '    cb.DataBind()

    '    cb.Items.Insert(0, New ListItem("-- Select Cause --", ""))

    'End Sub

    'Protected Sub btn4mAnalysis_Click(sender As Object, e As EventArgs) Handles btn4mAnalysis.Click
    '    Dim controlnumber As String = ""
    '    Dim processCN As String = ""

    '    AQIconn.Open()

    '    ' Get ControlNumber from AQI1
    '    Using com1 As New SqlCommand("SELECT ControlNumber FROM AQI1 WHERE ID = @ID", AQIconn)
    '        com1.Parameters.AddWithValue("@ID", Session("AQI1ID"))
    '        Dim ds = New SqlDataAdapter(com1)
    '        Dim dt1 = New DataTable
    '        ds.Fill(dt1)

    '        If dt1.Rows.Count > 0 Then
    '            controlnumber = dt1.Rows(0).Item("ControlNumber").ToString()

    '            ' Determine processCN based on controlnumber length
    '            Dim leng As Integer = controlnumber.Length
    '            If leng = 7 Then
    '                processCN = controlnumber.Substring(0, 2)
    '            ElseIf leng = 8 Then
    '                processCN = controlnumber.Substring(0, 3)
    '            ElseIf leng = 9 Then
    '                processCN = controlnumber.Substring(0, 4)
    '            End If

    '            ' Get Cause_Description from AQI4MCAUSE_TABLE
    '            Using com As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process = @Process ORDER BY Cause_Description ASC", AQIconn)
    '                com.Parameters.AddWithValue("@Process", processCN)
    '                Dim sd As New SqlDataAdapter(com)
    '                Dim dt As New DataTable
    '                sd.Fill(dt)

    '                ' Bind data to ComboBoxes
    '                txtOccCause.DataSource = dt
    '                txtOccCause.DataTextField = "Cause_Description"
    '                txtOccCause.DataValueField = "Cause_Description"
    '                txtOccCause.DataBind()

    '                txtCounterOccCause.DataSource = dt
    '                txtCounterOccCause.DataTextField = "Cause_Description"
    '                txtCounterOccCause.DataValueField = "Cause_Description"
    '                txtCounterOccCause.DataBind()

    '                txtOutflowCause.DataSource = dt
    '                txtOutflowCause.DataTextField = "Cause_Description"
    '                txtOutflowCause.DataValueField = "Cause_Description"
    '                txtOutflowCause.DataBind()

    '                txtCounterOutflowCause.DataSource = dt
    '                txtCounterOutflowCause.DataTextField = "Cause_Description"
    '                txtCounterOutflowCause.DataValueField = "Cause_Description"
    '                txtCounterOutflowCause.DataBind()

    '                ' Add default item to each ComboBox
    '                Dim defaultItem As New ListItem("-- Select Cause --", "")
    '                txtOccCause.Items.Insert(0, defaultItem)
    '                txtCounterOccCause.Items.Insert(0, defaultItem)
    '                txtOutflowCause.Items.Insert(0, defaultItem)
    '                txtCounterOutflowCause.Items.Insert(0, defaultItem)
    '            End Using

    '            ' Get OccCause and OutCause from AQI3
    '            Using com2 As New SqlCommand("SELECT OccCause, CountOccCause, OutCause, CountOutCause FROM AQI3 WHERE AQI1ID = @AQI1ID", AQIconn)
    '                com2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '                Dim ds2 = New SqlDataAdapter(com2)
    '                Dim dt2 = New DataTable
    '                ds2.Fill(dt2)

    '                If dt2.Rows.Count <= 0 Then
    '                    txtOccCause.SelectedIndex = 0
    '                    txtCounterOccCause.SelectedIndex = 0
    '                    txtOutflowCause.SelectedIndex = 0
    '                    txtCounterOutflowCause.SelectedIndex = 0
    '                Else
    '                    ' Safely set selected values
    '                    Dim occCause = dt2.Rows(0).Item("OccCause").ToString().Trim()
    '                    Dim counterOccCause = dt2.Rows(0).Item("CountOccCause").ToString().Trim()
    '                    Dim outCause = dt2.Rows(0).Item("OutCause").ToString().Trim()
    '                    Dim counterOutCause = dt2.Rows(0).Item("CountOutCause").ToString().Trim()

    '                    SetComboBoxSelectedValue(txtOccCause, occCause)
    '                    SetComboBoxSelectedValue(txtCounterOccCause, counterOccCause)
    '                    SetComboBoxSelectedValue(txtOutflowCause, outCause)
    '                    SetComboBoxSelectedValue(txtCounterOutflowCause, counterOutCause)
    '                End If
    '            End Using
    '        End If
    '    End Using

    '    AQIconn.Close()

    '    ' Check if 4M is already done
    '    AQIconn.Open()
    '    Using cmd = New SqlCommand("dbo.spCheck4MForSign", AQIconn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '        Dim da = New SqlDataAdapter(cmd)
    '        Dim dt = New DataTable
    '        da.Fill(dt)

    '        If dt.Rows.Count > 0 AndAlso dt.Rows(0).Item("ForSignatory").ToString() = "True" Then
    '            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M is already done : For signatory')", True)
    '            AQIconn.Close()
    '            Exit Sub
    '        End If
    '    End Using
    '    AQIconn.Close()

    '    ModalPopupExtender3.Show()
    'End Sub



    ' Helper method to safely set dropdown selected value

    'Added by 13486 
    '    Private Sub SetComboBoxSelectedValue(combo As ComboBox, value As String)

    '    If combo Is Nothing Then Exit Sub

    '    Dim trimmed = If(value, "").Trim()

    '    If trimmed = "" Then
    '        combo.SelectedIndex = 0
    '        Exit Sub
    '    End If

    '    Dim itemFound = combo.Items.Cast(Of ListItem)().
    '        FirstOrDefault(Function(i) String.Equals(i.Value.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))

    '    If itemFound Is Nothing Then
    '        itemFound = combo.Items.Cast(Of ListItem)().
    '            FirstOrDefault(Function(i) String.Equals(i.Text.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
    '    End If

    '    combo.ClearSelection()

    '    If itemFound IsNot Nothing Then
    '        itemFound.Selected = True
    '    Else
    '        combo.Text = trimmed ' fallback
    '    End If

    'End Sub




    Private Sub SetComboBoxSelectedValue(combo As ListControl, value As String)

        If combo Is Nothing Then Exit Sub

        Dim trimmed = If(value, "").Trim()

        If trimmed = "" Then
            combo.ClearSelection()
            If combo.Items.Count > 0 Then combo.SelectedIndex = 0
            Exit Sub
        End If

        Dim itemFound = combo.Items.Cast(Of ListItem)().
        FirstOrDefault(Function(i) String.Equals(i.Value.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))

        If itemFound Is Nothing Then
            itemFound = combo.Items.Cast(Of ListItem)().
            FirstOrDefault(Function(i) String.Equals(i.Text.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
        End If

        combo.ClearSelection()

        If itemFound IsNot Nothing Then
            itemFound.Selected = True
        Else
            combo.SelectedIndex = -1
        End If

    End Sub



    'Private Sub SetComboBoxSelectedValue(combo As ComboBox, value As String)
    '    Dim foundItem = combo.Items.Cast(Of ListItem)().FirstOrDefault(Function(i) i.Text.Trim().ToLower() = value.Trim().ToLower())
    '    If foundItem IsNot Nothing Then
    '        combo.SelectedItem.Text = foundItem.Text
    '        combo.SelectedValue = foundItem.Value
    '    Else
    '        combo.SelectedIndex = 0 ' Or -1 if you want no selection
    '        ' Optional: log missing value
    '        ' Console.WriteLine("Missing ComboBox value: " & value)
    '    End If
    'End Sub




    Protected Sub btnCancelDCC_Click(sender As Object, e As EventArgs) Handles btnCancelDCC.Click

        ModalPopupExtender3.Hide()
        Response.Redirect("~\LotTreatmentResult.aspx")
    End Sub
    'Protected Sub btnSave3_Click(sender As Object, e As EventArgs) Handles btnSave3.Click

    '    ''>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> AQI3 4M SAVE BTN
    '    ''modified by vincent nov 2022
    '    AQIconn.Open()

    '    Using cmd1 = New SqlCommand("select * from AQI3 where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)
    '        Dim da1 = New SqlDataAdapter(cmd1)
    '        Dim dt1 = New DataTable
    '        da1.Fill(dt1)


    '        If dt1.Rows.Count > 0 Then

    '            ''>>>UPDATE

    '            fuOccCname = Path.GetFileName(fuOccC.PostedFile.FileName)
    '            fuOccCextension = Path.GetExtension(fuOccC.PostedFile.FileName)
    '            fuOccCpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Occurence Cause - " & Session("ControlNo") & fuOccCextension

    '            fuCOccCCDname = Path.GetFileName(fuCOccC.PostedFile.FileName)
    '            fuCOccCCDextension = Path.GetExtension(fuCOccC.PostedFile.FileName)
    '            fuCOccCCDpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Occurence Cause - " & Session("ControlNo") & fuCOccCCDextension

    '            fuOutCCDname = Path.GetFileName(fuOutC.PostedFile.FileName)
    '            fuOutCCDextension = Path.GetExtension(fuOutC.PostedFile.FileName)
    '            fuOutCCDpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Outflow Cause - " & Session("ControlNo") & fuOutCCDextension

    '            fuCOutCCDname = Path.GetFileName(fuCOutC.PostedFile.FileName)
    '            fuCOutCCDextension = Path.GetExtension(fuCOutC.PostedFile.FileName)
    '            fuCOutCCDpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Outflow Cause - " & Session("ControlNo") & fuCOutCCDextension



    '            'OccurenceCauseAttached = '" & fuOccCpath & "',
    '            '    CountermeasureforOccurenceCauseAttached = '" & fuCOccCCDpath & "',
    '            '    OutflowCauseAttached = '" & fuOutCCDpath & "',
    '            '    CountermeasureforOutflowCause = '" & fuCOutCCDpath &

    '            If fuOccC.HasFile = False Then
    '                fuOccCpath = dt1.Rows(0).Item("OccurenceCauseAttached")
    '            End If
    '            If fuCOccC.HasFile = False Then
    '                fuCOccCCDpath = dt1.Rows(0).Item("CountermeasureforOccurenceCauseAttached")
    '            End If
    '            If fuOutC.HasFile = False Then
    '                fuOutCCDpath = dt1.Rows(0).Item("OutflowCauseAttached")
    '            End If
    '            If fuCOutC.HasFile = False Then
    '                fuCOutCCDpath = dt1.Rows(0).Item("CountermeasureforOutflowCause")
    '            End If

    '            Dim DATEADDED As String = dt1.Rows(0).Item("DateAdded")

    '            AQIconn.Open()

    '            Dim com As New SqlCommand("update AQI3 set 
    '                DateAdded= '" & DATEADDED & "',
    '                DateUpdated= '" & Now & "',
    '                OccCause= '" & txtOccCause.Text & "',
    '                OccCauseAnnexDoc= '" & rbOccurenceCause.Text & "',
    '                OccCauseNo1= '" & txtOccCauseNo1.Text & "',
    '                OccCauseNo2= '" & txtOccCauseNo2.Text & "',
    '                CountOccCause= '" & txtCounterOccCause.Text & "',
    '                CountOccCauseAnnexDoc= '" & rbCounterOccCause.Text & "',
    '                OutCause= '" & txtOutflowCause.Text & "',
    '                OutCauseAnnexDoc= '" & rbOutflowCause.Text & "',
    '                OutCauseNo1= '" & txtOutFlowNo1.Text & "',
    '                OutCauseNo2= '" & txtOutFlowNo2.Text & "',
    '                CountOutCause= '" & txtCounterOutflowCause.Text & "',
    '                CountOutCauseAnnexDoc= '" & rbCounterOutflowCause.Text & "',
    '                Incharge1= '" & txtInchargeOccCause.Text & "',
    '                Deadline1= '" & txtDeadlineOccCause.Text & "',
    '                Incharge2= '" & txtInchargeOutFlow.Text & "',
    '                Deadline2= '" & txtDeadlineOutFlow.Text & "',
    '                OccCauseMan= '" & ddOccCauseMan.Text & "',
    '                OccCauseMachine= '" & ddOccCauseMachine.Text & "',
    '                OccCauseMethod= '" & ddOccCauseMethod.Text & "',
    '                OccCauseMaterial= '" & ddOccCauseMaterial.Text & "',
    '                OutCauseMan= '" & ddOutCauseMan.Text & "',
    '                OutCauseMachine= '" & ddOutCauseMachine.Text & "',
    '                OutCauseMethod= '" & ddOutCauseMethod.Text & "',
    '                OutCauseMaterial= '" & ddOutCauseMaterial.Text & "',
    '                EffectConfirmation= '" & rbEffectConfirm.Text & "',
    '                DetailOfImp= '" & txtDetails.Text & "',
    '                ConfirmResult= '" & txtConfResult.Text & "',
    '                DateDone= '" & txtDateDoneEffect.Text & "',
    '                InCharge= '" & txtInchargeEffect.Text & "',
    '                Judgement= '" & rbJudgementEffect.Text & "',
    '                EffCheckLongRun= '" & rbEffectLongRun.Text & "',
    '                Standardization= '" & rbStandard.Text & "',
    '                OccurenceCauseAttached= '" & fuOccCpath & "',
    '                CountermeasureforOccurenceCauseAttached= '" & fuCOccCCDpath & "',
    '                OutflowCauseAttached= '" & fuOutCCDpath & "',
    '                CountermeasureforOutflowCause= '" & fuCOutCCDpath & "' where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)



    '            com.ExecuteNonQuery()
    '            AQIconn.Close()

    '            Using cmd = New SqlCommand("select * from AQI3 where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)
    '                Dim da = New SqlDataAdapter(cmd)
    '                Dim dt = New DataTable
    '                da.Fill(dt)
    '            End Using
    '            AQIconn.Open()

    '            Using comd = New SqlCommand("update AQI1 set OccCause= '" & txtOccCause.Text & "',CountOccCause= '" & txtCounterOccCause.Text & "',OutCause= '" & txtOutflowCause.Text & "',CoutOutCause= '" & txtCounterOutflowCause.Text & "' where ID= '" & Session("AQI1ID") & "'", AQIconn)
    '                Dim da = New SqlDataAdapter(comd)
    '                Dim dt = New DataTable
    '                da.Fill(dt)
    '                comd.ExecuteNonQuery()
    '            End Using



    '            AQIconn.Close()

    '            If fuOccC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuOccC.FileName)
    '                fuOccC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Occurence Cause - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuCOccC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuCOccC.FileName)
    '                fuCOccC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Occurence Cause - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuOutC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuOutC.FileName)
    '                fuOutC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Outflow Cause - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuCOutC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuCOutC.FileName)
    '                fuCOutC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Outflow Cause - " & Session("ControlNo") & FileType)
    '            End If


    '            Response.Redirect("~\LotTreatmentResult.aspx")



    '        Else

    '            ''>>>>INSERT

    '            fuOccCname = Path.GetFileName(fuOccC.PostedFile.FileName)
    '            fuOccCextension = Path.GetExtension(fuOccC.PostedFile.FileName)
    '            fuOccCpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Occurence Cause - " & Session("ControlNo") & fuOccCextension

    '            fuCOccCCDname = Path.GetFileName(fuCOccC.PostedFile.FileName)
    '            fuCOccCCDextension = Path.GetExtension(fuCOccC.PostedFile.FileName)
    '            fuCOccCCDpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Occurence Cause - " & Session("ControlNo") & fuCOccCCDextension

    '            fuOutCCDname = Path.GetFileName(fuOutC.PostedFile.FileName)
    '            fuOutCCDextension = Path.GetExtension(fuOutC.PostedFile.FileName)
    '            fuOutCCDpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Outflow Cause - " & Session("ControlNo") & fuOutCCDextension

    '            fuCOutCCDname = Path.GetFileName(fuCOutC.PostedFile.FileName)
    '            fuCOutCCDextension = Path.GetExtension(fuCOutC.PostedFile.FileName)
    '            fuCOutCCDpath = Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Outflow Cause - " & Session("ControlNo") & fuCOutCCDextension

    '            AQIconn.Open()

    '            Dim com As New SqlCommand("insert into AQI3 values (
    '                '" & Session("FirstName") & " " & Session("LastName") & "',
    '                '" & Now & "',
    '                '" & "" & "',
    '                '" & Now & "',
    '                '" & Session("AQI1ID") & "',
    '                '" & "" & "',
    '                '" & txtOccCause.Text & "',
    '                '" & rbOccurenceCause.Text & "',
    '                '" & txtOccCauseNo1.Text & "',
    '                '" & txtOccCauseNo2.Text & "',
    '                '" & txtCounterOccCause.Text & "',
    '                '" & rbCounterOccCause.Text & "',
    '                '" & txtOutflowCause.Text & "',
    '                '" & rbOutflowCause.Text & "',
    '                '" & txtOutFlowNo1.Text & "',
    '                '" & txtOutFlowNo2.Text & "',
    '                '" & txtCounterOutflowCause.Text & "',
    '                '" & rbCounterOutflowCause.Text & "',
    '                '" & txtInchargeOccCause.Text & "',
    '                '" & txtDeadlineOccCause.Text & "',
    '                '" & txtInchargeOutFlow.Text & "',
    '                '" & txtDeadlineOutFlow.Text & "',
    '                '" & ddOccCauseMan.Text & "',
    '                '" & ddOccCauseMachine.Text & "',
    '                '" & ddOccCauseMethod.Text & "',
    '                '" & ddOccCauseMaterial.Text & "',
    '                '" & ddOutCauseMan.Text & "',
    '                '" & ddOutCauseMachine.Text & "',
    '                '" & ddOutCauseMethod.Text & "',
    '                '" & ddOutCauseMaterial.Text & "',
    '                '" & rbEffectConfirm.Text & "',
    '                '" & txtDetails.Text & "',
    '                '" & txtConfResult.Text & "',
    '                '" & txtDateDoneEffect.Text & "',
    '                '" & txtInchargeEffect.Text & "',
    '                '" & rbJudgementEffect.Text & "',
    '                '" & rbEffectLongRun.Text & "',
    '                '" & rbStandard.Text & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & "" & "',
    '                '" & fuOccCpath & "',
    '                '" & fuCOccCCDpath & "',
    '                '" & fuOutCCDpath & "',
    '                '" & fuCOutCCDpath & "') ", AQIconn)

    '            com.ExecuteNonQuery()
    '            AQIconn.Close()

    '            Using cmd = New SqlCommand("select * from AQI3 where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)
    '                Dim da = New SqlDataAdapter(cmd)
    '                Dim dt = New DataTable
    '                da.Fill(dt)
    '            End Using

    '            AQIconn.Open()

    '            Using comd = New SqlCommand("update AQI1 set OccCause= '" & txtOccCause.Text & "',CountOccCause= '" & txtCounterOccCause.Text & "',OutCause= '" & txtOutflowCause.Text & "',CoutOutCause= '" & txtCounterOutflowCause.Text & "' where ID= '" & Session("AQI1ID") & "'", AQIconn)
    '                Dim da = New SqlDataAdapter(comd)
    '                Dim dt = New DataTable
    '                da.Fill(dt)
    '                comd.ExecuteNonQuery()
    '            End Using



    '            AQIconn.Close()


    '            If fuOccC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuOccC.FileName)
    '                fuOccC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Occurence Cause - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuCOccC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuCOccC.FileName)
    '                fuCOccC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Occurence Cause - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuOutC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuOutC.FileName)
    '                fuOutC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Outflow Cause - " & Session("ControlNo") & FileType)
    '            End If
    '            If fuCOutC.HasFile = True Then
    '                Dim FileType As String = System.IO.Path.GetExtension(fuCOutC.FileName)
    '                fuCOutC.PostedFile.SaveAs(Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Outflow Cause - " & Session("ControlNo") & FileType)
    '            End If

    '            Response.Redirect("~\LotTreatmentResult.aspx")




    '        End If






    '    End Using

    'End Sub

    Protected Sub btnSave3_Click(sender As Object, e As EventArgs) Handles btnSave3.Click
        Dim aqi1IdObj = Session("AQI1ID")
        Dim controlNoObj = Session("ControlNo")
        If aqi1IdObj Is Nothing OrElse controlNoObj Is Nothing Then
            ' Defensive check
            Throw New InvalidOperationException("Session values AQI1ID or ControlNo are missing.")
        End If

        Dim aqi1Id As String = aqi1IdObj.ToString()
        Dim controlNo As String = controlNoObj.ToString()

        Dim occPath As String = Nothing
        Dim cntOccPath As String = Nothing
        Dim outPath As String = Nothing
        Dim cntOutPath As String = Nothing
        Dim cLotSlip As String = Nothing
        Dim cWorkRecord As String = Nothing 'WorkRecord
        Dim cPMRecord As String = Nothing 'PMRecords
        Dim cInspRecord As String = Nothing 'Insp Record
        Dim cDASheet As String = Nothing 'DASheet
        ' Build new paths if files are uploaded
        Dim baseDir = Server.MapPath("~/AQI SYSTEM/4M/")
        If fuOccC.HasFile Then
            occPath = System.IO.Path.Combine(baseDir, $"Occurence Cause - {controlNo}{System.IO.Path.GetExtension(fuOccC.FileName)}")
        End If
        If fuCOccC.HasFile Then
            cntOccPath = System.IO.Path.Combine(baseDir, $"Countermeasure for Occurence Cause - {controlNo}{System.IO.Path.GetExtension(fuCOccC.FileName)}")
        End If
        If fuOutC.HasFile Then
            outPath = System.IO.Path.Combine(baseDir, $"Outflow Cause - {controlNo}{System.IO.Path.GetExtension(fuOutC.FileName)}")
        End If
        If fuCOutC.HasFile Then
            cntOutPath = System.IO.Path.Combine(baseDir, $"Countermeasure for Outflow Cause - {controlNo}{System.IO.Path.GetExtension(fuCOutC.FileName)}")
        End If
        If FUloadLotSlip.HasFile Then
            cLotSlip = System.IO.Path.Combine(baseDir, $"Lot Slip - {controlNo}{System.IO.Path.GetExtension(FUloadLotSlip.FileName)}")
        End If
        If FuLoadWorkRecord.HasFile Then
            cWorkRecord = System.IO.Path.Combine(baseDir, $"Work Record - {controlNo}{System.IO.Path.GetExtension(FuLoadWorkRecord.FileName)}")
        End If
        If FuLoadPMRecords.HasFile Then
            cPMRecord = System.IO.Path.Combine(baseDir, $"PM Record - {controlNo}{System.IO.Path.GetExtension(FuLoadPMRecords.FileName)}")
        End If
        If FuInspRecord.HasFile Then
            cInspRecord = System.IO.Path.Combine(baseDir, $"Inspect Record - {controlNo}{System.IO.Path.GetExtension(FuInspRecord.FileName)}")
        End If
        If FuLoadDASheet.HasFile Then
            cDASheet = System.IO.Path.Combine(baseDir, $"Defect Analysis Sheet - {controlNo}{System.IO.Path.GetExtension(FuLoadDASheet.FileName)}")
        End If
        'Using conn As New SqlConnection(AQIconn.ConnectionString)
        Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
            conn.Open()

            ' Check if row exists
            Dim dtExisting As New DataTable()
            Using cmdCheck As New SqlCommand("SELECT TOP 1 * FROM AQI3 WHERE AQI1ID = @AQI1ID", conn)
                cmdCheck.Parameters.AddWithValue("@AQI1ID", aqi1Id)
                Using da As New SqlDataAdapter(cmdCheck)
                    da.Fill(dtExisting)
                End Using
            End Using

            ' If no new file uploaded, fallback to existing stored paths
            If dtExisting.Rows.Count > 0 Then
                Dim row = dtExisting.Rows(0)
                If String.IsNullOrEmpty(occPath) Then occPath = row("OccurenceCauseAttached").ToString()
                If String.IsNullOrEmpty(cntOccPath) Then cntOccPath = row("CountermeasureforOccurenceCauseAttached").ToString()
                If String.IsNullOrEmpty(outPath) Then outPath = row("OutflowCauseAttached").ToString()
                If String.IsNullOrEmpty(cntOutPath) Then cntOutPath = row("CountermeasureforOutflowCause").ToString()
                If String.IsNullOrEmpty(cLotSlip) Then cLotSlip = row("LotSlipAttached").ToString()
                If String.IsNullOrEmpty(cWorkRecord) Then cWorkRecord = row("WorkRecordAttached").ToString()
                If String.IsNullOrEmpty(cPMRecord) Then cPMRecord = row("PMRecordAttached").ToString()
                If String.IsNullOrEmpty(cInspRecord) Then cInspRecord = row("InspRecordAttached").ToString()
                If String.IsNullOrEmpty(cDASheet) Then cDASheet = row("DefectAnalysisSheetAttached").ToString()
            End If

            Dim nowVal As DateTime = DateTime.Now

            If dtExisting.Rows.Count > 0 Then
                ' UPDATE AQI3
                Dim dateAdded As DateTime = DateTime.Parse(dtExisting.Rows(0)("DateAdded").ToString())

                Using com As New SqlCommand("
                UPDATE AQI3 SET
                    DateAdded = @DateAdded,
                    DateUpdated = @DateUpdated,
                    OccCause = @OccCause,
                    OccCauseAnnexDoc = @OccCauseAnnexDoc,
                    OccCauseNo1 = @OccCauseNo1,
                    OccCauseNo2 = @OccCauseNo2,
                    CountOccCause = @CountOccCause,
                    CountOccCauseAnnexDoc = @CountOccCauseAnnexDoc,
                    OutCause = @OutCause,
                    OutCauseAnnexDoc = @OutCauseAnnexDoc,
                    OutCauseNo1 = @OutCauseNo1,
                    OutCauseNo2 = @OutCauseNo2,
                    CountOutCause = @CountOutCause,
                    CountOutCauseAnnexDoc = @CountOutCauseAnnexDoc,
                    Incharge1 = @Incharge1,
                    Deadline1 = @Deadline1,
                    Incharge2 = @Incharge2,
                    Deadline2 = @Deadline2,
                    OccCauseMan = @OccCauseMan,
                    OccCauseMachine = @OccCauseMachine,
                    OccCauseMethod = @OccCauseMethod,
                    OccCauseMaterial = @OccCauseMaterial,
                    OutCauseMan = @OutCauseMan,
                    OutCauseMachine = @OutCauseMachine,
                    OutCauseMethod = @OutCauseMethod,
                    OutCauseMaterial = @OutCauseMaterial,
                    EffectConfirmation = @EffectConfirmation,
                    DetailOfImp = @DetailOfImp,
                    ConfirmResult = @ConfirmResult,
                    DateDone = @DateDone,
                    InCharge = @InCharge,
                    Judgement = @Judgement,
                    EffCheckLongRun = @EffCheckLongRun,
                    Standardization = @Standardization,
                    OccurenceCauseAttached = @OccurenceCauseAttached,
                    CountermeasureforOccurenceCauseAttached = @CountermeasureforOccurenceCauseAttached,
                    OutflowCauseAttached = @OutflowCauseAttached,
                    CountermeasureforOutflowCause = @CountermeasureforOutflowCause,
                    LotSlipAttached = @LotSlipAttached,
                    WorkRecordAttached = @WorkRecordAttached,
                    PMRecordAttached = @PMRecordAttached,
                    InspRecordAttached = @InspRecordAttached,
                    DefectAnalysisSheetAttached = @DefectAnalysisSheetAttached
                WHERE AQI1ID = @AQI1ID
            ", conn)

                    ' Parameters (add all remaining similarly)
                    com.Parameters.AddWithValue("@DateAdded", dateAdded)
                    com.Parameters.AddWithValue("@DateUpdated", nowVal)
                    com.Parameters.AddWithValue("@OccCause", txtOccCause.Text)
                    com.Parameters.AddWithValue("@OccCauseAnnexDoc", rbOccurenceCause.Text)
                    com.Parameters.AddWithValue("@OccCauseNo1", txtOccCauseNo1.Text)
                    com.Parameters.AddWithValue("@OccCauseNo2", txtOccCauseNo2.Text)
                    com.Parameters.AddWithValue("@CountOccCause", txtCounterOccCause.Text)
                    com.Parameters.AddWithValue("@CountOccCauseAnnexDoc", rbCounterOccCause.Text)
                    com.Parameters.AddWithValue("@OutCause", txtOutflowCause.Text)
                    com.Parameters.AddWithValue("@OutCauseAnnexDoc", rbOutflowCause.Text)
                    com.Parameters.AddWithValue("@OutCauseNo1", txtOutFlowNo1.Text)
                    com.Parameters.AddWithValue("@OutCauseNo2", txtOutFlowNo2.Text)
                    com.Parameters.AddWithValue("@CountOutCause", txtCounterOutflowCause.Text)
                    com.Parameters.AddWithValue("@CountOutCauseAnnexDoc", rbCounterOutflowCause.Text)
                    com.Parameters.AddWithValue("@Incharge1", txtInchargeOccCause.Text)
                    com.Parameters.AddWithValue("@Deadline1", txtDeadlineOccCause.Text)
                    com.Parameters.AddWithValue("@Incharge2", txtInchargeOutFlow.Text)
                    com.Parameters.AddWithValue("@Deadline2", txtDeadlineOutFlow.Text)
                    com.Parameters.AddWithValue("@OccCauseMan", ddOccCauseMan.Text)
                    com.Parameters.AddWithValue("@OccCauseMachine", ddOccCauseMachine.Text)
                    com.Parameters.AddWithValue("@OccCauseMethod", ddOccCauseMethod.Text)
                    com.Parameters.AddWithValue("@OccCauseMaterial", ddOccCauseMaterial.Text)
                    com.Parameters.AddWithValue("@OutCauseMan", ddOutCauseMan.Text)
                    com.Parameters.AddWithValue("@OutCauseMachine", ddOutCauseMachine.Text)
                    com.Parameters.AddWithValue("@OutCauseMethod", ddOutCauseMethod.Text)
                    com.Parameters.AddWithValue("@OutCauseMaterial", ddOutCauseMaterial.Text)
                    com.Parameters.AddWithValue("@EffectConfirmation", rbEffectConfirm.Text)
                    com.Parameters.AddWithValue("@DetailOfImp", txtDetails.Text)
                    com.Parameters.AddWithValue("@ConfirmResult", txtConfResult.Text)
                    com.Parameters.AddWithValue("@DateDone", txtDateDoneEffect.Text)
                    com.Parameters.AddWithValue("@InCharge", txtInchargeEffect.Text)
                    com.Parameters.AddWithValue("@Judgement", rbJudgementEffect.Text)
                    com.Parameters.AddWithValue("@EffCheckLongRun", rbEffectLongRun.Text)
                    com.Parameters.AddWithValue("@Standardization", rbStandard.Text)
                    com.Parameters.AddWithValue("@OccurenceCauseAttached", If(occPath, String.Empty))
                    com.Parameters.AddWithValue("@CountermeasureforOccurenceCauseAttached", If(cntOccPath, String.Empty))
                    com.Parameters.AddWithValue("@OutflowCauseAttached", If(outPath, String.Empty))
                    com.Parameters.AddWithValue("@CountermeasureforOutflowCause", If(cntOutPath, String.Empty))
                    com.Parameters.AddWithValue("@LotSlipAttached", If(cLotSlip, String.Empty))
                    com.Parameters.AddWithValue("@WorkRecordAttached", If(cWorkRecord, String.Empty))
                    com.Parameters.AddWithValue("@PMRecordAttached", If(cPMRecord, String.Empty))
                    com.Parameters.AddWithValue("@InspRecordAttached", If(cInspRecord, String.Empty))
                    com.Parameters.AddWithValue("@DefectAnalysisSheetAttached", If(cDASheet, String.Empty))

                    com.Parameters.AddWithValue("@AQI1ID", aqi1Id)

                    com.ExecuteNonQuery()
                End Using

            Else
                ' INSERT AQI3 (ALWAYS specify columns explicitly!)
                Using com As New SqlCommand("
                INSERT INTO AQI3 (
                    AddedBy, DateAdded, UpdatedBy, DateUpdated, AQI1ID,
                    -- ... (list ALL columns here in order)
                    OccCause, OccCauseAnnexDoc, OccCauseNo1, OccCauseNo2,
                    CountOccCause, CountOccCauseAnnexDoc,
                    OutCause, OutCauseAnnexDoc, OutCauseNo1, OutCauseNo2,
                    CountOutCause, CountOutCauseAnnexDoc,
                    Incharge1, Deadline1, Incharge2, Deadline2,
                    OccCauseMan, OccCauseMachine, OccCauseMethod, OccCauseMaterial,
                    OutCauseMan, OutCauseMachine, OutCauseMethod, OutCauseMaterial,
                    EffectConfirmation, DetailOfImp, ConfirmResult, DateDone,
                    InCharge, Judgement, EffCheckLongRun, Standardization,
                    OccurenceCauseAttached, CountermeasureforOccurenceCauseAttached,
                    OutflowCauseAttached, CountermeasureforOutflowCause,LotSlipAttached, 
                    WorkRecordAttached, PMRecordAttached, InspRecordAttached, DefectAnalysisSheetAttached
                ) VALUES (
                    @AddedBy, @DateAdded, @UpdatedBy, @DateUpdated, @AQI1ID,
                    @OccCause, @OccCauseAnnexDoc, @OccCauseNo1, @OccCauseNo2,
                    @CountOccCause, @CountOccCauseAnnexDoc,
                    @OutCause, @OutCauseAnnexDoc, @OutCauseNo1, @OutCauseNo2,
                    @CountOutCause, @CountOutCauseAnnexDoc,
                    @Incharge1, @Deadline1, @Incharge2, @Deadline2,
                    @OccCauseMan, @OccCauseMachine, @OccCauseMethod, @OccCauseMaterial,
                    @OutCauseMan, @OutCauseMachine, @OutCauseMethod, @OutCauseMaterial,
                    @EffectConfirmation, @DetailOfImp, @ConfirmResult, @DateDone,
                    @InCharge, @Judgement, @EffCheckLongRun, @Standardization,
                    @OccurenceCauseAttached, @CountermeasureforOccurenceCauseAttached,
                    @OutflowCauseAttached, @CountermeasureforOutflowCause,
                    @LotSlipAttached, @WorkRecordAttached,
                    @PMRecordAttached, @InspRecordAttached, 
                    @DefectAnalysisSheetAttached
            
                )
            ", conn)

                    com.Parameters.AddWithValue("@AddedBy", $"{Session("FirstName")} {Session("LastName")}")
                    com.Parameters.AddWithValue("@DateAdded", nowVal)
                    com.Parameters.AddWithValue("@UpdatedBy", "")
                    com.Parameters.AddWithValue("@DateUpdated", nowVal)
                    com.Parameters.AddWithValue("@AQI1ID", aqi1Id)
                    ' ... add the rest of parameters same as the UPDATE block
                    com.Parameters.AddWithValue("@OccCause", txtOccCause.Text)
                    com.Parameters.AddWithValue("@OccCauseAnnexDoc", rbOccurenceCause.Text)
                    com.Parameters.AddWithValue("@OccCauseNo1", txtOccCauseNo1.Text)
                    com.Parameters.AddWithValue("@OccCauseNo2", txtOccCauseNo2.Text)
                    com.Parameters.AddWithValue("@CountOccCause", txtCounterOccCause.Text)
                    com.Parameters.AddWithValue("@CountOccCauseAnnexDoc", rbCounterOccCause.Text)
                    com.Parameters.AddWithValue("@OutCause", txtOutflowCause.Text)
                    com.Parameters.AddWithValue("@OutCauseAnnexDoc", rbOutflowCause.Text)
                    com.Parameters.AddWithValue("@OutCauseNo1", txtOutFlowNo1.Text)
                    com.Parameters.AddWithValue("@OutCauseNo2", txtOutFlowNo2.Text)
                    com.Parameters.AddWithValue("@CountOutCause", txtCounterOutflowCause.Text)
                    com.Parameters.AddWithValue("@CountOutCauseAnnexDoc", rbCounterOutflowCause.Text)
                    com.Parameters.AddWithValue("@Incharge1", txtInchargeOccCause.Text)
                    com.Parameters.AddWithValue("@Deadline1", txtDeadlineOccCause.Text)
                    com.Parameters.AddWithValue("@Incharge2", txtInchargeOutFlow.Text)
                    com.Parameters.AddWithValue("@Deadline2", txtDeadlineOutFlow.Text)
                    com.Parameters.AddWithValue("@OccCauseMan", ddOccCauseMan.Text)
                    com.Parameters.AddWithValue("@OccCauseMachine", ddOccCauseMachine.Text)
                    com.Parameters.AddWithValue("@OccCauseMethod", ddOccCauseMethod.Text)
                    com.Parameters.AddWithValue("@OccCauseMaterial", ddOccCauseMaterial.Text)
                    com.Parameters.AddWithValue("@OutCauseMan", ddOutCauseMan.Text)
                    com.Parameters.AddWithValue("@OutCauseMachine", ddOutCauseMachine.Text)
                    com.Parameters.AddWithValue("@OutCauseMethod", ddOutCauseMethod.Text)
                    com.Parameters.AddWithValue("@OutCauseMaterial", ddOutCauseMaterial.Text)
                    com.Parameters.AddWithValue("@EffectConfirmation", rbEffectConfirm.Text)
                    com.Parameters.AddWithValue("@DetailOfImp", txtDetails.Text)
                    com.Parameters.AddWithValue("@ConfirmResult", txtConfResult.Text)
                    com.Parameters.AddWithValue("@DateDone", txtDateDoneEffect.Text)
                    com.Parameters.AddWithValue("@InCharge", txtInchargeEffect.Text)
                    com.Parameters.AddWithValue("@Judgement", rbJudgementEffect.Text)
                    com.Parameters.AddWithValue("@EffCheckLongRun", rbEffectLongRun.Text)
                    com.Parameters.AddWithValue("@Standardization", rbStandard.Text)
                    com.Parameters.AddWithValue("@OccurenceCauseAttached", If(occPath, String.Empty))
                    com.Parameters.AddWithValue("@CountermeasureforOccurenceCauseAttached", If(cntOccPath, String.Empty))
                    com.Parameters.AddWithValue("@OutflowCauseAttached", If(outPath, String.Empty))
                    com.Parameters.AddWithValue("@CountermeasureforOutflowCause", If(cntOutPath, String.Empty))
                    com.Parameters.AddWithValue("@LotSlipAttached", If(cLotSlip, String.Empty))
                    com.Parameters.AddWithValue("@WorkRecordAttached", If(cWorkRecord, String.Empty))
                    com.Parameters.AddWithValue("@PMRecordAttached", If(cPMRecord, String.Empty))
                    com.Parameters.AddWithValue("@InspRecordAttached", If(cInspRecord, String.Empty))
                    com.Parameters.AddWithValue("@DefectAnalysisSheetAttached", If(cDASheet, String.Empty))

                    com.ExecuteNonQuery()
                End Using
            End If

            ' Update AQI1 (note: your column name looks like a typo: "CoutOutCause" -> "CountOutCause"?)
            Using comAqi1 As New SqlCommand("
            UPDATE AQI1 SET
                OccCause = @OccCause,
                CountOccCause = @CountOccCause,
                OutCause = @OutCause,
                CoutOutCause = @CountOutCause -- CHECK THIS COLUMN NAME!
            WHERE ID = @AQI1ID
        ", conn)
                comAqi1.Parameters.AddWithValue("@OccCause", txtOccCause.Text)
                comAqi1.Parameters.AddWithValue("@CountOccCause", txtCounterOccCause.Text)
                comAqi1.Parameters.AddWithValue("@OutCause", txtOutflowCause.Text)
                comAqi1.Parameters.AddWithValue("@CountOutCause", txtCounterOutflowCause.Text)
                'comAqi1.Parameters.AddWithValue("@LotSlp", )
                comAqi1.Parameters.AddWithValue("@AQI1ID", aqi1Id)
                comAqi1.ExecuteNonQuery()
            End Using

            ' Save files AFTER successful DB writes
            If fuOccC.HasFile Then fuOccC.PostedFile.SaveAs(occPath)
            If fuCOccC.HasFile Then fuCOccC.PostedFile.SaveAs(cntOccPath)
            If fuOutC.HasFile Then fuOutC.PostedFile.SaveAs(outPath)
            If fuCOutC.HasFile Then fuCOutC.PostedFile.SaveAs(cntOutPath)
            If FUloadLotSlip.HasFiles Then FUloadLotSlip.PostedFile.SaveAs(cLotSlip)
            If FuLoadWorkRecord.HasFiles Then FuLoadWorkRecord.PostedFile.SaveAs(cWorkRecord)
            If FuLoadPMRecords.HasFiles Then FuLoadPMRecords.PostedFile.SaveAs(cPMRecord)
            If FuInspRecord.HasFiles Then FuInspRecord.PostedFile.SaveAs(cInspRecord)
            If FuLoadDASheet.HasFiles Then FuLoadDASheet.PostedFile.SaveAs(cDASheet)
        End Using

        Response.Redirect("~\LotTreatmentResult.aspx")
    End Sub

    Protected Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
        Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 2nd Page.xlsx"))
        Dim ws As ExcelWorksheet
        'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
        'PAGE 2
        ws = wb.Worksheets(0)
        Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@IsActive", True)
            cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            'PRINT DATA USING GEMBOX
            ws.Cells("AO10").Value = dt.Rows(0).Item("IssuedBy")
            ws.Cells("AQ13").Value = Format(dt.Rows(0).Item("DateAdded"), "yyyy-MM-dd HH:mm:ss")
            ws.Cells("E5").Value = dt.Rows(0).Item("ControlNumber")
            ws.Cells("M7").Value = dt.Rows(0).Item("DPDivDept")
            ws.Cells("S7").Value = dt.Rows(0).Item("DPSection")
            ws.Cells("Y7").Value = dt.Rows(0).Item("DPProcess")
            ws.Cells("AD7").Value = dt.Rows(0).Item("DPMachine")
            ws.Cells("AI7").Value = Format(dt.Rows(0).Item("DateAdded"), "yyyy-MM-dd HH:mm:ss")
            ws.Cells("M8").Value = dt.Rows(0).Item("FPDivDept")
            ws.Cells("S8").Value = dt.Rows(0).Item("FPSection")
            ws.Cells("Y8").Value = dt.Rows(0).Item("FPProcess")
            ws.Cells("AD8").Value = dt.Rows(0).Item("FPMachine")
            ws.Cells("AI8").Value = Format(dt.Rows(0).Item("FeedbackTime"), "yyyy-MM-dd HH:mm:ss")
            If dt.Rows(0).Item("Andon") = "Yes" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AL4", "AM4")
            Else
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AO4", "AP4")
            End If
            ws.Cells("AE5").Value = dt.Rows(0).Item("AndonPerson1")
            ws.Cells("AH5").Value = dt.Rows(0).Item("AndonPerson2")
            ws.Cells("AK5").Value = dt.Rows(0).Item("AndonPerson3")
            ws.Cells("AN5").Value = dt.Rows(0).Item("AndonPerson4")
            ws.Cells("AQ5").Value = dt.Rows(0).Item("AndonPerson5")
            ws.Cells("D10").Value = dt.Rows(0).Item("OCCase")
            ws.Cells("O16").Value = dt.Rows(0).Item("CondAndTrend")
            If dt.Rows(0).Item("OccurenceTrend") = "Found" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "U18", "V18")
            Else
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "X18", "Z18")
            End If
            ws.Cells("AC18").Value = dt.Rows(0).Item("OccurenceTrendText")
            ws.Cells("AB10").Value = Format(dt.Rows(0).Item("OccDate"), "yyyy-MM-dd")
            ws.Cells("H16").Value = dt.Rows(0).Item("ORPn")
            ws.Cells("L16").Value = dt.Rows(0).Item("ORN")
            ws.Cells("J18").Value = (CInt(dt.Rows(0).Item("ORPn")) / CInt(dt.Rows(0).Item("ORN"))) * 100
            ws.Cells("D13").Value = dt.Rows(0).Item("Package")
            ws.Cells("O13").Value = dt.Rows(0).Item("Device")
            ws.Cells("AB13").Value = dt.Rows(0).Item("LotNumber")
            ws.Cells("AO15").Value = dt.Rows(0).Item("ProcessIncharge")
            ws.Cells("AQ18").Value = Format(dt.Rows(0).Item("ProcessInchargeTime"), "yyyy-MM-dd HH:mm:ss")
            If dt.Rows(0).Item("DefectMode") = "Critical" Then
                ws.Cells("C22").Value = "✓"
            ElseIf dt.Rows(0).Item("DefectMode") = "Major" Then
                ws.Cells("G22").Value = "✓"
            ElseIf dt.Rows(0).Item("DefectMode") = "Minor" Then
                ws.Cells("K22").Value = "✓"
            ElseIf dt.Rows(0).Item("DefectMode") = "Shameful" Then
                ws.Cells("C22").Value = "✓"
            End If
            If dt.Rows(0).Item("InvOnAffLot") = "Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "D25", "E25")
            ElseIf dt.Rows(0).Item("InvOnAffLot") = "No Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I25", "K25")
            End If
            If dt.Rows(0).Item("LT100PercentInsp") = True Then
                ws.Cells("N22").Value = "✓"
            Else
                ws.Cells("N22").Value = ""
            End If
            If dt.Rows(0).Item("LTXray") = True Then
                ws.Cells("R22").Value = "✓"
            Else
                ws.Cells("R22").Value = ""
            End If
            If dt.Rows(0).Item("LTEpinSorting") = True Then
                ws.Cells("V22").Value = "✓"
            Else
                ws.Cells("V22").Value = ""
            End If
            If dt.Rows(0).Item("LTLotSplit") = True Then
                ws.Cells("AA22").Value = "✓"
            Else
                ws.Cells("AA22").Value = ""
            End If
            If dt.Rows(0).Item("LTQAT") = True Then
                ws.Cells("N23").Value = "✓"
            Else
                ws.Cells("N23").Value = ""
            End If
            If dt.Rows(0).Item("LT100PercentReflow") = True Then
                ws.Cells("R23").Value = "✓"
            Else
                ws.Cells("R23").Value = ""
            End If
            If dt.Rows(0).Item("LT100PercentRetest") = True Then
                ws.Cells("V23").Value = "✓"
            Else
                ws.Cells("V23").Value = ""
            End If
            If dt.Rows(0).Item("LTLotOut") = True Then
                ws.Cells("AA23").Value = "✓"
            Else
                ws.Cells("AA23").Value = ""
            End If
            If dt.Rows(0).Item("LTOther1") = True Then
                ws.Cells("N24").Value = "✓"
            Else
                ws.Cells("N24").Value = ""
            End If
            ws.Cells("R24").Value = dt.Rows(0).Item("LTOther1Text")
            If dt.Rows(0).Item("LTOther2") = True Then
                ws.Cells("N25").Value = "✓"
            Else
                ws.Cells("N25").Value = ""
            End If
            ws.Cells("R25").Value = dt.Rows(0).Item("LTOther2Text")
            If dt.Rows(0).Item("TAPMRequest") = True Then
                ws.Cells("AD22").Value = "✓"
            Else
                ws.Cells("AD22").Value = ""
            End If
            If dt.Rows(0).Item("TABanLabelIssue") = True Then
                ws.Cells("AI22").Value = "✓"
            Else
                ws.Cells("AI22").Value = ""
            End If
            If dt.Rows(0).Item("TAMachineStop") = True Then
                ws.Cells("AD23").Value = "✓"
            Else
                ws.Cells("AD23").Value = ""
            End If
            If dt.Rows(0).Item("TAShipmentBand") = True Then
                ws.Cells("AI23").Value = "✓"
            Else
                ws.Cells("AI23").Value = ""
            End If
            If dt.Rows(0).Item("TAOther") = True Then
                ws.Cells("AD24").Value = "✓"
            Else
                ws.Cells("AD24").Value = ""
            End If
            ws.Cells("AF25").Value = dt.Rows(0).Item("TAOtherText")
            ws.Cells("AO22").Value = dt.Rows(0).Item("InstructedBy")
            ws.Cells("AQ25").Value = Format(dt.Rows(0).Item("InstructedByTime"), "yyyy-MM-dd HH:mm:ss")
        End Using
        Using cmd = New SqlCommand("dbo.spGetAQI2ID", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count = 0 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill up Lot Treatment before viewing')", True)
                Exit Sub
            End If
            'PRINT DATA USING GEMBOX
            ws.Cells("R47").Value = dt.Rows(0).Item("AffLotsFrom")
            ws.Cells("AC47").Value = dt.Rows(0).Item("AffLotsTo")
            ws.Cells("P48").Value = dt.Rows(0).Item("BasisOfID")
            If dt.Rows(0).Item("NeceShipOutLots") = "No" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "P50", "Q51")
            ElseIf dt.Rows(0).Item("NeceShipOutLots") = "Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "S50", "T51")
            End If
            ws.Cells("AF50").Value = Format(dt.Rows(0).Item("DateIssued"), "yyyy-MM-dd")
            If dt.Rows(0).Item("LotSlip") = True Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "P52", "Q52")
            End If
            If dt.Rows(0).Item("WorkRecord") = True Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "S52", "U52")
            End If
            If dt.Rows(0).Item("PMRecord") = True Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "W52", "Y52")
            End If
            If dt.Rows(0).Item("InspectionRecord") = True Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA52", "AD52")
            End If
            If dt.Rows(0).Item("DefectAnalysis") = True Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AF52", "AJ52")
            End If
            ws.Cells("P53").Value = dt.Rows(0).Item("OtherDocsAttached")
            ws.Cells("AO48").Value = dt.Rows(0).Item("TreatmentInCharge")
            ws.Cells("AQ53").Value = dt.Rows(0).Item("TreatmentInChargeTime")
            If dt.Rows(0).Item("Reliability") = "OK" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V57", "X57")
            ElseIf dt.Rows(0).Item("Reliability") = "NG" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA57", "AC57")
            End If
            ws.Cells("F57").Value = dt.Rows(0).Item("ReliabilityText")
            If dt.Rows(0).Item("Sorting") = "OK" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V58", "X58")
            ElseIf dt.Rows(0).Item("Sorting") = "NG" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA58", "AC58")
            End If
            ws.Cells("G58").Value = dt.Rows(0).Item("SortingN")
            ws.Cells("P58").Value = dt.Rows(0).Item("SortingPN")
            If dt.Rows(0).Item("IDOfOccCause") = "OK" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V59", "X59")
            ElseIf dt.Rows(0).Item("IDOfOccCause") = "NG" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA59", "AC59")
            End If
            ws.Cells("L59").Value = dt.Rows(0).Item("IDOfOccCauseText")
            If dt.Rows(0).Item("LiftBanLabel") = "OK" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V60", "X60")
            ElseIf dt.Rows(0).Item("LiftBanLabel") = "NG" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA60", "AC60")
            End If
            ws.Cells("I60").Value = dt.Rows(0).Item("LiftBanLabelText")
            If dt.Rows(0).Item("LotJudgement") = "Proceed" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "M61", "T62")
            ElseIf dt.Rows(0).Item("LotJudgement") = "Lot Out" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "U61", "AC62")
            End If
            ws.Cells("AE59").Value = dt.Rows(0).Item("PRInCharge")
            If dt.Rows(0).Item("PRInChargeTime").ToString <> "" Then
                ws.Cells("AG62").Value = Format(dt.Rows(0).Item("PRInChargeTime"), "yyyy-MM-dd HH:mm:ss")
            End If
            ws.Cells("AJ59").Value = dt.Rows(0).Item("QCInCharge")
            If dt.Rows(0).Item("QCInChargeTime").ToString <> "" Then
                ws.Cells("AL62").Value = Format(dt.Rows(0).Item("QCInChargeTime"), "yyyy-MM-dd HH:mm:ss")
            End If
            ws.Cells("AO59").Value = dt.Rows(0).Item("QCManager")
            If dt.Rows(0).Item("QCManagerTime").ToString <> "" Then
                ws.Cells("AQ62").Value = Format(dt.Rows(0).Item("QCManagerTime"), "yyyy-MM-dd HH:mm:ss")
            End If
        End Using
        Using cmd = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            'PRINT DATA USING GEMBOX

            Dim startRow As Integer = 31
            Dim templateStart As Integer = 31
            Dim templateEnd As Integer = 44
            Dim templateHeight As Integer = templateEnd - templateStart + 1

            Dim dataCount As Integer = dt.Rows.Count

            If dataCount > templateHeight Then
                Dim extraSets As Integer = Math.Ceiling(dataCount / templateHeight) - 1

                Dim templateRow As Integer = 31 ' IMPORTANT FIX

                For i As Integer = 1 To extraSets
                    ws.Rows(templateEnd + 1).InsertCopy(templateHeight, ws.Rows(templateRow))
                    templateEnd += templateHeight
                Next
            End If



            '  LOOP ALL DATA (NO LIMIT)
            For i = 0 To dt.Rows.Count - 1
                Dim r As Integer = startRow + i

                If dt.Rows(i).Item("DiscoveryLot") = 0 Then
                    ws.Cells("B" & r).Value = "★"
                Else
                    ws.Cells("B" & r).Value = dt.Rows(i).Item("DiscoveryLot")
                End If

                ws.Cells("D" & r).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                ws.Cells("F" & r).Value = dt.Rows(i).Item("Package")
                ws.Cells("I" & r).Value = dt.Rows(i).Item("DeviceName")
                ws.Cells("O" & r).Value = dt.Rows(i).Item("LotNumber")
                ws.Cells("U" & r).Value = dt.Rows(i).Item("GoodQty")
                ws.Cells("Y" & r).Value = dt.Rows(i).Item("NGQty")

                If dt.Rows(i).Item("HasuuSplit") = "No" Then
                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & r, "AB" & r)
                ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & r, "AD" & r)
                End If

                If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & r, "AF" & r)
                ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & r, "AH" & r)
                End If

                ws.Cells("AI" & r).Value = dt.Rows(i).Item("HasuuGoodQty")
                ws.Cells("AL" & r).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                ws.Cells("AO" & r).Value = dt.Rows(i).Item("Remarks")
            Next
            'For i = 0 To dt.Rows.Count - 1
            '    If dt.Rows(i).Item("DiscoveryLot") = 0 Then
            '        ws.Cells("B" & (31 + i)).Value = "★"
            '    Else
            '        ws.Cells("B" & (31 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
            '    End If
            '    ws.Cells("D" & (31 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
            '    ws.Cells("F" & (31 + i)).Value = dt.Rows(i).Item("Package")
            '    ws.Cells("I" & (31 + i)).Value = dt.Rows(i).Item("DeviceName")
            '    ws.Cells("O" & (31 + i)).Value = dt.Rows(i).Item("LotNumber")
            '    ws.Cells("U" & (31 + i)).Value = dt.Rows(i).Item("GoodQty")
            '    ws.Cells("Y" & (31 + i)).Value = dt.Rows(i).Item("NGQty")
            '    If dt.Rows(i).Item("HasuuSplit") = "No" Then
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (31 + i), "AB" & (31 + i))
            '    ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (31 + i), "AD" & (31 + i))
            '    End If
            '    If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (31 + i), "AF" & (31 + i))
            '    ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (31 + i), "AH" & (31 + i))
            '    End If
            '    ws.Cells("AI" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
            '    ws.Cells("AL" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
            '    ws.Cells("AO" & (31 + i)).Value = dt.Rows(i).Item("Remarks")
            'Next
        End Using
        Dim response As HttpResponse = Me.Response
        Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
        wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
    End Sub

    'revise by 13486
    Protected Sub btnEndTreatment_Click(sender As Object, e As EventArgs) Handles btnEndTreatment.Click

        '--- Validate AQI3 (4M Analysis) ---
        Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))

            Dim dt As New DataTable()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using


            If dt.Rows.Count = 0 Then
                'No record found
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M Analysis not yet done.')", True)
                Exit Sub
            End If

            Dim qcMgr As String = ""
            If dt.Columns.Contains("QCMgr") Then
                qcMgr = Convert.ToString(dt.Rows(0)("QCMgr"))
            End If

            'If you want to proceed even if blank, DO NOT Exit Sub
            If qcMgr = "" Then
                'warning only (optional)
                'ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M Signatories not yet done, but proceeding.')", True)
            End If
        End Using


        '--- Validate AQI2 (Lot Treatment) ---
        Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))

            Dim dt As New DataTable()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

            If dt.Rows.Count = 0 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment not yet done.')", True)
                Exit Sub
            End If

            'Disregard QCInCharge (do not check it at all)
            'Require only QCManager (NULL-safe)
            Dim qcManager As String = Convert.ToString(dt.Rows(0)("QCManager"))
            If qcManager = "" Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment Signatories not yet done.')", True)
                Exit Sub
            End If
        End Using


        '--- Authorization ---
        Dim role As String = Convert.ToString(Session("ERole"))

        'If QC Incharge should be allowed to click End Treatment, add it here:
        If role = "PI" OrElse role = "PDD" OrElse role = "GL" OrElse role = "QC" OrElse role = "QCM" Then

            Using cmd = New SqlCommand("dbo.spUpdateAQIStatus", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "QC Final Approval")
                cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))

                Dim dt As New DataTable()
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            Response.Redirect("~\Dashboard.aspx")

        Else
            BootstrapAlert(lblAlarm, "Error : You dont have access to do this.", BootstrapAlertType.Danger, True)
            ScriptManager.RegisterClientScriptBlock(Me, Page.GetType(), "script",
            "window.setTimeout(function() { document.getElementById('" & lblAlarm.ClientID & "').style.display = 'none' },3000);", True)
        End If

    End Sub

    'Protected Sub btnEndTreatment_Click(sender As Object, e As EventArgs) Handles btnEndTreatment.Click
    '    Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '        Dim da = New SqlDataAdapter(cmd)
    '        Dim dt = New DataTable
    '        da.Fill(dt)
    '        If dt.Rows.Count > 0 Then

    '            If dt.Rows(0).Item("QCMgr").ToString = "" Then
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M Signatories not yet done.')", True)
    '                Exit Sub
    '            End If
    '        Else
    '            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M Analysis not yet done.')", True)
    '            Exit Sub
    '        End If
    '    End Using
    '    Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '        Dim da = New SqlDataAdapter(cmd)
    '        Dim dt = New DataTable
    '        da.Fill(dt)
    '        If dt.Rows.Count > 0 Then

    '            If dt.Rows(0).Item("QCManager").ToString = "" Then
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment Signatories not yet done.')", True)
    '                Exit Sub
    '            End If
    '        Else
    '            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment not yet done.')", True)
    '            Exit Sub
    '        End If
    '    End Using
    '    If Session("ERole").ToString = "PI" Or Session("ERole").ToString = "PDD" Or Session("ERole").ToString = "GL" Then

    '        Using cmd = New SqlCommand("dbo.spUpdateAQIStatus", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@IsActive", True)
    '            cmd.Parameters.AddWithValue("@AQIStatus", "QC Final Approval")
    '            cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '        End Using
    '        Response.Redirect("~\Dashboard.aspx")
    '    Else
    '        BootstrapAlert(lblAlarm, "Error : You dont have access to do this.", BootstrapAlertType.Danger, True)
    '        ScriptManager.RegisterClientScriptBlock(Me, Page.GetType, "script", "window.setTimeout(function() { document.getElementById('" & lblAlarm.ClientID & "').style.display = 'none' },3000);", True)
    '    End If

    'End Sub
    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ModalPopupExtender4.Show()
    End Sub
    Protected Sub btnCancelEdit_Click(sender As Object, e As EventArgs) Handles btnCancelEdit.Click
        'lblLotNo.Text = Nothing
        'lblMachineNo.Text = Nothing
        'lblProcess.Text = Nothing
        ModalPopupExtender4.Hide()
    End Sub
    Protected Sub btnSearchLot_Click(sender As Object, e As EventArgs) Handles btnSearchLot.Click
        ' Check + Lots input
        If txtPlusLots.Text Is Nothing Or txtPlusLots.Text.Trim() = "" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please input + Lots')", True)
            Exit Sub
        End If

        ' Validate that it does NOT contain + or -
        If txtPlusLots.Text.Contains("+") Or txtPlusLots.Text.Contains("-") Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please enter numbers only without + or - sign in + Lots')", True)
            Exit Sub
        End If

        ' Check - Lots input
        If txtMinusLots.Text Is Nothing Or txtMinusLots.Text.Trim() = "" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please input - Lots')", True)
            Exit Sub
        End If

        ' Validate that it does NOT contain + or -
        If txtMinusLots.Text.Contains("+") Or txtMinusLots.Text.Contains("-") Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please enter numbers only without + or - sign in - Lots')", True)
            Exit Sub
        End If

        Using cmd = New SqlCommand("dbo.spGetFeedbackLots2", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@MachineNo", lblMachineNo.Text)
            cmd.Parameters.AddWithValue("@Assylotno", lblLotNo.Text)
            cmd.Parameters.AddWithValue("@ProcessName", lblProcess.Text)
            cmd.Parameters.AddWithValue("@Plus", txtPlusLots.Text)
            cmd.Parameters.AddWithValue("@Minus", txtMinusLots.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            dgvAffectedLotsInMachine.DataSource = dt
            dgvAffectedLotsInMachine.DataBind()
            dgvAffectedLotsInMachine.Rows(CInt(txtMinusLots.Text)).BackColor = System.Drawing.Color.Yellow
        End Using
        ModalPopupExtender4.Show()
    End Sub

    Protected Sub btnSaveEdit_Click(sender As Object, e As EventArgs) Handles btnSaveEdit.Click
        Dim DiscoveryNumber As Integer = CInt(txtMinusLots.Text) * -1
        Using cmd = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            Dim maxRowCount As Integer = dt.Rows.Count - 1
            For j = 0 To dgvAffectedLotsInMachine.Rows.Count - 1
                Dim needInsert As Boolean = True
                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i).Item("LotNumber") = dgvAffectedLotsInMachine.Rows(j).Cells(2).Text Then
                        needInsert = False
                    End If
                    If needInsert = False Then
                        Exit For
                    End If
                    If i = dt.Rows.Count - 1 Then
                        Using cmd1 = New SqlCommand("dbo.spInsertLOTR", AQIconn)
                            cmd1.CommandType = CommandType.StoredProcedure
                            cmd1.Parameters.AddWithValue("@AddedBy", Session("FirstName") & " " & Session("LastName"))
                            cmd1.Parameters.AddWithValue("@DateAdded", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
                            cmd1.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                            cmd1.Parameters.AddWithValue("@PDDate", dgvAffectedLotsInMachine.Rows(j).Cells(7).Text)
                            cmd1.Parameters.AddWithValue("@Package", dgvAffectedLotsInMachine.Rows(j).Cells(3).Text)
                            cmd1.Parameters.AddWithValue("@DeviceName", dgvAffectedLotsInMachine.Rows(j).Cells(4).Text)
                            cmd1.Parameters.AddWithValue("@LotNumber", dgvAffectedLotsInMachine.Rows(j).Cells(2).Text)
                            cmd1.Parameters.AddWithValue("@MachineNo", dgvAffectedLotsInMachine.Rows(j).Cells(0).Text)
                            cmd1.Parameters.AddWithValue("@WProcess", dgvAffectedLotsInMachine.Rows(j).Cells(1).Text)
                            cmd1.Parameters.AddWithValue("@DiscoveryLot", DiscoveryNumber)
                            Dim da1 = New SqlDataAdapter(cmd1)
                            Dim dt1 = New DataTable
                            da1.Fill(dt1)
                        End Using
                    End If
                Next
                DiscoveryNumber += 1
            Next
            Response.Redirect("~\LotTreatmentResult.aspx")
        End Using
    End Sub
    Protected Sub btnForSignLotTreatment_Click(sender As Object, e As EventArgs) Handles btnForSignLotTreatment.Click
        Using cmd = New SqlCommand("dbo.spUpdateAQI2ForSign", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            cmd.Parameters.AddWithValue("@ForSignatory", "True")
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
        End Using
    End Sub

    Protected Sub btnView2_Click(sender As Object, e As EventArgs) Handles btnView2.Click
        SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
        Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 3rd Page.xlsx"))
        Dim ws As ExcelWorksheet
        'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
        'PAGE 3
        ws = wb.Worksheets(0)
        Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@IsActive", True)
            cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            'PRINT DATA USING GEMBOX
            ws.Cells("AO10").Value = dt.Rows(0).Item("IssuedBy")
            ws.Cells("AQ13").Value = Format(dt.Rows(0).Item("DateAdded"), "yyyy-MM-dd HH:mm:ss")
            ws.Cells("E5").Value = dt.Rows(0).Item("ControlNumber")
            ws.Cells("M7").Value = dt.Rows(0).Item("DPDivDept")
            ws.Cells("S7").Value = dt.Rows(0).Item("DPSection")
            ws.Cells("Y7").Value = dt.Rows(0).Item("DPProcess")
            ws.Cells("AD7").Value = dt.Rows(0).Item("DPMachine")
            ws.Cells("AI7").Value = Format(dt.Rows(0).Item("DateAdded"), "yyyy-MM-dd HH:mm:ss")
            ws.Cells("M8").Value = dt.Rows(0).Item("FPDivDept")
            ws.Cells("S8").Value = dt.Rows(0).Item("FPSection")
            ws.Cells("Y8").Value = dt.Rows(0).Item("FPProcess")
            ws.Cells("AD8").Value = dt.Rows(0).Item("FPMachine")
            ws.Cells("AI8").Value = Format(dt.Rows(0).Item("FeedbackTime"), "yyyy-MM-dd HH:mm:ss")
            If dt.Rows(0).Item("Andon") = "Yes" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AL4", "AM4")
            Else
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AO4", "AP4")
            End If
            ws.Cells("AE5").Value = dt.Rows(0).Item("AndonPerson1")
            ws.Cells("AH5").Value = dt.Rows(0).Item("AndonPerson2")
            ws.Cells("AK5").Value = dt.Rows(0).Item("AndonPerson3")
            ws.Cells("AN5").Value = dt.Rows(0).Item("AndonPerson4")
            ws.Cells("AQ5").Value = dt.Rows(0).Item("AndonPerson5")
            ws.Cells("D10").Value = dt.Rows(0).Item("OCCase")
            ws.Cells("O16").Value = dt.Rows(0).Item("CondAndTrend")
            If dt.Rows(0).Item("OccurenceTrend") = "Found" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "U18", "V18")
            Else
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "X18", "Z18")
            End If
            ws.Cells("AC18").Value = dt.Rows(0).Item("OccurenceTrendText")
            ws.Cells("AB10").Value = Format(dt.Rows(0).Item("OccDate"), "yyyy-MM-dd")
            ws.Cells("H16").Value = dt.Rows(0).Item("ORPn")
            ws.Cells("L16").Value = dt.Rows(0).Item("ORN")
            ws.Cells("J18").Value = (CInt(dt.Rows(0).Item("ORPn")) / CInt(dt.Rows(0).Item("ORN"))) * 100
            ws.Cells("D13").Value = dt.Rows(0).Item("Package")
            ws.Cells("O13").Value = dt.Rows(0).Item("Device")
            ws.Cells("AB13").Value = dt.Rows(0).Item("LotNumber")
            ws.Cells("AO15").Value = dt.Rows(0).Item("ProcessIncharge")
            ws.Cells("AQ18").Value = Format(dt.Rows(0).Item("ProcessInchargeTime"), "yyyy-MM-dd HH:mm:ss")
            If dt.Rows(0).Item("DefectMode") = "Critical" Then
                ws.Cells("C22").Value = "✓"
            ElseIf dt.Rows(0).Item("DefectMode") = "Major" Then
                ws.Cells("G22").Value = "✓"
            ElseIf dt.Rows(0).Item("DefectMode") = "Minor" Then
                ws.Cells("K22").Value = "✓"
            ElseIf dt.Rows(0).Item("DefectMode") = "Shameful" Then
                ws.Cells("C22").Value = "✓"
            End If
            If dt.Rows(0).Item("InvOnAffLot") = "Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "D25", "E25")
            ElseIf dt.Rows(0).Item("InvOnAffLot") = "No Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I25", "K25")
            End If
            If dt.Rows(0).Item("LT100PercentInsp") = True Then
                ws.Cells("N22").Value = "✓"
            Else
                ws.Cells("N22").Value = ""
            End If
            If dt.Rows(0).Item("LTXray") = True Then
                ws.Cells("R22").Value = "✓"
            Else
                ws.Cells("R22").Value = ""
            End If
            If dt.Rows(0).Item("LTEpinSorting") = True Then
                ws.Cells("V22").Value = "✓"
            Else
                ws.Cells("V22").Value = ""
            End If
            If dt.Rows(0).Item("LTLotSplit") = True Then
                ws.Cells("AA22").Value = "✓"
            Else
                ws.Cells("AA22").Value = ""
            End If
            If dt.Rows(0).Item("LTQAT") = True Then
                ws.Cells("N23").Value = "✓"
            Else
                ws.Cells("N23").Value = ""
            End If
            If dt.Rows(0).Item("LT100PercentReflow") = True Then
                ws.Cells("R23").Value = "✓"
            Else
                ws.Cells("R23").Value = ""
            End If
            If dt.Rows(0).Item("LT100PercentRetest") = True Then
                ws.Cells("V23").Value = "✓"
            Else
                ws.Cells("V23").Value = ""
            End If
            If dt.Rows(0).Item("LTLotOut") = True Then
                ws.Cells("AA23").Value = "✓"
            Else
                ws.Cells("AA23").Value = ""
            End If
            If dt.Rows(0).Item("LTOther1") = True Then
                ws.Cells("N24").Value = "✓"
            Else
                ws.Cells("N24").Value = ""
            End If
            ws.Cells("R24").Value = dt.Rows(0).Item("LTOther1Text")
            If dt.Rows(0).Item("LTOther2") = True Then
                ws.Cells("N25").Value = "✓"
            Else
                ws.Cells("N25").Value = ""
            End If
            ws.Cells("R25").Value = dt.Rows(0).Item("LTOther2Text")
            If dt.Rows(0).Item("TAPMRequest") = True Then
                ws.Cells("AD22").Value = "✓"
            Else
                ws.Cells("AD22").Value = ""
            End If
            If dt.Rows(0).Item("TABanLabelIssue") = True Then
                ws.Cells("AI22").Value = "✓"
            Else
                ws.Cells("AI22").Value = ""
            End If
            If dt.Rows(0).Item("TAMachineStop") = True Then
                ws.Cells("AD23").Value = "✓"
            Else
                ws.Cells("AD23").Value = ""
            End If
            If dt.Rows(0).Item("TAShipmentBand") = True Then
                ws.Cells("AI23").Value = "✓"
            Else
                ws.Cells("AI23").Value = ""
            End If
            If dt.Rows(0).Item("TAOther") = True Then
                ws.Cells("AD24").Value = "✓"
            Else
                ws.Cells("AD24").Value = ""
            End If
            ws.Cells("AF25").Value = dt.Rows(0).Item("TAOtherText")
            ws.Cells("AO22").Value = dt.Rows(0).Item("InstructedBy")
            ws.Cells("AQ25").Value = Format(dt.Rows(0).Item("InstructedByTime"), "yyyy-MM-dd HH:mm:ss")
        End Using
        Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count = 0 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill up 4M Analysis before viewing')", True)
                Exit Sub
            End If
            'PRINT DATA USING GEMBOX
            ws.Cells("B30").Value = dt.Rows(0).Item("OccCause")
            If dt.Rows(0).Item("OccCauseAnnexDoc") = "None" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "F36", "G36")
            ElseIf dt.Rows(0).Item("OccCauseAnnexDoc") = "Yes" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I36", "I36")
            End If
            ws.Cells("L36").Value = dt.Rows(0).Item("OccCauseNo1")
            ws.Cells("Q36").Value = dt.Rows(0).Item("OccCauseNo2")
            ws.Cells("U30").Value = dt.Rows(0).Item("CountOccCause")
            If dt.Rows(0).Item("CountOccCauseAnnexDoc") = "With" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG36", "AH36")
            ElseIf dt.Rows(0).Item("CountOccCauseAnnexDoc") = "Without" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AJ36", "AL36")
            End If
            ws.Cells("B38").Value = dt.Rows(0).Item("OutCause")
            If dt.Rows(0).Item("OutCauseAnnexDoc") = "None" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "F44", "G44")
            ElseIf dt.Rows(0).Item("OutCauseAnnexDoc") = "Yes" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I44", "I44")
            End If
            ws.Cells("L44").Value = dt.Rows(0).Item("OutCauseNo1")
            ws.Cells("Q44").Value = dt.Rows(0).Item("OutCauseNo1")
            ws.Cells("U38").Value = dt.Rows(0).Item("CountOutCause")
            If dt.Rows(0).Item("CountOutCauseAnnexDoc") = "With" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG44", "AH44")
            ElseIf dt.Rows(0).Item("CountOutCauseAnnexDoc") = "Without" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AJ44", "AL44")
            End If
            ws.Cells("AN30").Value = dt.Rows(0).Item("Incharge1")
            ws.Cells("AQ30").Value = dt.Rows(0).Item("Deadline1")
            ws.Cells("AN38").Value = dt.Rows(0).Item("Incharge2")
            ws.Cells("AQ38").Value = dt.Rows(0).Item("Deadline2")
            ws.Cells("E47").Value = dt.Rows(0).Item("OccCauseMan")
            ws.Cells("E48").Value = dt.Rows(0).Item("OccCauseMachine")
            ws.Cells("F49").Value = dt.Rows(0).Item("OccCauseMethod")
            ws.Cells("E50").Value = dt.Rows(0).Item("OccCauseMaterial")
            ws.Cells("M47").Value = dt.Rows(0).Item("OutCauseMan")
            ws.Cells("M48").Value = dt.Rows(0).Item("OutCauseMachine")
            ws.Cells("N49").Value = dt.Rows(0).Item("OutCauseMethod")
            ws.Cells("M50").Value = dt.Rows(0).Item("OutCauseMaterial")
            If dt.Rows(0).Item("EffectConfirmation") = "Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "J52", "K52")
            ElseIf dt.Rows(0).Item("EffectConfirmation") = "No Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "N52", "Q52")
            End If
            ws.Cells("C54").Value = dt.Rows(0).Item("DetailOfImp")
            ws.Cells("S54").Value = dt.Rows(0).Item("ConfirmResult")
            ws.Cells("AK53").Value = dt.Rows(0).Item("DateDone")
            ws.Cells("AN53").Value = dt.Rows(0).Item("InCharge")
            If dt.Rows(0).Item("Judgement") = "Passed" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AQ53", "AS54")
            ElseIf dt.Rows(0).Item("Judgement") = "Failed" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AQ55", "AS56")
            End If
            If dt.Rows(0).Item("EffCheckLongRun") = "Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I58", "J59")
            ElseIf dt.Rows(0).Item("EffCheckLongRun") = "No Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "L58", "N59")
            End If
            If dt.Rows(0).Item("Standardization") = "Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I60", "J61")
            ElseIf dt.Rows(0).Item("Standardization") = "No Need" Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "L60", "N61")
            End If
            ws.Cells("P60").Value = dt.Rows(0).Item("PMTESecMgr")
            ws.Cells("R63").Value = dt.Rows(0).Item("PMTESecMgrTime")
            ws.Cells("U60").Value = dt.Rows(0).Item("PMTEDeptMgr")
            ws.Cells("W63").Value = dt.Rows(0).Item("PMTEDeptMgrTime")
            ws.Cells("Z60").Value = dt.Rows(0).Item("PDPRIncharge")
            ws.Cells("AB63").Value = dt.Rows(0).Item("PDPRInchargeTime")
            ws.Cells("AE60").Value = dt.Rows(0).Item("PDDeptMgr")
            ws.Cells("AG63").Value = dt.Rows(0).Item("PDDeptMgrTime")
            ws.Cells("AJ60").Value = dt.Rows(0).Item("QCIncharge")
            ws.Cells("AL63").Value = dt.Rows(0).Item("QCInchargeTime")
            ws.Cells("AO60").Value = dt.Rows(0).Item("QCMgr")
            ws.Cells("AQ63").Value = dt.Rows(0).Item("QCMgrTime")
            ws = wb.Worksheets(0)
        End Using
        Dim response As HttpResponse = Me.Response
        Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
        wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
    End Sub

    Protected Sub btnLTRSign_Click(sender As Object, e As EventArgs) Handles btnLTRSign.Click
        Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count > 0 Then

                If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                    If dt.Rows(0).Item("QCManager").ToString = "" Or dt.Rows(0).Item("PRInCharge").ToString = "" Or dt.Rows(0).Item("QCInCharge").ToString = "" Then
                        Response.Redirect("~\LotTreatmentConfirmation.aspx")
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is finished.')", True)
                    End If
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is not yet done.')", True)
                End If
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up Lot Treatment first.')", True)
            End If
        End Using
    End Sub

    Protected Sub btn4mSign_Click(sender As Object, e As EventArgs) Handles btn4mSign.Click
        Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count > 0 Then

                If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                    'If dt.Rows(0).Item("QCMgr").ToString = "" Or dt.Rows(0).Item("QCIncharge").ToString = "" Or dt.Rows(0).Item("PDDeptMgr").ToString = "" Or dt.Rows(0).Item("PDPRIncharge").ToString = "" Or dt.Rows(0).Item("PMTESecMgr").ToString = "" Or dt.Rows(0).Item("PMTEDeptMgr").ToString = "" Then
                    If dt.Rows(0).Item("PDDeptMgr").ToString = "" Or dt.Rows(0).Item("PDPRIncharge").ToString = "" Or dt.Rows(0).Item("PMTESecMgr").ToString = "" Or dt.Rows(0).Item("PMTEDeptMgr").ToString = "" Then
                        Response.Redirect("~\FourMConfirmation.aspx")
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M Analysis is finished.')", True)
                    End If
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M analysis is not yet done.')", True)
                End If
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up 4M Analysis first.')", True)
            End If
        End Using
    End Sub

    Protected Sub btnForSign4M_Click(sender As Object, e As EventArgs) Handles btnForSign4M.Click
        ''>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        Using cmd = New SqlCommand("dbo.spUpdateAQI3ForSign", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            cmd.Parameters.AddWithValue("@ForSignatory", "True")
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count > 0 Then
                If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is already done : For signatory')", True)
                    Exit Sub
                End If
            End If
        End Using
    End Sub

    'BOOTSRAP
    Public Enum BootstrapAlertType
        Plain
        Success
        Information
        Warning
        Danger
        Primary
    End Enum
    Public Shared Sub BootstrapAlert(MsgLabel As Label, Message As String, Optional MessageType As BootstrapAlertType = BootstrapAlertType.Plain,
                                     Optional Dismissable As Boolean = False)
        Dim style, icon As String
        Select Case MessageType
            Case BootstrapAlertType.Plain
                style = "default"
                icon = ""
            Case BootstrapAlertType.Success
                style = "success"
                icon = "check"
            Case BootstrapAlertType.Information
                style = "info"
                icon = "info-circle"
            Case BootstrapAlertType.Warning
                style = "warning"
                icon = "warning"
            Case BootstrapAlertType.Danger
                style = "danger"
                icon = "remove"
            Case BootstrapAlertType.Primary
                style = "primary"
                icon = "info"
        End Select

        If (Not MsgLabel.Page.IsPostBack Or MsgLabel.Page.IsPostBack) And Message = Nothing Then
            MsgLabel.Visible = False
        Else
            MsgLabel.Visible = True
            MsgLabel.CssClass = "alert alert-" & style & If(Dismissable = True, " alert-dismissible fade in font2", "")
            MsgLabel.Text = "<i class='fa fa-" & icon & "'></i>" & Message
            MsgLabel.Focus()
            Message = ""
        End If
    End Sub



    Protected Sub btnopenother1_Click(sender As Object, e As EventArgs) Handles btnopenother1.Click

        If File.Exists(otherDocs1columcont) Then
            ''>>>>>>>>>>>>>>>>>>>>>>>OPENING FILE FROM GIVEN DIRECTORY 1
            ''Process.Start(otherDocs1columcont)

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(otherDocs1columcont))
            Response.WriteFile(otherDocs1columcont)
            Response.End()



        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub
    Protected Sub btnopenother2_Click(sender As Object, e As EventArgs) Handles btnopenother2.Click

        If File.Exists(otherDocs2columcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(otherDocs2columcont))
            Response.WriteFile(otherDocs2columcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub

    Protected Sub btnopenother3_Click(sender As Object, e As EventArgs) Handles btnopenother3.Click
        If File.Exists(otherDocs3columcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(otherDocs3columcont))
            Response.WriteFile(otherDocs3columcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub

    Protected Sub btnopenother4_Click(sender As Object, e As EventArgs) Handles btnopenother4.Click
        If File.Exists(otherDocs4columcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(otherDocs4columcont))
            Response.WriteFile(otherDocs4columcont)
            Response.End()
        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub

    Protected Sub btnopenother5_Click(sender As Object, e As EventArgs) Handles btnopenother5.Click
        If File.Exists(otherDocs5columcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(otherDocs5columcont))
            Response.WriteFile(otherDocs5columcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub
    Protected Sub btnRDA_Click(sender As Object, e As EventArgs) Handles btnRDA.Click
        If File.Exists(RecordDACDcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(RecordDACDcolumcont))
            Response.WriteFile(RecordDACDcolumcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub

    Private Sub btnReliability_Click(sender As Object, e As EventArgs) Handles btnReliability.Click
        ''ADDED BY VINCENT NOV 2022
        If File.Exists(ReliabDACDcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(ReliabDACDcolumcont))
            Response.WriteFile(ReliabDACDcolumcont)
            Response.End()


        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender2.Show()
    End Sub
    Private Sub MessageBox(ByVal msg As String)
        ''added by vincent nov 2022
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine &
               "window.alert('" + msg + "')</script>"
        Page.Controls.Add(lbl)
    End Sub


    Protected Sub btnfuOccC_Click(sender As Object, e As EventArgs) Handles btnfuOccC.Click
        ''ADDED BYVINCENT 2022
        If File.Exists(fuOccCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuOccCcolumcont))
            Response.WriteFile(fuOccCcolumcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender3.Show()
    End Sub

    Protected Sub btnfuCOccC_Click(sender As Object, e As EventArgs) Handles btnfuCOccC.Click
        ''ADDED BY VINCENT NOV 2022
        If File.Exists(fuCOccCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuCOccCcolumcont))
            Response.WriteFile(fuCOccCcolumcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender3.Show()
    End Sub

    Protected Sub btnfuOutC_Click(sender As Object, e As EventArgs) Handles btnfuOutC.Click
        ''ADDED BY VINCENT NOV 2022
        If File.Exists(fuOutCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuOutCcolumcont))
            Response.WriteFile(fuOutCcolumcont)
            Response.End()



        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender3.Show()
    End Sub

    Protected Sub btnfuCOutC_Click(sender As Object, e As EventArgs) Handles btnfuCOutC.Click
        ''ADDED BY VINCENT NOV 2022
        If File.Exists(fuCOutCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuCOutCcolumcont))
            Response.WriteFile(fuCOutCcolumcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
        ModalPopupExtender3.Show()
    End Sub

    Protected Sub modalLOTR_Load(sender As Object, e As EventArgs) Handles modalLOTR.Load

        'txtDateIssued.Text = DateTime.Today.ToString("yyyy-MM-dd") '' value will always be today :>
        ''modified by vincent nov 2022
        AQIconn.Open()

        Using cmd As New SqlCommand("select * from AQI2 where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)



            If dt.Rows.Count > 0 Then


                idlabel.Text = dt.Rows(0).Item("ID")

                Dim id1 As String
                Dim aqid1 As String

                If dt.Rows.Count > 0 Then

                    id1 = dt.Rows(0).Item("ID")
                    aqid1 = dt.Rows(0).Item("AQI1ID")

                    If aqid1 = Session("AQI1ID") And id1 = idlabel.Text Then


                        If dt.Rows.Count > 0 Then

                            otherDocs1columcont = dt.Rows(0).Item("Others1Doc")
                            otherDocs2columcont = dt.Rows(0).Item("Others2Doc")
                            otherDocs3columcont = dt.Rows(0).Item("Others3Doc")
                            otherDocs4columcont = dt.Rows(0).Item("Others4Doc")
                            otherDocs5columcont = dt.Rows(0).Item("Others5Doc")

                            RecordDACDcolumcont = dt.Rows(0).Item("RecordingDocumentAttached")
                            ReliabDACDcolumcont = dt.Rows(0).Item("ReliabilityDucumentAttached")
                            cmd.ExecuteNonQuery()


                            If File.Exists(otherDocs1columcont) Then
                                btnopenother1.BackColor = Drawing.Color.Green
                                btnopenother1.Text = "View File"
                            Else
                                btnopenother1.BackColor = Drawing.Color.Red
                                btnopenother1.Text = "No File"
                            End If

                            If File.Exists(otherDocs2columcont) Then
                                btnopenother2.BackColor = Drawing.Color.Green
                                btnopenother2.Text = "View File"
                            Else
                                btnopenother2.BackColor = Drawing.Color.Red
                                btnopenother2.Text = "No File"
                            End If

                            If File.Exists(otherDocs3columcont) Then

                                btnopenother3.BackColor = Drawing.Color.Green
                                btnopenother3.Text = "View File"
                            Else
                                btnopenother3.BackColor = Drawing.Color.Red
                                btnopenother3.Text = "No File"
                            End If


                            If File.Exists(otherDocs4columcont) Then

                                btnopenother4.BackColor = Drawing.Color.Green
                                btnopenother4.Text = "View File"
                            Else
                                btnopenother4.BackColor = Drawing.Color.Red
                                btnopenother4.Text = "No File"
                            End If

                            If File.Exists(otherDocs5columcont) Then

                                btnopenother5.BackColor = Drawing.Color.Green
                                btnopenother5.Text = "View File"
                            Else
                                btnopenother5.BackColor = Drawing.Color.Red
                                btnopenother5.Text = "No File"
                            End If


                            If File.Exists(RecordDACDcolumcont) Then

                                btnRDA.BackColor = Drawing.Color.Green
                                btnRDA.Text = "View File"
                            Else
                                btnRDA.BackColor = Drawing.Color.Red
                                btnRDA.Text = "No File"
                            End If

                            If File.Exists(ReliabDACDcolumcont) Then

                                btnReliability.BackColor = Drawing.Color.Green
                                btnReliability.Text = "View File"
                            Else
                                btnReliability.BackColor = Drawing.Color.Red
                                btnReliability.Text = "No File"
                            End If

                        Else

                            If File.Exists(otherDocs1columcont) Then
                                btnopenother1.BackColor = Drawing.Color.Green
                                btnopenother1.Text = "View File"
                            Else
                                btnopenother1.BackColor = Drawing.Color.Red
                                btnopenother1.Text = "No File"
                            End If

                            If File.Exists(otherDocs2columcont) Then

                                btnopenother2.BackColor = Drawing.Color.Green
                                btnopenother2.Text = "View File"
                            Else
                                btnopenother2.BackColor = Drawing.Color.Red
                                btnopenother2.Text = "No File"
                            End If

                            If File.Exists(otherDocs3columcont) Then

                                btnopenother3.BackColor = Drawing.Color.Green
                                btnopenother3.Text = "View File"
                            Else
                                btnopenother3.BackColor = Drawing.Color.Red
                                btnopenother3.Text = "No File"
                            End If


                            If File.Exists(otherDocs4columcont) Then

                                btnopenother4.BackColor = Drawing.Color.Green
                                btnopenother4.Text = "View File"
                            Else
                                btnopenother4.BackColor = Drawing.Color.Red
                                btnopenother4.Text = "No File"
                            End If

                            If File.Exists(otherDocs5columcont) Then

                                btnopenother5.BackColor = Drawing.Color.Green
                                btnopenother5.Text = "View File"
                            Else
                                btnopenother5.BackColor = Drawing.Color.Red
                                btnopenother5.Text = "No File"
                            End If


                            If File.Exists(RecordDACDcolumcont) Then

                                btnRDA.BackColor = Drawing.Color.Green
                                btnRDA.Text = "View File"
                            Else
                                btnRDA.BackColor = Drawing.Color.Red
                                btnRDA.Text = "No File"
                            End If

                            If File.Exists(ReliabDACDcolumcont) Then

                                btnReliability.BackColor = Drawing.Color.Green
                                btnReliability.Text = "View File"
                            Else
                                btnReliability.BackColor = Drawing.Color.Red
                                btnReliability.Text = "No File"
                            End If

                        End If
                    End If
                End If
            End If
            AQIconn.Close()

        End Using
    End Sub


    Protected Sub modalDCC_Load(sender As Object, e As EventArgs) Handles modalDCC.Load



        'txtDeadlineOccCause.Text = DateTime.Today.ToString("yyyy-MM-dd")
        'txtDeadlineOutFlow.Text = DateTime.Today.ToString("yyyy-MM-dd") '' value will always be today :>
        'txtDateDoneEffect.Text = DateTime.Today.ToString("yyyy-MM-dd")

        ''added by vincent dec 2022
        ''buttons for viewing uploaded files
        AQIconn.Open()

        Using cmd = New SqlCommand("select * from AQI3 where AQI1ID= '" & Session("AQI1ID") & "'", AQIconn)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)

            If dt.Rows.Count > 0 Then


                idlabel0.Text = dt.Rows(0).Item("ID")

                Dim id2 As String
                Dim aqid2 As String

                If dt.Rows.Count > 0 Then

                    id2 = dt.Rows(0).Item("ID")
                    aqid2 = dt.Rows(0).Item("AQI1ID")

                    If aqid2 = Session("AQI1ID") And id2 = idlabel0.Text Then



                        If dt.Rows.Count > 0 Then

                            fuOccCcolumcont = dt.Rows(0).Item("OccurenceCauseAttached")
                            fuCOccCcolumcont = dt.Rows(0).Item("CountermeasureforOccurenceCauseAttached")
                            fuOutCcolumcont = dt.Rows(0).Item("OutflowCauseAttached")
                            fuCOutCcolumcont = dt.Rows(0).Item("CountermeasureforOutflowCause")
                            fuLotSlipCcolumcont = Convert.ToString(dt.Rows(0)("LotSlipAttached"))
                            fuWorkRecordCcolumcont = Convert.ToString(dt.Rows(0)("WorkRecordAttached"))
                            fuPMRecordCcolumcont = Convert.ToString(dt.Rows(0)("PMRecordAttached"))
                            fuInspRecordCcolumcont = Convert.ToString(dt.Rows(0)("InspRecordAttached"))
                            fuDASheetCcolumcont = Convert.ToString(dt.Rows(0)("DefectAnalysisSheetAttached"))

                            cmd.ExecuteNonQuery()
                            If File.Exists(fuOccCcolumcont) Then
                                btnfuOccC.BackColor = Drawing.Color.Green
                                btnfuOccC.Text = "View File"
                            Else
                                btnfuOccC.BackColor = Drawing.Color.Red
                                btnfuOccC.Text = "No File"
                            End If
                            ''>>>>>>>>>
                            If File.Exists(fuCOccCcolumcont) Then
                                btnfuCOccC.BackColor = Drawing.Color.Green
                                btnfuCOccC.Text = "View File"
                            Else
                                btnfuCOccC.BackColor = Drawing.Color.Red
                                btnfuCOccC.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuOutCcolumcont) Then
                                btnfuOutC.BackColor = Drawing.Color.Green
                                btnfuOutC.Text = "View File"
                            Else
                                btnfuOutC.BackColor = Drawing.Color.Red
                                btnfuOutC.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuCOutCcolumcont) Then
                                btnfuCOutC.BackColor = Drawing.Color.Green
                                btnfuCOutC.Text = "View File"
                            Else
                                btnfuCOutC.BackColor = Drawing.Color.Red
                                btnfuCOutC.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuLotSlipCcolumcont) Then
                                btnLotSlip.BackColor = Drawing.Color.Green
                                btnLotSlip.Text = "View File"
                            Else
                                btnLotSlip.BackColor = Drawing.Color.Red
                                btnLotSlip.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuWorkRecordCcolumcont) Then
                                btnWorkRecord.BackColor = Drawing.Color.Green
                                btnWorkRecord.Text = "View File"
                            Else
                                btnWorkRecord.BackColor = Drawing.Color.Red
                                btnWorkRecord.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuPMRecordCcolumcont) Then
                                btnPMRecords.BackColor = Drawing.Color.Green
                                btnPMRecords.Text = "View File"
                            Else
                                btnPMRecords.BackColor = Drawing.Color.Red
                                btnPMRecords.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuInspRecordCcolumcont) Then
                                btnInspRecord.BackColor = Drawing.Color.Green
                                btnInspRecord.Text = "View File"
                            Else
                                btnInspRecord.BackColor = Drawing.Color.Red
                                btnInspRecord.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuInspRecordCcolumcont) Then
                                btnInspRecord.BackColor = Drawing.Color.Green
                                btnInspRecord.Text = "View File"
                            Else
                                btnInspRecord.BackColor = Drawing.Color.Red
                                btnInspRecord.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuDASheetCcolumcont) Then
                                btnDASheet.BackColor = Drawing.Color.Green
                                btnDASheet.Text = "View File"
                            Else
                                btnDASheet.BackColor = Drawing.Color.Red
                                btnDASheet.Text = "No File"
                            End If


                        Else


                            If File.Exists(fuOccCcolumcont) Then
                                btnfuOccC.BackColor = Drawing.Color.Green
                                btnfuOccC.Text = "View File"
                            Else
                                btnfuOccC.BackColor = Drawing.Color.Red
                                btnfuOccC.Text = "No File"
                            End If
                            ''>>>>>>>>>
                            If File.Exists(fuCOccCcolumcont) Then
                                btnfuCOccC.BackColor = Drawing.Color.Green
                                btnfuCOccC.Text = "View File"
                            Else
                                btnfuCOccC.BackColor = Drawing.Color.Red
                                btnfuCOccC.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuOutCcolumcont) Then
                                btnfuOutC.BackColor = Drawing.Color.Green
                                btnfuOutC.Text = "View File"
                            Else
                                btnfuOutC.BackColor = Drawing.Color.Red
                                btnfuOutC.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuCOutCcolumcont) Then
                                btnfuCOutC.BackColor = Drawing.Color.Green
                                btnfuCOutC.Text = "View File"
                            Else
                                btnfuCOutC.BackColor = Drawing.Color.Red
                                btnfuCOutC.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuLotSlipCcolumcont) Then
                                btnLotSlip.BackColor = Drawing.Color.Green
                                btnLotSlip.Text = "View File"
                            Else
                                btnLotSlip.BackColor = Drawing.Color.Red
                                btnLotSlip.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuWorkRecordCcolumcont) Then
                                btnWorkRecord.BackColor = Drawing.Color.Green
                                btnWorkRecord.Text = "View File"
                            Else
                                btnWorkRecord.BackColor = Drawing.Color.Red
                                btnWorkRecord.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuPMRecordCcolumcont) Then
                                btnPMRecords.BackColor = Drawing.Color.Green
                                btnPMRecords.Text = "View File"
                            Else
                                btnPMRecords.BackColor = Drawing.Color.Red
                                btnPMRecords.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuInspRecordCcolumcont) Then
                                btnInspRecord.BackColor = Drawing.Color.Green
                                btnInspRecord.Text = "View File"
                            Else
                                btnInspRecord.BackColor = Drawing.Color.Red
                                btnInspRecord.Text = "No File"
                            End If
                            ''>>>>>>>>>>>
                            If File.Exists(fuDASheetCcolumcont) Then
                                btnDASheet.BackColor = Drawing.Color.Green
                                btnDASheet.Text = "View File"
                            Else
                                btnDASheet.BackColor = Drawing.Color.Red
                                btnDASheet.Text = "No File"
                            End If

                        End If
                    End If
                End If
            End If
            AQIconn.Close()


        End Using


    End Sub

    Protected Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtOccCause.SelectedIndexChanged

        ModalPopupExtender3.Show()
    End Sub

    Protected Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtCounterOccCause.SelectedIndexChanged

        ModalPopupExtender3.Show()
    End Sub

    Protected Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtOutflowCause.SelectedIndexChanged

        ModalPopupExtender3.Show()
    End Sub

    Protected Sub ComboBox4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtCounterOutflowCause.SelectedIndexChanged

        ModalPopupExtender3.Show()
    End Sub



    'Private Sub disp_4m()
    '    ''ádded by vincent capistrano jan 9 2023
    '    Using com As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' order by Cause_Description asc", AQIconn)
    '        Dim sd As New SqlDataAdapter(com)
    '        Dim dt As New DataTable
    '        sd.Fill(dt)

    '        com.ExecuteNonQuery()

    '        txtOccCause.DataSource = dt
    '        txtOccCause.DataTextField = "Cause_Description"
    '        txtOccCause.DataBind()

    '        txtCounterOccCause.DataSource = dt
    '        txtCounterOccCause.DataTextField = "Cause_Description"
    '        txtCounterOccCause.DataBind()

    '        txtOutflowCause.DataSource = dt
    '        txtOutflowCause.DataTextField = "Cause_Description"
    '        txtOutflowCause.DataBind()

    '        txtCounterOutflowCause.DataSource = dt
    '        txtCounterOutflowCause.DataTextField = "Cause_Description"
    '        txtCounterOutflowCause.DataBind()

    '    End Using


    '    txtOccCause.Items.Insert(0, New ListItem(""))
    '    txtCounterOccCause.Items.Insert(0, New ListItem(""))
    '    txtOutflowCause.Items.Insert(0, New ListItem(""))
    '    txtCounterOutflowCause.Items.Insert(0, New ListItem(""))



    '    'Using com2 As New SqlCommand("select   OccCause, CountOccCause, OutCause, CountOutCause from AQI3 where AQI1ID='" & Session("AQI1ID") & "'", AQIconn)
    '    '    Dim ds2 = New SqlDataAdapter(com2)
    '    '    Dim dt2 = New DataTable

    '    '    ds2.Fill(dt2)

    '    '    com2.ExecuteNonQuery()

    '    '    txtOccCause.Text = dt2.Rows(0).Item("OccCause")
    '    '    txtCounterOccCause.Text = dt2.Rows(0).Item("CountOccCause")
    '    '    txtOutflowCause.Text = dt2.Rows(0).Item("OutCause")
    '    '    txtCounterOutflowCause.Text = dt2.Rows(0).Item("CountOutCause")
    '    '    '' MessageBox(dt2.Rows(0).Item("CountOutCause"))
    '    'End Using
    '    'added by 13486 1/9/2026
    '    Using com2 As New SqlCommand("
    '        SELECT OccCause, CountOccCause, OutCause, CountOutCause
    '        FROM AQI3
    '        WHERE AQI1ID = @AQI1ID", AQIconn)

    '        ' Parameterize to avoid SQL injection / quoting issues
    '        com2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))

    '        Dim dt2 As New DataTable()

    '        ' Use SqlDataAdapter to fill results for a SELECT
    '        Using da As New SqlDataAdapter(com2)
    '            da.Fill(dt2)
    '        End Using

    '        ' Do NOT call ExecuteNonQuery for SELECT statements

    '        If dt2.Rows.Count > 0 Then
    '            Dim row As DataRow = dt2.Rows(0)

    '            ' Safely set controls, handling DBNull
    '            txtOccCause.Text = If(IsDBNull(row("OccCause")), String.Empty, row("OccCause").ToString())
    '            txtCounterOccCause.Text = If(IsDBNull(row("CountOccCause")), String.Empty, row("CountOccCause").ToString())
    '            txtOutflowCause.Text = If(IsDBNull(row("OutCause")), String.Empty, row("OutCause").ToString())
    '            txtCounterOutflowCause.Text = If(IsDBNull(row("CountOutCause")), String.Empty, row("CountOutCause").ToString())
    '        Else
    '            ' No rows found: decide how you want to handle this
    '            txtOccCause.Text = String.Empty
    '            txtCounterOccCause.Text = String.Empty
    '            txtOutflowCause.Text = String.Empty
    '            txtCounterOutflowCause.Text = String.Empty

    '            ' Optionally show a message or log
    '            ' MessageBox.Show("No data found for the specified AQI1ID.")
    '        End If
    '    End Using

    '    ModalPopupExtender3.Show()
    'End Sub
    Private Sub disp_4m()

        ' ✅ GET processCN FROM SESSION
        Dim processCN As String = ""

        If Session("processCN") IsNot Nothing Then
            processCN = Session("processCN").ToString()
        End If

        If String.IsNullOrEmpty(processCN) Then
            MessageBox("Process is not set!")
            Exit Sub
        End If

        ' Load dropdown data
        Using com As New SqlCommand("
        SELECT Cause_Description 
        FROM AQI4MCAUSE_TABLE 
        WHERE Process = @Process 
        ORDER BY Cause_Description ASC", AQIconn)

            com.Parameters.AddWithValue("@Process", processCN)

            Dim dt As New DataTable()
            Using da As New SqlDataAdapter(com)
                da.Fill(dt)
            End Using

            BindDropdown(txtOccCause, dt)
            'BindDropdown(txtCounterOccCause, dt)
            BindDropdown(txtOutflowCause, dt)
            'BindDropdown(txtCounterOutflowCause, dt)
        End Using

        ' Load saved selections
        Using com2 As New SqlCommand("
        SELECT OccCause, CountOccCause, OutCause, CountOutCause
        FROM AQI3
        WHERE AQI1ID = @AQI1ID", AQIconn)

            com2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))

            Dim dt2 As New DataTable()
            Using da2 As New SqlDataAdapter(com2)
                da2.Fill(dt2)
            End Using

            If dt2.Rows.Count > 0 Then
                Dim row As DataRow = dt2.Rows(0)

                SetDropdownValue(txtOccCause, row("OccCause"))
                'SetDropdownValue(txtCounterOccCause, row("CountOccCause"))
                SetDropdownValue(txtOutflowCause, row("OutCause"))
                'SetDropdownValue(txtCounterOutflowCause, row("CountOutCause"))
            End If
        End Using

        ModalPopupExtender3.Show()

    End Sub

    Private Sub BindDropdown(dd As AjaxControlToolkit.ComboBox, dt As DataTable)

        dd.DataSource = dt
        dd.DataTextField = "Cause_Description"
        dd.DataValueField = "Cause_Description"
        dd.DataBind()

        dd.Items.Insert(0, New ListItem("", ""))

    End Sub

    Private Sub SetDropdownValue(dd As AjaxControlToolkit.ComboBox, value As Object)

        If Not IsDBNull(value) Then

            Dim strVal As String = value.ToString()

            If dd.Items.FindByValue(strVal) IsNot Nothing Then
                dd.SelectedValue = strVal
            End If

        End If

    End Sub

    Private Sub AddCause(txtInput As TextBox, targetCombo As ComboBox)

        If txtInput.Text.Trim() = "" Then
            MessageBox("Field is empty!")
            Exit Sub
        End If

        Dim processCN As String = ""

        If Session("processCN") IsNot Nothing Then
            processCN = Session("processCN").ToString()
        End If

        If String.IsNullOrEmpty(processCN) Then
            MessageBox("Process is not set!")
            Exit Sub
        End If

        AQIconn.Open()

        Using checkCmd As New SqlCommand("
        SELECT 1 
        FROM AQI4MCAUSE_TABLE 
        WHERE Process = @Process 
        AND Cause_Description = @Cause", AQIconn)

            checkCmd.Parameters.Add("@Process", SqlDbType.NVarChar).Value = processCN
            checkCmd.Parameters.Add("@Cause", SqlDbType.NVarChar).Value = txtInput.Text.Trim()

            Dim dt As New DataTable()

            Using da As New SqlDataAdapter(checkCmd)
                da.Fill(dt)
            End Using

            If dt.Rows.Count = 0 Then

                Using insertCmd As New SqlCommand("
                INSERT INTO AQI4MCAUSE_TABLE (Process, Cause_Description)
                VALUES (@Process, @Cause)", AQIconn)

                    insertCmd.Parameters.Add("@Process", SqlDbType.NVarChar).Value = processCN
                    insertCmd.Parameters.Add("@Cause", SqlDbType.NVarChar).Value = txtInput.Text.Trim()

                    insertCmd.ExecuteNonQuery()
                End Using

                disp_4m()

                If targetCombo.Items.FindByValue(txtInput.Text.Trim()) IsNot Nothing Then
                    targetCombo.SelectedValue = txtInput.Text.Trim()
                Else
                    targetCombo.Text = txtInput.Text.Trim()
                End If

                txtInput.Text = ""

            Else
                MessageBox("Already existing in " & processCN & " Cause Collection!")
            End If

        End Using

        AQIconn.Close()
        ModalPopupExtender3.Show()

    End Sub
    Protected Sub btnAddOccCause_Click(sender As Object, e As EventArgs) Handles btnAddOccCause.Click
    AddCause(txtAddOccCause, txtOccCause)
End Sub

Protected Sub btnAddCountOccCause_Click(sender As Object, e As EventArgs) Handles btnAddCountOccCause.Click
    AddCause(txtAddCounterOccCause, txtCounterOccCause)
End Sub

Protected Sub btnAddOutCause_Click(sender As Object, e As EventArgs) Handles btnAddOutCause.Click
    AddCause(txtAddOutflowCause, txtOutflowCause)
End Sub

Protected Sub btnAddCountOutCause_Click(sender As Object, e As EventArgs) Handles btnAddCountOutCause.Click
    AddCause(txtAddCounterOutflowCause, txtCounterOutflowCause)
End Sub

    'Protected Sub btnOcCase_Click(sender As Object, e As EventArgs) Handles btnOcCase.Click

    '    If File.Exists(fuOccCcolumcont) Then

    '        Response.Clear()
    '        Response.ContentType = "application/octet-stream"
    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuOccCcolumcont))
    '        Response.WriteFile(fuOccCcolumcont)
    '        Response.End()

    '    Else
    '        MessageBox("File Does Not Exist!")
    '    End If

    'End Sub

    'Protected Sub btnCMOcCase_Click(sender As Object, e As EventArgs) Handles btnCMOcCase.Click
    '    If File.Exists(fuCOccCcolumcont) Then

    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuCOccCcolumcont))
    '        Response.WriteFile(fuCOccCcolumcont)
    '        Response.End()

    '    Else
    '        MessageBox("File Does Not Exist!")
    '    End If
    'End Sub

    'Protected Sub btnOfCase_Click(sender As Object, e As EventArgs) Handles btnOfCase.Click
    '    If File.Exists(fuOutCcolumcont) Then

    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuOutCcolumcont))
    '        Response.WriteFile(fuOutCcolumcont)
    '        Response.End()



    '    Else
    '        MessageBox("File Does Not Exist!")
    '    End If
    'End Sub

    'Protected Sub btnCMOfCase_Click(sender As Object, e As EventArgs) Handles btnCMOfCase.Click
    '    If File.Exists(fuCOutCcolumcont) Then

    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuCOutCcolumcont))
    '        Response.WriteFile(fuCOutCcolumcont)
    '        Response.End()

    '    Else
    '        MessageBox("File Does Not Exist!")
    '    End If
    'End Sub

    Protected Sub btnLotSlip_Click(sender As Object, e As EventArgs) Handles btnLotSlip.Click
        If File.Exists(fuLotSlipCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuLotSlipCcolumcont))
            Response.WriteFile(fuLotSlipCcolumcont)
            Response.End()

        Else
            MessageBox("File Does Not Exist!")
        End If
    End Sub

    Protected Sub btnWorkRecord_Click(sender As Object, e As EventArgs) Handles btnWorkRecord.Click
        If File.Exists(fuWorkRecordCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuWorkRecordCcolumcont))
            Response.WriteFile(fuWorkRecordCcolumcont)
            Response.End()
        Else
            MessageBox("File Does Not Exist!")
        End If
    End Sub
    Protected Sub btnPMRecords_Click(sender As Object, e As EventArgs) Handles btnPMRecords.Click
        If File.Exists(fuPMRecordCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuPMRecordCcolumcont))
            Response.WriteFile(fuPMRecordCcolumcont)
            Response.End()
        Else
            MessageBox("File Does Not Exist!")
        End If
    End Sub
    Protected Sub btnInspRecord_Click(sender As Object, e As EventArgs) Handles btnInspRecord.Click
        If File.Exists(fuInspRecordCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuInspRecordCcolumcont))
            Response.WriteFile(fuInspRecordCcolumcont)
            Response.End()
        Else
            MessageBox("File Does Not Exist!")
        End If
    End Sub
    Protected Sub btnDASheet_Click(sender As Object, e As EventArgs) Handles btnDASheet.Click
        If File.Exists(fuDASheetCcolumcont) Then

            Response.AppendHeader("Content-Disposition", "attachment; filename=" & Path.GetFileName(fuDASheetCcolumcont))
            Response.WriteFile(fuDASheetCcolumcont)
            Response.End()
        Else
            MessageBox("File Does Not Exist!")
        End If
    End Sub

    'Protected Sub btnAddOccCause_Click(sender As Object, e As EventArgs) Handles btnAddOccCause.Click
    '    AQIconn.Open()

    '    Using comd As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' and Cause_Description='" & txtAddOccCause.Text & "' ", AQIconn)
    '        Dim sd As New SqlDataAdapter(comd)
    '        Dim dt As New DataTable
    '        sd.Fill(dt)
    '        comd.ExecuteNonQuery()

    '        If dt.Rows.Count = 0 Then
    '            Using comd1 As New SqlCommand("INSERT INTO AQI4MCAUSE_TABLE VALUES ('" & processCN & "', '" & txtAddOccCause.Text & "')", AQIconn)
    '                comd1.ExecuteNonQuery()
    '                disp_4m()
    '                txtOccCause.Text = txtAddOccCause.Text
    '                txtAddOccCause.Text = ""

    '            End Using
    '        ElseIf txtAddOccCause.Text = "" Then

    '            MessageBox("Field is empty!")

    '        Else

    '            MessageBox("Already Existing in " & processCN & " Cause Collection!")

    '        End If

    '    End Using
    '    AQIconn.Close()
    '    ModalPopupExtender3.Show()
    'End Sub

    'Protected Sub btnAddCountOccCause_Click(sender As Object, e As EventArgs) Handles btnAddCountOccCause.Click
    '    AQIconn.Open()

    '    Using comd As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' and Cause_Description='" & txtAddCounterOccCause.Text & "' ", AQIconn)
    '        Dim sd As New SqlDataAdapter(comd)
    '        Dim dt As New DataTable
    '        sd.Fill(dt)
    '        comd.ExecuteNonQuery()

    '        If dt.Rows.Count = 0 Then
    '            Using comd1 As New SqlCommand("INSERT INTO AQI4MCAUSE_TABLE VALUES ('" & processCN & "', '" & txtAddCounterOccCause.Text & "')", AQIconn)
    '                comd1.ExecuteNonQuery()




    '                disp_4m()


    '                txtCounterOccCause.Text = txtAddCounterOccCause.Text

    '                txtAddCounterOccCause.Text = ""

    '            End Using
    '        ElseIf txtAddCounterOccCause.Text = "" Then
    '            MessageBox("Field is empty!")
    '        Else

    '            MessageBox("Already Existing in " & processCN & " Cause Collection!")

    '        End If


    '    End Using
    '    AQIconn.Close()
    '    ModalPopupExtender3.Show()
    'End Sub

    'Protected Sub btnAddOutCause_Click(sender As Object, e As EventArgs) Handles btnAddOutCause.Click
    '    AQIconn.Open()

    '    Using comd As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' and Cause_Description='" & txtAddOutflowCause.Text & "' ", AQIconn)
    '        Dim sd As New SqlDataAdapter(comd)
    '        Dim dt As New DataTable
    '        sd.Fill(dt)
    '        comd.ExecuteNonQuery()

    '        If dt.Rows.Count = 0 Then
    '            Using comd1 As New SqlCommand("INSERT INTO AQI4MCAUSE_TABLE VALUES ('" & processCN & "', '" & txtAddOutflowCause.Text & "')", AQIconn)
    '                comd1.ExecuteNonQuery()




    '                disp_4m()


    '                txtOutflowCause.Text = txtAddOutflowCause.Text

    '                txtAddOutflowCause.Text = ""

    '            End Using
    '        ElseIf txtAddOutflowCause.Text = "" Then
    '            MessageBox("Field is empty!")
    '        Else

    '            MessageBox("Already Existing in " & processCN & " Cause Collection!")

    '        End If


    '    End Using
    '    AQIconn.Close()

    '    ModalPopupExtender3.Show()
    'End Sub

    'Protected Sub btnAddCountOutCause_Click(sender As Object, e As EventArgs) Handles btnAddCountOutCause.Click
    '    AQIconn.Open()

    '    Using comd As New SqlCommand("SELECT Cause_Description FROM AQI4MCAUSE_TABLE WHERE Process= '" & processCN & "' and Cause_Description='" & txtAddCounterOutflowCause.Text & "' ", AQIconn)
    '        Dim sd As New SqlDataAdapter(comd)
    '        Dim dt As New DataTable
    '        sd.Fill(dt)
    '        comd.ExecuteNonQuery()

    '        If dt.Rows.Count = 0 Then
    '            Using comd1 As New SqlCommand("INSERT INTO AQI4MCAUSE_TABLE VALUES ('" & processCN & "', '" & txtAddCounterOutflowCause.Text & "')", AQIconn)
    '                comd1.ExecuteNonQuery()




    '                disp_4m()


    '                txtCounterOutflowCause.Text = txtAddCounterOutflowCause.Text

    '                txtAddCounterOutflowCause.Text = ""

    '            End Using
    '        Else

    '            MessageBox("Already Existing in " & processCN & " Cause Collection!")

    '        End If


    '    End Using
    '    AQIconn.Close()
    '    ModalPopupExtender3.Show()

    'End Sub
End Class