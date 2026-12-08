Imports GemBox.Spreadsheet
Imports System.Data
Imports System.Data.SqlClient
Public Class LotTreatmentConfirmation
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing
            Response.Redirect("~\Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
        If Not IsPostBack
            Using cmd = New SqlCommand("dbo.spGetAQI2", AQIConn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                If dt.Rows(0).Item("PRInCharge").ToString = ""
                    lbProcess.Text = "-"
                Else
                    lbProcess.Text = dt.Rows(0).Item("PRInCharge").ToString
                End If
               If dt.Rows(0).Item("QCInCharge").ToString = ""
                    lbQCIncharge.Text = "-"
               Else
                    lbQCIncharge.Text = dt.Rows(0).Item("QCInCharge").ToString
               End If
                If dt.Rows(0).Item("QCManager").ToString = ""
                    lbQCManager.Text = "-"
               Else
                    lbQCManager.Text = dt.Rows(0).Item("QCManager").ToString
               End If
                
            End Using
        End If
    End Sub
    Protected Sub lbView_Click(sender As Object, e As EventArgs) Handles lbView.Click
        SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
        Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 2nd Page.xlsx"))
        Dim ws As ExcelWorksheet
        'PAGE 2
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
            ws.Cells("M8").Value = dt.Rows(0).Item("FPDivDept")
            ws.Cells("S8").Value = dt.Rows(0).Item("FPSection")
            ws.Cells("Y8").Value = dt.Rows(0).Item("FPProcess")
            ws.Cells("AD8").Value = dt.Rows(0).Item("FPMachine")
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
        Using cmd = New SqlCommand("dbo.spGetAQI2ID", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows.Count = 0
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill up Lot Treatment before viewing')", true)
                Exit Sub
            End If
            'PRINT DATA USING GEMBOX
            ws.Cells("R47").Value = dt.Rows(0).Item("AffLotsFrom")
            ws.Cells("AC47").Value = dt.Rows(0).Item("AffLotsTo")
            ws.Cells("P48").Value = dt.Rows(0).Item("BasisOfID")
            If dt.Rows(0).Item("NeceShipOutLots") = "No"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "P50", "Q51")
            ElseIf dt.Rows(0).Item("NeceShipOutLots") = "Need"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "S50", "T51")
            End If
            ws.Cells("AF50").Value = Format(dt.Rows(0).Item("DateIssued"), "yyyy-MM-dd")
            If dt.Rows(0).Item("LotSlip") = True
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "P52", "Q52")
            End If
            If dt.Rows(0).Item("WorkRecord") = True
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "S52", "U52")
            End If
            If dt.Rows(0).Item("PMRecord") = True
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "W52", "Y52")
            End If
            If dt.Rows(0).Item("InspectionRecord") = True
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA52", "AD52")
            End If
            If dt.Rows(0).Item("DefectAnalysis") = True
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AF52", "AJ52")
            End If
            ws.Cells("P53").Value = dt.Rows(0).Item("OtherDocsAttached")
            ws.Cells("AO48").Value = dt.Rows(0).Item("TreatmentInCharge")
            ws.Cells("AQ53").Value = dt.Rows(0).Item("TreatmentInChargeTime")
            If dt.Rows(0).Item("Reliability") = "OK"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V57", "X57")
            ElseIf dt.Rows(0).Item("Reliability") = "NG"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA57", "AC57")
            End If
            ws.Cells("F57").Value = dt.Rows(0).Item("ReliabilityText")
            If dt.Rows(0).Item("Sorting") = "OK"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V58", "X58")
            ElseIf dt.Rows(0).Item("Sorting") = "NG"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA58", "AC58")
            End If
            ws.Cells("G58").Value = dt.Rows(0).Item("SortingN")
            ws.Cells("P58").Value = dt.Rows(0).Item("SortingPN")
            If dt.Rows(0).Item("IDOfOccCause") = "OK"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V59", "X59")
            ElseIf dt.Rows(0).Item("IDOfOccCause") = "NG"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA59", "AC59")
            End If
            ws.Cells("L59").Value = dt.Rows(0).Item("IDOfOccCauseText")
            If dt.Rows(0).Item("LiftBanLabel") = "OK"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "V60", "X60")
            ElseIf dt.Rows(0).Item("LiftBanLabel") = "NG"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AA60", "AC60")
            End If
            ws.Cells("I60").Value = dt.Rows(0).Item("LiftBanLabelText")
            If dt.Rows(0).Item("LotJudgement") = "Proceed"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "M61", "T62")
            ElseIf dt.Rows(0).Item("LotJudgement") = "Lot Out"
                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "U61", "AC62")
            End If
            ws.Cells("AE59").Value = dt.Rows(0).Item("PRInCharge")
            If dt.Rows(0).Item("PRInChargeTime").ToString <> ""
                ws.Cells("AG62").Value = Format(dt.Rows(0).Item("PRInChargeTime"), "yyyy-MM-dd HH:mm:ss")
            End If
            ws.Cells("AJ59").Value = dt.Rows(0).Item("QCInCharge")
            If dt.Rows(0).Item("QCInChargeTime").ToString <> ""
                ws.Cells("AL62").Value = Format(dt.Rows(0).Item("QCInChargeTime"), "yyyy-MM-dd HH:mm:ss")
            End If
            ws.Cells("AO59").Value = dt.Rows(0).Item("QCManager")
            If dt.Rows(0).Item("QCManagerTime").ToString <> ""
                ws.Cells("AQ62").Value = Format(dt.Rows(0).Item("QCManagerTime"), "yyyy-MM-dd HH:mm:ss")
            End If
        End Using
        Using cmd = New SqlCommand("dbo.spGetLOTRFinal", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            'PRINT DATA USING GEMBOX
            Dim startRow As Integer = 31
            Dim templateLastRow As Integer = 45
            Dim baseRows As Integer = templateLastRow - startRow + 1

            If dt.Rows.Count > baseRows Then
                Dim extraRows As Integer = dt.Rows.Count - baseRows

                ' ✅ Insert rows AND copy format from template row
                ws.Rows(templateLastRow + 1).InsertCopy(extraRows, ws.Rows(templateLastRow))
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
            'For i = 0 To dt.Rows.Count -1
            '    If dt.Rows(i).Item("DiscoveryLot") = 0
            '        ws.Cells("B" & (31 + i)).Value = "★"
            '    Else
            '        ws.Cells("B" & (31 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
            '    End If
            '    ws.Cells("D" & (31 + i)).Value = Format(Convert.ToDateTime(dt.Rows(i).Item("PDDate")), "MM/dd")
            '    ws.Cells("F" & (31 + i)).Value = dt.Rows(i).Item("Package")
            '    ws.Cells("I" & (31 + i)).Value = dt.Rows(i).Item("DeviceName")
            '    ws.Cells("O" & (31 + i)).Value = dt.Rows(i).Item("LotNumber")
            '    ws.Cells("U" & (31 + i)).Value = dt.Rows(i).Item("GoodQty")
            '    ws.Cells("Y" & (31 + i)).Value = dt.Rows(i).Item("NGQty")
            '    If dt.Rows(i).Item("HasuuSplit") = "No"Then
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (31 + i), "AB" & (31 + i))
            '    ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes"
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (31 + i), "AD" & (31 + i))
            '    End If
            '    If dt.Rows(i).Item("HasuuRecalled") = "Done"
            '        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (31 + i), "AF" & (31 + i))
            '    ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done"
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
    Protected Sub lbProcess_Click(sender As Object, e As EventArgs) Handles lbProcess.Click
        Using cmd = New SqlCommand("dbo.spGetUSERByEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", Session("EmployeeNumber"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            If dt.Rows(0).Item("ERole").ToString = "PI"
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI2PIncharge", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@PRInCharge", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@PRInChargeTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\LotTreatmentConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Process Incharge')", true)
                Exit Sub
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
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI2QCIncharge", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@QCInCharge", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@QCInChargeTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\LotTreatmentConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Quality Control Incharge')", true)
                Exit Sub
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
                Using cmd2 = New SqlCommand("dbo.spUpdateAQI2QCManager", AQIConn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd2.Parameters.AddWithValue("@QCManager", Session("EmployeeNumber"))
                    cmd2.Parameters.AddWithValue("@QCManagerTime", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)
                    Response.Redirect("~\LotTreatmentConfirmation.aspx")
                End Using
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('User Role is not Quality Control Manager')", true)
                Exit Sub
            End If
        End Using
    End Sub

End Class