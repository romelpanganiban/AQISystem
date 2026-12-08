Imports GemBox.Spreadsheet
Imports System.Data
Imports System.Data.SqlClient
Public Class FourMConfirmation
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing
            Response.Redirect("~\Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
        If Not IsPostBack
            Using cmd = New SqlCommand("dbo.spGetAQI3", AQIConn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                If dt.Rows.Count >0
                    If dt.Rows(0).Item("PMTESecMgr").ToString = ""
                        lbPMTESection.Text = "-"
                    Else
                        lbPMTESection.Text = dt.Rows(0).Item("PMTESecMgr").ToString
                    End If
                   If dt.Rows(0).Item("PMTEDeptMgr").ToString = ""
                        lbPMTEDept.Text = "-"
                   Else
                        lbPMTEDept.Text = dt.Rows(0).Item("PMTEDeptMgr").ToString
                   End If
                   If dt.Rows(0).Item("PDPRIncharge").ToString = ""
                        lbProcess.Text = "-"
                   Else
                        lbProcess.Text = dt.Rows(0).Item("PDPRIncharge").ToString
                   End If
                   If dt.Rows(0).Item("PDDeptMgr").ToString = ""
                        lbProcessDept.Text = "-"
                   Else
                        lbProcessDept.Text = dt.Rows(0).Item("PDDeptMgr").ToString
                   End If
                    If dt.Rows(0).Item("QCIncharge").ToString = ""
                        lbQCIncharge.Text = "-"
                   Else
                        lbQCIncharge.Text = dt.Rows(0).Item("QCIncharge").ToString
                   End If
                    If dt.Rows(0).Item("QCMgr").ToString = ""
                        lbQCManager.Text = "-"
                   Else
                        lbQCManager.Text = dt.Rows(0).Item("QCMgr").ToString
                   End If
                End If
            End Using
        End If
    End Sub
    Protected Sub lbView_Click(sender As Object, e As EventArgs) Handles lbView.Click
        SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
        Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 3rd Page.xlsx"))
        Dim ws As ExcelWorksheet
        'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
        'PAGE 3
        ws = wb.Worksheets(0)
        Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIConn)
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
            If dt.Rows(0).Item("Andon") = "Yes"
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
            If dt.Rows(0).Item("OccurenceTrend") = "Found"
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
            If dt.Rows(0).Item("InvOnAffLot") = "Need"Then
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "D25", "E25")
            ElseIf dt.Rows(0).Item("InvOnAffLot") = "No Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I25", "K25")
            End If
            If dt.Rows(0).Item("LT100PercentInsp") = True
                ws.Cells("N22").Value = "✓"
            Else
                ws.Cells("N22").Value = ""
            End If
            If dt.Rows(0).Item("LTXray") = True
                ws.Cells("R22").Value = "✓"
            Else
                ws.Cells("R22").Value = ""
            End If
            If dt.Rows(0).Item("LTEpinSorting") = True
                ws.Cells("V22").Value = "✓"
            Else
                ws.Cells("V22").Value = ""
            End If
            If dt.Rows(0).Item("LTLotSplit") = True
                ws.Cells("AA22").Value = "✓"
            Else
                ws.Cells("AA22").Value = ""
            End If
            If dt.Rows(0).Item("LTQAT") = True
                ws.Cells("N23").Value = "✓"
            Else
                ws.Cells("N23").Value = ""
            End If
            If dt.Rows(0).Item("LT100PercentReflow") = True
                ws.Cells("R23").Value = "✓"
            Else
                ws.Cells("R23").Value = ""
            End If
            If dt.Rows(0).Item("LT100PercentRetest") = True
                ws.Cells("V23").Value = "✓"
            Else
                ws.Cells("V23").Value = ""
            End If
            If dt.Rows(0).Item("LTLotOut") = True
                ws.Cells("AA23").Value = "✓"
            Else
                ws.Cells("AA23").Value = ""
            End If
            If dt.Rows(0).Item("LTOther1") = True
                ws.Cells("N24").Value = "✓"
            Else
                ws.Cells("N24").Value = ""
            End If
            ws.Cells("R24").Value = dt.Rows(0).Item("LTOther1Text")
            If dt.Rows(0).Item("LTOther2") = True
                ws.Cells("N25").Value = "✓"
            Else
                ws.Cells("N25").Value = ""
            End If
            ws.Cells("R25").Value = dt.Rows(0).Item("LTOther2Text")
            If dt.Rows(0).Item("TAPMRequest") = True
                ws.Cells("AD22").Value = "✓"
            Else
                ws.Cells("AD22").Value = ""
            End If
            If dt.Rows(0).Item("TABanLabelIssue") = True
                ws.Cells("AI22").Value = "✓"
            Else
                ws.Cells("AI22").Value = ""
            End If
            If dt.Rows(0).Item("TAMachineStop") = True
                ws.Cells("AD23").Value = "✓"
            Else
                ws.Cells("AD23").Value = ""
            End If
            If dt.Rows(0).Item("TAShipmentBand") = True
                ws.Cells("AI23").Value = "✓"
            Else
                ws.Cells("AI23").Value = ""
            End If
            If dt.Rows(0).Item("TAOther") = True
                ws.Cells("AD24").Value = "✓"
            Else
                ws.Cells("AD24").Value = ""
            End If
            ws.Cells("AF25").Value = dt.Rows(0).Item("TAOtherText")
            ws.Cells("AO22").Value = dt.Rows(0).Item("InstructedBy")
            ws.Cells("AQ25").Value = Format(dt.Rows(0).Item("InstructedByTime"), "yyyy-MM-dd HH:mm:ss")
        End Using
        Using cmd = New SqlCommand("dbo.spGetAQI3", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count = 0
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill up 4M Analysis before viewing')", true)
                Exit Sub
            End If
            'PRINT DATA USING GEMBOX
            ws.Cells("B30").Value = dt.Rows(0).Item("OccCause")
            If dt.Rows(0).Item("OccCauseAnnexDoc") = "None"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "F36", "G36")
            ElseIf dt.Rows(0).Item("OccCauseAnnexDoc") = "Yes"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I36", "I36")
            End If
            ws.Cells("L36").Value = dt.Rows(0).Item("OccCauseNo1")
            ws.Cells("Q36").Value = dt.Rows(0).Item("OccCauseNo2")
            ws.Cells("U30").Value = dt.Rows(0).Item("CountOccCause")
            If dt.Rows(0).Item("CountOccCauseAnnexDoc") = "With"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG36", "AH36")
            ElseIf dt.Rows(0).Item("CountOccCauseAnnexDoc") = "Without"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AJ36", "AL36")
            End If
            ws.Cells("B38").Value = dt.Rows(0).Item("OutCause")
            If dt.Rows(0).Item("OutCauseAnnexDoc") = "None"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "F44", "G44")
            ElseIf dt.Rows(0).Item("OutCauseAnnexDoc") = "Yes"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I44", "I44")
            End If
            ws.Cells("L44").Value = dt.Rows(0).Item("OutCauseNo1")
            ws.Cells("Q44").Value = dt.Rows(0).Item("OutCauseNo1")
            ws.Cells("U38").Value = dt.Rows(0).Item("CountOutCause")
            If dt.Rows(0).Item("CountOutCauseAnnexDoc") = "None"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG44", "AH44")
            ElseIf dt.Rows(0).Item("CountOutCauseAnnexDoc") = "Yes"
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
            If dt.Rows(0).Item("EffectConfirmation") = "Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "J52", "K52")
            ElseIf dt.Rows(0).Item("EffectConfirmation") = "No Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "N52", "Q52")
            End If
            ws.Cells("C54").Value = dt.Rows(0).Item("DetailOfImp")
            ws.Cells("S54").Value = dt.Rows(0).Item("ConfirmResult")
            ws.Cells("AK53").Value = dt.Rows(0).Item("DateDone")
            ws.Cells("AN53").Value = dt.Rows(0).Item("InCharge")
            If dt.Rows(0).Item("Judgement") = "Passed"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AQ53", "AS54")
            ElseIf dt.Rows(0).Item("Judgement") = "Failed"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AQ55", "AS56")
            End If
            If dt.Rows(0).Item("EffCheckLongRun") = "Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I58", "J59")
            ElseIf dt.Rows(0).Item("EffCheckLongRun") = "No Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "L58", "N59")
            End If
            If dt.Rows(0).Item("Standardization") = "Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I60", "J61")
            ElseIf dt.Rows(0).Item("Standardization") = "No Need"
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
    Protected Sub lbPMTESection_Click(sender As Object, e As EventArgs) Handles lbPMTESection.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "PMS"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3PMTESec", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PMTESecMgr", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PMTESecMgrTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            ElseIf dt.Rows(0).Item("ERole").ToString = "PI" Or dt.Rows(0).Item("ERole").ToString = "GL"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3PMTESec", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PMTESecMgr", "N/A : " & Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PMTESecMgrTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not PM / TE Section Manager')", true)
                'Exit Sub
            End If
        End Using
    End Sub
    Protected Sub lbPMTEDept_Click(sender As Object, e As EventArgs) Handles lbPMTEDept.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "PMD"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3PMTEDept", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PMTEDeptMgr", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PMTEDeptMgrTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            ElseIf dt.Rows(0).Item("ERole").ToString = "PI" Or dt.Rows(0).Item("ERole").ToString = "GL"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3PMTEDept", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PMTEDeptMgr", "N/A : " & Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PMTEDeptMgrTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not PM / TE Department Manager')", true)
                'Exit Sub
            End If
        End Using
    End Sub
    Protected Sub lbProcess_Click(sender As Object, e As EventArgs) Handles lbProcess.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "PI"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3PDSec", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PDPRIncharge", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PDPRInchargeTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Process Incharge')", true)
                'Exit Sub
            End If
        End Using
    End Sub
    Protected Sub lbProcessDept_Click(sender As Object, e As EventArgs) Handles lbProcessDept.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "PDD"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3PDDept", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PDDeptMgr", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PDDeptMgrTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Process Department Manager')", true)
                'Exit Sub
            End If
        End Using
    End Sub
    Protected Sub lbQCIncharge_Click(sender As Object, e As EventArgs) Handles lbQCIncharge.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "QC"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3QCIC", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@QCIncharge", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@QCInchargeTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Quality Control Incharge')", true)
                'Exit Sub
            End If
        End Using
    End Sub
    Protected Sub lbQCManager_Click(sender As Object, e As EventArgs) Handles lbQCManager.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "QCM"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI3QCDept", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@QCMgr", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@QCMgrTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\FourMConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Quality Control Manager')", true)
                'Exit Sub
            End If
        End Using
    End Sub
End Class