Imports System.Data.SqlClient
Imports GemBox.Spreadsheet
Public Class QCFinal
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
                'btnQCIncharge.Text = dt.Rows(0).Item("QCIncharge")
                'btnQCManager.Text = dt.Rows(0).Item("QCMgr")

                btnQCIncharge.Text = dt.Rows(0)("QCIncharge").ToString()
                btnQCManager.Text = dt.Rows(0)("QCMgr").ToString()

            End Using
        End If
    End Sub
    Protected Sub btnQCIncharge_Click(sender As Object, e As EventArgs) Handles btnQCIncharge.Click
        btnQCIncharge.Text = Session("EmployeeNumber")
        Using cmd = New SqlCommand("dbo.spUpdateAQI3QCIncharge", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            cmd.Parameters.AddWithValue("@QCIncharge", btnQCIncharge.Text)
            cmd.Parameters.AddWithValue("@QCInchargeTime", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            Response.Redirect("~\QCFinal.aspx")
        End Using
    End Sub
    Protected Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
        Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 2 and 3.xlsx"))
        Dim ws As ExcelWorksheet
        Dim Attachment As ExcelWorksheet
        'FOR MORE THAN 15 ROWS
        Attachment = wb.Worksheets(2)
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
            If dt.Rows.Count <= 15
                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i).Item("DiscoveryLot") = 0
                        ws.Cells("B" & (31 + i)).Value = "★"
                    Else
                        ws.Cells("B" & (31 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
                    End If
                    ws.Cells("D" & (31 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                    ws.Cells("F" & (31 + i)).Value = dt.Rows(i).Item("Package")
                    ws.Cells("I" & (31 + i)).Value = dt.Rows(i).Item("DeviceName")
                    ws.Cells("O" & (31 + i)).Value = dt.Rows(i).Item("LotNumber")
                    ws.Cells("U" & (31 + i)).Value = dt.Rows(i).Item("GoodQty")
                    ws.Cells("Y" & (31 + i)).Value = dt.Rows(i).Item("NGQty")
                    If dt.Rows(i).Item("HasuuSplit") = "No"Then
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (31 + i), "AB" & (31 + i))
                    ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes"
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (31 + i), "AD" & (31 + i))
                    End If
                    If dt.Rows(i).Item("HasuuRecalled") = "Done"
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (31 + i), "AF" & (31 + i))
                    ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done"
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (31 + i), "AH" & (31 + i))
                    End If
                    ws.Cells("AI" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                    ws.Cells("AL" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                    ws.Cells("AO" & (31 + i)).Value = dt.Rows(i).Item("Remarks")
                Next
            Else
                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i).Item("DiscoveryLot") = 0
                        ws.Cells("B" & (4 + i)).Value = "★"
                    Else
                        ws.Cells("B" & (4 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
                    End If
                    Attachment.Cells("D" & (4 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                    Attachment.Cells("F" & (4 + i)).Value = dt.Rows(i).Item("Package")
                    Attachment.Cells("I" & (4 + i)).Value = dt.Rows(i).Item("DeviceName")
                    Attachment.Cells("O" & (4 + i)).Value = dt.Rows(i).Item("LotNumber")
                    Attachment.Cells("U" & (4 + i)).Value = dt.Rows(i).Item("GoodQty")
                    Attachment.Cells("Y" & (4 + i)).Value = dt.Rows(i).Item("NGQty")
                    If dt.Rows(i).Item("HasuuSplit") = "No"Then
                        Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (4 + i), "AB" & (4 + i))
                    ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes"
                        Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (4 + i), "AD" & (4 + i))
                    End If
                    If dt.Rows(i).Item("HasuuRecalled") = "Done"
                        Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (4 + i), "AF" & (4 + i))
                    ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done"
                        Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (4 + i), "AH" & (4 + i))
                    End If
                    Attachment.Cells("AI" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                    Attachment.Cells("AL" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                    Attachment.Cells("AO" & (4 + i)).Value = dt.Rows(i).Item("Remarks")
                Next
            End If
        End Using
        'PAGE 3
        ws = wb.Worksheets(1)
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
            'ws.Cells("AE59").Value = dt.Rows(0).Item("PDPRIncharge")
            'ws.Cells("AG62").Value = dt.Rows(0).Item("PDPRInchargeTime")
            ws.Cells("AJ59").Value = dt.Rows(0).Item("QCIncharge")
            ws.Cells("AL62").Value = dt.Rows(0).Item("QCInchargeTime")
            ws.Cells("AO59").Value = dt.Rows(0).Item("QCMgr")
            ws.Cells("AQ62").Value = dt.Rows(0).Item("QCMgrTime")
        End Using
        Dim response As HttpResponse = Me.Response
        Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
        wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
    End Sub
    Protected Sub btnQCManager_Click(sender As Object, e As EventArgs) Handles btnQCManager.Click
        btnQCManager.Text = Session("EmployeeNumber")
        Using cmd = New SqlCommand("dbo.spUpdateAQI3QCDepartment", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
            cmd.Parameters.AddWithValue("@QCMgr", btnQCManager.Text)
            cmd.Parameters.AddWithValue("@QCMgrTime", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            Response.Redirect("~\QCFinal.aspx")
        End Using
    End Sub

    Protected Sub btnEnd_Click(sender As Object, e As EventArgs) Handles btnEnd.Click
        If btnQCIncharge.Text = "-"
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please confirm to QC In-charge.')", true)
            Exit Sub
        End If
        If btnQCManager.Text = "-"
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please confirm to QC manager.')", true)
            Exit Sub
        End If
        Using cmd = New SqlCommand("dbo.spUpdateAQIStatus", AQIConn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "Done")
                cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
            End Using
            Response.Redirect("~\Dashboard.aspx")
    End Sub
End Class