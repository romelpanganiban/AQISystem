Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports GemBox.Spreadsheet
Imports GemBox.Spreadsheet.Drawing
Imports System.Web.Script.Serialization
Imports System.Drawing
Imports System.Text.RegularExpressions
Public Class Dashboard
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        load_important_devices()


        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If

        If Not Me.IsPostBack Then
            LoadQCCloseData()
            LoadQCApprovalList()
            Session("AQISTATUS1") = "QC Approval"

            ' ✅ Load ALL data once and store
            'BindGrid()

            ' ✅ Dropdowns (no change needed)
            Using com As New SqlCommand("select DISTINCT Location from AQI1 WHERE AQIStatus='QC Approval'", AQIconn)
                Dim sd As New SqlDataAdapter(com)
                Dim dt As New DataTable
                sd.Fill(dt)

                CBREQLOCATIONqcfa.DataTextField = "Location"
                CBREQLOCATIONqcfa.DataSource = dt
                CBREQLOCATIONqcfa.DataBind()
            End Using

            CBREQLOCATIONqcfa.Items.Insert(0, New ListItem(""))

            Using com As New SqlCommand("select DISTINCT Location from AQI1 WHERE AQIStatus='Process Incharge'", AQIconn)
                Dim sd As New SqlDataAdapter(com)
                Dim dt As New DataTable
                sd.Fill(dt)

                cblocationPIC.DataTextField = "Location"
                cblocationPIC.DataSource = dt
                cblocationPIC.DataBind()
            End Using

            cblocationPIC.Items.Insert(0, New ListItem(""))

            Using com As New SqlCommand("select DISTINCT Location from AQI1 WHERE AQIStatus='Feedback'", AQIconn)
                Dim sd As New SqlDataAdapter(com)
                Dim dt As New DataTable
                sd.Fill(dt)

                cblocationFP.DataTextField = "Location"
                cblocationFP.DataSource = dt
                cblocationFP.DataBind()
            End Using

            cblocationFP.Items.Insert(0, New ListItem(""))

            Using com As New SqlCommand("select DISTINCT Location from AQI1 WHERE AQIStatus='QC Final Approval'", AQIconn)
                Dim sd As New SqlDataAdapter(com)
                Dim dt As New DataTable
                sd.Fill(dt)

                cblocationQCFA1.DataTextField = "Location"
                cblocationQCFA1.DataSource = dt
                cblocationQCFA1.DataBind()
            End Using

            cblocationQCFA1.Items.Insert(0, New ListItem(""))

            ' ✅ DECLARE storedProc HERE (inside IsPostBack check)
            Dim storedProc As String = ""
            If Session("ProcType1") = "ALL" Then
                storedProc = "dbo.spGetAQI1AllProcess"
            Else
                storedProc = "dbo.spGetAQI1Multi"
            End If

            'Load data to Person Incharge Confirmation
            Using cmd = New SqlCommand(storedProc, AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "Process Incharge")

                ' ✅ FIX: Add parameters safely with null handling
                If Session("ProcType1") <> "ALL" Then
                    For i As Integer = 1 To 13
                        Dim paramValue As String = If(Session("ProcType" & i), "").ToString().Trim()
                        cmd.Parameters.AddWithValue("@FPProcess" & i, paramValue)
                    Next
                End If

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                dgvPIncharge.DataSource = dt
                dgvPIncharge.DataBind()

                For Each row As GridViewRow In dgvPIncharge.Rows
                    Dim deviceName As String = row.Cells(5).Text
                    If deviceNamesArray.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If

                    If deviceNamesArray1.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If
                Next
            End Using

            'Load data to QC Approval
            Using cmd = New SqlCommand(storedProc, AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "QC Approval")

                ' ✅ FIX: Add parameters safely with null handling
                If Session("ProcType1") <> "ALL" Then
                    For i As Integer = 1 To 13
                        Dim paramValue As String = If(Session("ProcType" & i), "").ToString().Trim()
                        cmd.Parameters.AddWithValue("@FPProcess" & i, paramValue)
                    Next
                End If

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                dgvQCApproval.DataSource = dt
                dgvQCApproval.DataBind()

                For Each row As GridViewRow In dgvQCApproval.Rows
                    Dim deviceName As String = row.Cells(6).Text
                    If deviceNamesArray.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If

                    If deviceNamesArray1.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If
                Next
            End Using

            'Load data to Feedback Process
            Using cmd = New SqlCommand(storedProc, AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "Feedback")

                ' ✅ FIX: Add parameters safely with null handling
                If Session("ProcType1") <> "ALL" Then
                    For i As Integer = 1 To 13
                        Dim paramValue As String = If(Session("ProcType" & i), "").ToString().Trim()
                        cmd.Parameters.AddWithValue("@FPProcess" & i, paramValue)
                    Next
                End If

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                dgvFeedbackProcess.DataSource = dt
                dgvFeedbackProcess.DataBind()

                For Each row As GridViewRow In dgvFeedbackProcess.Rows
                    Dim deviceName As String = row.Cells(5).Text
                    If deviceNamesArray.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If

                    If deviceNamesArray1.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If
                Next
            End Using

            Using cmd = New SqlCommand(storedProc, AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "PM TE Confirmation")

                If Session("ProcType1") <> "ALL" Then
                    For i As Integer = 1 To 13
                        Dim paramValue As String = If(Session("ProcType" & i), "").ToString().Trim()
                        cmd.Parameters.AddWithValue("@FPProcess" & i, paramValue)
                    Next
                End If

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                'dgvPMTEConfirmation.DataSource = dt
                'dgvPMTEConfirmation.DataBind()
            End Using

            'Load data to QC Final Approval
            Using cmd = New SqlCommand(storedProc, AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@AQIStatus", "QC Final Approval")


                If Session("ProcType1") <> "ALL" Then
                    For i As Integer = 1 To 13
                        Dim paramValue As String = If(Session("ProcType" & i), "").ToString().Trim()
                        cmd.Parameters.AddWithValue("@FPProcess" & i, paramValue)
                    Next
                End If

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                dgvQCFinalApproval.DataSource = dt
                dgvQCFinalApproval.DataBind()

                For Each row As GridViewRow In dgvQCFinalApproval.Rows
                    Dim deviceName As String = row.Cells(5).Text
                    If deviceNamesArray.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If

                    If deviceNamesArray1.Contains(deviceName) Then
                        row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                        row.ForeColor = System.Drawing.Color.White
                    End If
                Next
            End Using

        End If ' ✅ CLOSE IsPostBack check HERE

        ' ✅ CONNECTION CHECK (outside IsPostBack)
        If AQIconn.State = ConnectionState.Closed Then
            AQIconn.Open()
        End If

        ' ✅ EMPLOYEE CHECK (outside IsPostBack)
        If Session("EmployeeNumber") = Nothing Then
            Response.Redirect("~\Login.aspx")
        End If

        ' ✅ SCROLL POSITION (outside IsPostBack)
        Page.MaintainScrollPositionOnPostBack = True

        ' ✅ VISIBILITY LOGIC ONLY (outside IsPostBack - runs every time)
        If Session("ERole") = "QC" Or Session("ERole") = "QCM" Then
            dgvPIncharge.Columns(2).Visible = False
            dgvQCApproval.Columns(2).Visible = True
            dgvFeedbackProcess.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(2).Visible = True
        ElseIf Session("ERole") = "GL" Or Session("ERole") = "PI" Or Session("ERole") = "PDD" Then
            dgvPIncharge.Columns(2).Visible = True
            dgvQCApproval.Columns(2).Visible = False
            dgvFeedbackProcess.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(1).Visible = False
            dgvQCFinalApproval.Columns(2).Visible = False
        ElseIf Session("ERole") = "ADMINISTRATOR" Then
            dgvPIncharge.Columns(2).Visible = True
            dgvQCApproval.Columns(2).Visible = True
            dgvFeedbackProcess.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(2).Visible = True
        ElseIf Session("ERole") = "PM" Or Session("ERole") = "PMS" Or Session("ERole") = "PMD" Then
            dgvPIncharge.Columns(2).Visible = True
            dgvQCApproval.Columns(2).Visible = True
            dgvFeedbackProcess.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(1).Visible = True
            dgvQCFinalApproval.Columns(2).Visible = True
        End If

    End Sub
    Public Sub load_important_devices()
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("Emaintcon").ConnectionString
        Dim deviceNames As New List(Of String)()
        Dim deviceNames1 As New List(Of String)()

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT [DeviceName] FROM [eMaintenanceSystemDB].[dbo].[MachineKarte_MCD] WHERE isActive = '1'"
            Dim cmd As New SqlCommand(query, conn)
            conn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    deviceNames.Add(reader("DeviceName").ToString())
                End While
            End Using
        End Using

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT [Device] FROM [eMaintenanceSystemDB].[dbo].[MachineKarte_MCD] WHERE isActive = '1'"
            Dim cmd As New SqlCommand(query, conn)
            conn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    deviceNames1.Add(reader("Device").ToString())
                End While
            End Using
        End Using

        ' Convert List to Array
        deviceNamesArray = deviceNames.ToArray()
        deviceNamesArray1 = deviceNames1.ToArray()
    End Sub

    Protected Sub dgvPIncharge_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvPIncharge.RowCommand
        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)

        If e.CommandName = "View" Then


            If ID <> Nothing Then
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    'PRINT DATA USING GEMBOX
                    SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                    Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 1st Page.xlsx"))
                    Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    'Try
                    '    'INSERT Case Picture
                    '    Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                    '        cmd2.CommandType = CommandType.StoredProcedure
                    '        cmd2.Parameters.AddWithValue("@ID", ID)
                    '        Dim da2 = New SqlDataAdapter(cmd2)
                    '        Dim dt2 = New DataTable
                    '        da2.Fill(dt2)
                    '        Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
                    '    End Using
                    '    'GET EXTENSION NAME
                    '    Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                    '    Dim finfo As FileInfo() = dinfo.GetFiles(Session("ControlNo").ToString & ".*")
                    '    Dim l As Integer = finfo.Length
                    '    Dim ext = Path.GetExtension(finfo(0).FullName)
                    '    'PRINT TO FILE
                    '    ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & Session("ControlNo") & ext, "B27", "AS64")
                    'Catch ex As Exception
                    'End Try
                    'Dim response As HttpResponse = Me.Response
                    'Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
                    'wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
                    Try
                        Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                            cmd2.CommandType = CommandType.StoredProcedure
                            cmd2.Parameters.AddWithValue("@ID", ID)
                            Dim da2 = New SqlDataAdapter(cmd2)
                            Dim dt2 = New DataTable
                            da2.Fill(dt2)
                            Session("ControlNo") = dt.Rows(0).Item("ControlNumber").ToString()
                        End Using

                        Dim controlNumbers() As String = Session("ControlNo").ToString().Split(","c)

                        For Each ctrlNo As String In controlNumbers
                            ctrlNo = ctrlNo.Trim()

                            ctrlNo = Regex.Replace(ctrlNo, "\(.*?\)", "").Trim()

                            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                            Dim finfo As FileInfo() = dinfo.GetFiles(ctrlNo & ".*")

                            If finfo.Length > 0 Then
                                Dim ext As String = Path.GetExtension(finfo(0).FullName)

                                ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & ctrlNo & ext, "B27", "AS64")
                            End If
                        Next

                    Catch ex As Exception

                    End Try
                    Dim response As HttpResponse = Me.Response
                    Dim pdfOptions As New PdfSaveOptions() With {
                        .SelectionType = SelectionType.EntireFile
                    }
                    wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
                End Using
            End If
        ElseIf e.CommandName = "Confirm" Then

            Session("AQI1ID") = ID
            Using cmd = New SqlCommand("dbo.spUpdatePIncharge", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                'cmd.Parameters.AddWithValue("@AQIStatus", "QC Approval")
                cmd.Parameters.AddWithValue("@AQIStatus", "Feedback")
                cmd.Parameters.AddWithValue("@ProcessIncharge", Session("EmployeeNumber"))
                cmd.Parameters.AddWithValue("@ProcessInchargeTime", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
                cmd.Parameters.AddWithValue("@ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
            End Using
            Response.Redirect("~\Dashboard.aspx")
        End If
    End Sub


    ''for hovering in gridview

    Protected Sub dgvQCApproval_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvQCApproval.RowCommand

        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
        ' Dim selectedRow As GridViewRow = dgvQCApproval.SelectedRow

        If e.CommandName = "View" Then

            If ID <> Nothing Then

                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    'PRINT DATA USING GEMBOX
                    SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                    Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 1st Page.xlsx"))
                    Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    'Try
                    '    'INSERT Case Picture
                    '    Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                    '        cmd2.CommandType = CommandType.StoredProcedure
                    '        cmd2.Parameters.AddWithValue("@ID", ID)
                    '        Dim da2 = New SqlDataAdapter(cmd2)
                    '        Dim dt2 = New DataTable
                    '        da2.Fill(dt2)
                    '        Session("ControlNo") = dt.Rows(0).Item("ControlNumber")
                    '    End Using
                    '    'GET EXTENSION NAME
                    '    Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                    '    Dim finfo As FileInfo() = dinfo.GetFiles(Session("ControlNo").ToString & ".*")
                    '    Dim l As Integer = finfo.Length
                    '    Dim ext = Path.GetExtension(finfo(0).FullName)
                    '    'PRINT TO FILE
                    '    ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & Session("ControlNo") & ext, "B27", "AS64")
                    'Catch ex As Exception
                    'End Try
                    'Dim response As HttpResponse = Me.Response
                    'Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
                    'wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
                    Try
                        Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                            cmd2.CommandType = CommandType.StoredProcedure
                            cmd2.Parameters.AddWithValue("@ID", ID)
                            Dim da2 = New SqlDataAdapter(cmd2)
                            Dim dt2 = New DataTable
                            da2.Fill(dt2)
                            ' Use the CaseAttached or similar column from dt2 for the correct file name
                            ' For multiple rows, loop through them
                            For Each row As DataRow In dt2.Rows
                                Dim fileName As String = row("CaseAttached").ToString().Trim()
                                If Not String.IsNullOrEmpty(fileName) Then
                                    Dim filePath As String = Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/" & fileName)
                                    If File.Exists(filePath) Then
                                        ws.Pictures.Add(filePath, "B27", "AS64")
                                    Else
                                        ' Optionally fallback: try to find any file with the same base name
                                        Dim baseName As String = Path.GetFileNameWithoutExtension(fileName)
                                        Dim dinfo As New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                                        Dim finfo As FileInfo() = dinfo.GetFiles(baseName & ".*")
                                        If finfo.Length > 0 Then
                                            ws.Pictures.Add(finfo(0).FullName, "B27", "AS64")
                                        End If
                                    End If
                                End If
                            Next
                        End Using
                    Catch ex As Exception

                    End Try
                    Dim response As HttpResponse = Me.Response
                    Dim pdfOptions As New PdfSaveOptions() With {
                        .SelectionType = SelectionType.EntireFile
                    }
                    wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
                End Using
            End If
        ElseIf e.CommandName = "Confirm" Then
            If Session("SEARCHLOT") = "" Then
                Session("AQI1ID") = ID
            Else
                Session("AQI1ID") = Session("SEARCHLOT")
            End If
            Response.Redirect("~\QCApproval.aspx")
        ElseIf e.CommandName = "Edit" Then

            'MessageBox("clicked edit  " & ID)
            updatecontrolnumber = ID
            Response.Redirect("~\QCApprovaUpdate.aspx")
        End If
    End Sub

    'added by vincent 7/5/2023 for viewing variables
    Private Sub MessageBox(ByVal msg As String)
        ''Messagebox  alert popup
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine &
               "window.alert('" + msg + "')</script>"
        Page.Controls.Add(lbl)
    End Sub
    'added by 13486
    Protected Sub ddlActions_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim ddl = CType(sender, DropDownList)
        Dim row = CType(ddl.NamingContainer, GridViewRow)

        Dim hid = CType(row.FindControl("hidRowId"), HiddenField)
        Dim id As String = If(hid IsNot Nothing, hid.Value, Nothing)

        Select Case ddl.SelectedValue
            Case "4M"
                Handle4MAnalysis(id)
            Case "TREATMENT"
                HandleTreatment(id)
        End Select

        ' Reset dropdown to the placeholder
        ddl.ClearSelection()
        Dim placeholder = ddl.Items.FindByValue("")
        If placeholder IsNot Nothing Then placeholder.Selected = True
    End Sub

    Private Sub Handle4MAnalysis(id As String)
        ' TODO: implement your 4M analysis flow
        ' e.g. Response.Redirect($"FourMAnalysis.aspx?id={id}")
    End Sub

    Private Sub HandleTreatment(id As String)
        ' TODO: implement your treatment flow
        ' e.g. Response.Redirect($"Treatment.aspx?id={id}")
    End Sub


    'approval
    Protected Sub dgvQCFinalApproval_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "View" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            If ID <> Nothing Then
                SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI All.xlsx"))
                'Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
                Dim ws As ExcelWorksheet
                Dim Attachment As ExcelWorksheet
                'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
                Attachment = wb.Worksheets(3)
                'PAGE 1
                ws = wb.Worksheets(0)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                'PAGE 2
                ws = wb.Worksheets(1)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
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

                    'If dt.Rows.Count <= 15 Then
                    '    For i = 0 To dt.Rows.Count - 1
                    '        If dt.Rows(i).Item("DiscoveryLot") = 0 Then
                    '            ws.Cells("B" & (31 + i)).Value = "★"
                    '        Else
                    '            ws.Cells("B" & (31 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
                    '        End If
                    '        ws.Cells("D" & (31 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                    '        ws.Cells("F" & (31 + i)).Value = dt.Rows(i).Item("Package")
                    '        ws.Cells("I" & (31 + i)).Value = dt.Rows(i).Item("DeviceName")
                    '        ws.Cells("O" & (31 + i)).Value = dt.Rows(i).Item("LotNumber")
                    '        ws.Cells("U" & (31 + i)).Value = dt.Rows(i).Item("GoodQty")
                    '        ws.Cells("Y" & (31 + i)).Value = dt.Rows(i).Item("NGQty")
                    '        If dt.Rows(i).Item("HasuuSplit") = "No" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (31 + i), "AB" & (31 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (31 + i), "AD" & (31 + i))
                    '        End If
                    '        If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (31 + i), "AF" & (31 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (31 + i), "AH" & (31 + i))
                    '        End If
                    '        ws.Cells("AI" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                    '        ws.Cells("AL" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                    '        ws.Cells("AO" & (31 + i)).Value = dt.Rows(i).Item("Remarks")
                    '    Next
                    'Else
                    '    For i = 0 To dt.Rows.Count - 1
                    '        If dt.Rows(i).Item("DiscoveryLot") = 0 Then
                    '            ws.Cells("B" & (4 + i)).Value = "★"
                    '        Else
                    '            ws.Cells("B" & (4 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
                    '        End If
                    '        Attachment.Cells("D" & (4 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                    '        Attachment.Cells("F" & (4 + i)).Value = dt.Rows(i).Item("Package")
                    '        Attachment.Cells("I" & (4 + i)).Value = dt.Rows(i).Item("DeviceName")
                    '        Attachment.Cells("O" & (4 + i)).Value = dt.Rows(i).Item("LotNumber")
                    '        Attachment.Cells("U" & (4 + i)).Value = dt.Rows(i).Item("GoodQty")
                    '        Attachment.Cells("Y" & (4 + i)).Value = dt.Rows(i).Item("NGQty")
                    '        If dt.Rows(i).Item("HasuuSplit") = "No" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (4 + i), "AB" & (4 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (4 + i), "AD" & (4 + i))
                    '        End If
                    '        If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (4 + i), "AF" & (4 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (4 + i), "AH" & (4 + i))
                    '        End If
                    '        Attachment.Cells("AI" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                    '        Attachment.Cells("AL" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                    '        Attachment.Cells("AO" & (4 + i)).Value = dt.Rows(i).Item("Remarks")
                    '    Next
                    'End If
                End Using
                'PAGE 3
                ws = wb.Worksheets(2)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    If dt.Rows(0).Item("CountOutCauseAnnexDoc") = "None" Then
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG44", "AH44")
                    ElseIf dt.Rows(0).Item("CountOutCauseAnnexDoc") = "Yes" Then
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
                    ws = wb.Worksheets(1)
                    ' ws.Cells("AE59").Value = dt.Rows(0).Item("PDPRIncharge")
                    'ws.Cells("AG62").Value = dt.Rows(0).Item("PDPRInchargeTime")
                End Using
                Try
                    'INSERT Case Picture
                    Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                        cmd2.CommandType = CommandType.StoredProcedure
                        cmd2.Parameters.AddWithValue("@ID", ID)
                        Dim da2 = New SqlDataAdapter(cmd2)
                        Dim dt2 = New DataTable
                        da2.Fill(dt2)
                        Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
                    End Using
                    'GET EXTENSION NAME
                    Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                    Dim finfo As FileInfo() = dinfo.GetFiles(Session("ControlNo").ToString & ".*")
                    Dim l As Integer = finfo.Length
                    Dim ext = Path.GetExtension(finfo(0).FullName)
                    'PRINT TO FILE
                    ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & Session("ControlNo") & ext, "B27", "AS64")
                Catch ex As Exception
                End Try
                Dim response As HttpResponse = Me.Response
                Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
                wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
            End If
        ElseIf e.CommandName = "Confirm" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            Session("AQI1ID") = ID
            Response.Redirect("~\QCFinal.aspx")
        ElseIf e.CommandName = "Return" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            Session("AQI1ID") = ID
            Response.Redirect("~\QCReturn.aspx")
        ElseIf e.CommandName = "LotTreatmentForms" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            MessageBox("Lot Treatment clicked: " & ID)
            If ID <> Nothing Then
                Using cmd = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    lblControlNo.Text = dt.Rows(0).Item("ControlNumber")
                End Using
                MPELotTreatmentForms.Show()
            End If
        ElseIf e.CommandName = "4MForms" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            If ID <> Nothing Then
                Using cmd = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    lblControlNo4M.Text = dt.Rows(0).Item("ControlNumber")
                End Using
                MPEFourMForms.Show()
            End If
            ' MessageBox("4M clicked: " & ID)
        End If
    End Sub

    'close
    Protected Sub dgvQCClose_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvQCClose.RowCommand
        If e.CommandName = "View" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            If ID <> Nothing Then
                SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI All.xlsx"))
                'Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
                Dim ws As ExcelWorksheet
                Dim Attachment As ExcelWorksheet
                'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
                Attachment = wb.Worksheets(3)
                'PAGE 1
                ws = wb.Worksheets(0)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                'PAGE 2
                ws = wb.Worksheets(1)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    'PRINT DATA USING GEMBOX
                    'If dt.Rows.Count <= 15 Then
                    '    For i = 0 To dt.Rows.Count - 1
                    '        If dt.Rows(i).Item("DiscoveryLot") = 0 Then
                    '            ws.Cells("B" & (31 + i)).Value = "★"
                    '        Else
                    '            ws.Cells("B" & (31 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
                    '        End If
                    '        ws.Cells("D" & (31 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                    '        ws.Cells("F" & (31 + i)).Value = dt.Rows(i).Item("Package")
                    '        ws.Cells("I" & (31 + i)).Value = dt.Rows(i).Item("DeviceName")
                    '        ws.Cells("O" & (31 + i)).Value = dt.Rows(i).Item("LotNumber")
                    '        ws.Cells("U" & (31 + i)).Value = dt.Rows(i).Item("GoodQty")
                    '        ws.Cells("Y" & (31 + i)).Value = dt.Rows(i).Item("NGQty")
                    '        If dt.Rows(i).Item("HasuuSplit") = "No" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (31 + i), "AB" & (31 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (31 + i), "AD" & (31 + i))
                    '        End If
                    '        If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (31 + i), "AF" & (31 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                    '            ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (31 + i), "AH" & (31 + i))
                    '        End If
                    '        ws.Cells("AI" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                    '        ws.Cells("AL" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                    '        ws.Cells("AO" & (31 + i)).Value = dt.Rows(i).Item("Remarks")
                    '    Next
                    'Else
                    '    For i = 0 To dt.Rows.Count - 1
                    '        If dt.Rows(i).Item("DiscoveryLot") = 0 Then
                    '            ws.Cells("B" & (4 + i)).Value = "★"
                    '        Else
                    '            ws.Cells("B" & (4 + i)).Value = dt.Rows(i).Item("DiscoveryLot")
                    '        End If
                    '        Attachment.Cells("D" & (4 + i)).Value = Format(dt.Rows(i).Item("PDDate"), "MM/dd")
                    '        Attachment.Cells("F" & (4 + i)).Value = dt.Rows(i).Item("Package")
                    '        Attachment.Cells("I" & (4 + i)).Value = dt.Rows(i).Item("DeviceName")
                    '        Attachment.Cells("O" & (4 + i)).Value = dt.Rows(i).Item("LotNumber")
                    '        Attachment.Cells("U" & (4 + i)).Value = dt.Rows(i).Item("GoodQty")
                    '        Attachment.Cells("Y" & (4 + i)).Value = dt.Rows(i).Item("NGQty")
                    '        If dt.Rows(i).Item("HasuuSplit") = "No" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (4 + i), "AB" & (4 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (4 + i), "AD" & (4 + i))
                    '        End If
                    '        If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (4 + i), "AF" & (4 + i))
                    '        ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                    '            Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (4 + i), "AH" & (4 + i))
                    '        End If
                    '        Attachment.Cells("AI" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                    '        Attachment.Cells("AL" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                    '        Attachment.Cells("AO" & (4 + i)).Value = dt.Rows(i).Item("Remarks")
                    '    Next
                    'End If
                End Using
                'PAGE 3
                ws = wb.Worksheets(2)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    If dt.Rows(0).Item("CountOutCauseAnnexDoc") = "None" Then
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG44", "AH44")
                    ElseIf dt.Rows(0).Item("CountOutCauseAnnexDoc") = "Yes" Then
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
                    ws = wb.Worksheets(1)
                    ws.Cells("AE59").Value = dt.Rows(0).Item("PDPRIncharge")
                    ws.Cells("AG62").Value = dt.Rows(0).Item("PDPRInchargeTime")
                End Using
                Try
                    'INSERT Case Picture
                    Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                        cmd2.CommandType = CommandType.StoredProcedure
                        cmd2.Parameters.AddWithValue("@ID", ID)
                        Dim da2 = New SqlDataAdapter(cmd2)
                        Dim dt2 = New DataTable
                        da2.Fill(dt2)
                        Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
                    End Using
                    'GET EXTENSION NAME
                    Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                    Dim finfo As FileInfo() = dinfo.GetFiles(Session("ControlNo").ToString & ".*")
                    Dim l As Integer = finfo.Length
                    Dim ext = Path.GetExtension(finfo(0).FullName)
                    'PRINT TO FILE
                    ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & Session("ControlNo") & ext, "B27", "AS64")
                Catch ex As Exception
                End Try
                Dim response As HttpResponse = Me.Response
                Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
                wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
                ' ✅ SAVE Excel → PDF (Memory)

                'Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}

                'Dim mainPdfStream As New MemoryStream()
                'wb.Save(mainPdfStream, pdfOptions)
                'mainPdfStream.Position = 0



                '' ✅ COLLECT ALL ATTACHMENTS (from your buttons)
                'Dim pdfList As New List(Of String)

                'If File.Exists(fuOccCcolumcont) Then pdfList.Add(fuOccCcolumcont)
                'If File.Exists(fuCOccCcolumcont) Then pdfList.Add(fuCOccCcolumcont)
                'If File.Exists(fuOutCcolumcont) Then pdfList.Add(fuOutCcolumcont)
                'If File.Exists(fuCOutCcolumcont) Then pdfList.Add(fuCOutCcolumcont)
                'If File.Exists(fuLotSlipCcolumcont) Then pdfList.Add(fuLotSlipCcolumcont)
                'If File.Exists(fuWorkRecordCcolumcont) Then pdfList.Add(fuWorkRecordCcolumcont)
                'If File.Exists(fuPMRecordCcolumcont) Then pdfList.Add(fuPMRecordCcolumcont)
                'If File.Exists(fuInspRecordCcolumcont) Then pdfList.Add(fuInspRecordCcolumcont)
                'If File.Exists(fuDASheetCcolumcont) Then pdfList.Add(fuDASheetCcolumcont)

                '' ✅ MERGE ALL PDFs
                'Dim finalStream As MemoryStream = MergePDFs(mainPdfStream, pdfList)

                'Response.Clear()
                'Response.ContentType = "application/pdf"
                'Response.AddHeader("content-disposition", "attachment; filename=AQI-FULL.pdf")
                'Response.BinaryWrite(finalStream.ToArray())
                'Response.End()

            End If
        End If
    End Sub


    'Private Function MergePDFs(mainPdf As MemoryStream, files As List(Of String)) As MemoryStream

    '    Dim output As New MemoryStream()

    '    Dim document As New Document()
    '    Dim copy As New PdfSmartCopy(document, output)

    '    document.Open()

    '    ' ✅ Add main Excel PDF
    '    Dim readerMain As New PdfReader(mainPdf)
    '    For i = 1 To readerMain.NumberOfPages
    '        copy.AddPage(copy.GetImportedPage(readerMain, i))
    '    Next
    '    copy.FreeReader(readerMain)
    '    readerMain.Close()

    '    ' ✅ Add all attachments
    '    For Each filePath In files
    '        If File.Exists(filePath) Then
    '            Dim reader As New PdfReader(filePath)
    '            For i = 1 To reader.NumberOfPages
    '                copy.AddPage(copy.GetImportedPage(reader, i))
    '            Next
    '            copy.FreeReader(reader)
    '            reader.Close()
    '        End If
    '    Next

    '    document.Close()

    '    output.Position = 0
    '    Return output
    'End Function


    Protected Sub dgvQCApprovalList_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvQCApprovalList.RowCommand
        Dim ID As Integer = 0

        ' CommandArgument already contains the ID, not the row index!
        Try
            ID = Convert.ToInt32(e.CommandArgument)
        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Error: " & ex.Message & "')", True)
            Return
        End Try

        If ID = 0 Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('No ID selected')", True)
            Return
        End If

        If e.CommandName = "View" Then
            If ID <> Nothing Then
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    'PRINT DATA USING GEMBOX

                    If dt.Rows.Count = 0 Then
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('No data found for selected ID')", True)
                        Return
                    End If

                    SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                    Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 1st Page.xlsx"))
                    Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    Try
                        Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                            cmd2.CommandType = CommandType.StoredProcedure
                            cmd2.Parameters.AddWithValue("@ID", ID)
                            Dim da2 = New SqlDataAdapter(cmd2)
                            Dim dt2 = New DataTable
                            da2.Fill(dt2)
                            Session("ControlNo") = dt.Rows(0).Item("ControlNumber").ToString()
                        End Using

                        Dim controlNumbers() As String = Session("ControlNo").ToString().Split(","c)

                        For Each ctrlNo As String In controlNumbers
                            ctrlNo = ctrlNo.Trim()

                            ctrlNo = Regex.Replace(ctrlNo, "\(.*?\)", "").Trim()

                            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                            Dim finfo As FileInfo() = dinfo.GetFiles(ctrlNo & ".*")

                            If finfo.Length > 0 Then
                                Dim ext As String = Path.GetExtension(finfo(0).FullName)

                                ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & ctrlNo & ext, "B27", "AS64")
                            End If
                        Next

                    Catch ex As Exception

                    End Try
                    Dim response As HttpResponse = Me.Response
                    Dim pdfOptions As New PdfSaveOptions() With {
                    .SelectionType = SelectionType.EntireFile
                }
                    wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
                End Using
            End If

        ElseIf e.CommandName = "Return" Then
            Session("AQI1ID") = ID
            Dim ReturnMess As String
            Using cmd = New SqlCommand("dbo.spGetAQI1QCRemarks", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                Try
                    ReturnMess = dt.Rows(0).Item("QCRemarks").ToString
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('" & ReturnMess & "')", True)
                Catch ex As Exception
                End Try
            End Using

            'ElseIf e.CommandName = "Confirm" Then
            '    Session("AQI1ID") = ID

            '    Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
            '        cmd.CommandType = CommandType.StoredProcedure
            '        cmd.Parameters.AddWithValue("@IsActive", True)
            '        cmd.Parameters.AddWithValue("@ID", ID)

            '        Dim da = New SqlDataAdapter(cmd)
            '        Dim dt = New DataTable
            '        da.Fill(dt)
            '        'GET CONTROL NO
            '        Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
            '            cmd2.CommandType = CommandType.StoredProcedure
            '            cmd2.Parameters.AddWithValue("@ID", ID)

            '            Dim da2 = New SqlDataAdapter(cmd2)
            '            Dim dt2 = New DataTable
            '            da2.Fill(dt2)

            '            Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
            '        End Using
            '        Session("LotNumber") = dt.Rows(0).Item("LotNumber")
            '        Session("Process") = dt.Rows(0).Item("FPProcess")
            '        Session("FPMachine") = dt.Rows(0).Item("FPMachine")
            '        Using cmd1 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
            '            cmd1.CommandType = CommandType.StoredProcedure
            '            cmd1.Parameters.AddWithValue("@AQI1ID", ID)

            '            Dim da1 = New SqlDataAdapter(cmd1)
            '            Dim dt1 = New DataTable
            '            da1.Fill(dt1)

            '            If dt1.Rows.Count > 0 Then
            '                Response.Redirect("~\LotTreatmentResult.aspx")
            '            Else
            '                Response.Redirect("~\FeedbackProcess.aspx")
            '            End If
            '        End Using
            '    End Using

        ElseIf e.CommandName = "Confirm" Then
            Session("AQI1ID") = ID

            Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@ID", ID)

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)

                Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@ID", ID)

                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)

                    If dt2.Rows.Count > 0 Then
                        Session("ControlNo") = dt2.Rows(0)("ControlNumber")
                    End If
                End Using

                If dt.Rows.Count > 0 Then
                    Session("LotNumber") = dt.Rows(0)("LotNumber")
                    Session("Process") = dt.Rows(0)("FPProcess")
                    Session("FPMachine") = dt.Rows(0)("FPMachine")
                End If

                Using cmd1 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
                    cmd1.CommandType = CommandType.StoredProcedure
                    cmd1.Parameters.AddWithValue("@AQI1ID", ID)

                    'cmd1.Parameters.AddWithValue("@ProcessName", Session("Process").ToString().Trim())

                    Dim da1 = New SqlDataAdapter(cmd1)
                    Dim dt1 = New DataTable
                    da1.Fill(dt1)

                    If dt1.Rows.Count > 0 Then
                        Response.Redirect("~/LotTreatmentResult.aspx", False)
                    Else
                        Response.Redirect("~/FeedbackProcess.aspx", False)
                    End If

                    Context.ApplicationInstance.CompleteRequest()
                End Using
            End Using


        ElseIf e.CommandName = "LotTreatmentSign" Then
            Session("AQI1ID") = ID
            Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                If dt.Rows.Count > 0 Then
                    If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                        Response.Redirect("~\LotTreatmentConfirmation.aspx")
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is not yet done.')", True)
                    End If
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up Lot Treatment first.')", True)
                End If
            End Using

        ElseIf e.CommandName = "4MSign" Then
            Session("AQI1ID") = ID
            Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                If dt.Rows.Count > 0 Then
                    If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                        Response.Redirect("~\FourMConfirmation.aspx")
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M analysis is not yet done.')", True)
                    End If
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up 4M Analysis first.')", True)
                End If
            End Using
        End If
    End Sub

    Protected Sub dgvFeedbackProcess_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvFeedbackProcess.RowCommand
        Dim ID As Integer = 0

        ' CommandArgument already contains the ID, not the row index!
        Try
            ID = Convert.ToInt32(e.CommandArgument)
        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Error: " & ex.Message & "')", True)
            Return
        End Try

        If ID = 0 Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('No ID selected')", True)
            Return
        End If

        If e.CommandName = "View" Then
            If ID <> Nothing Then
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    'PRINT DATA USING GEMBOX

                    If dt.Rows.Count = 0 Then
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('No data found for selected ID')", True)
                        Return
                    End If

                    SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                    Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 1st Page.xlsx"))
                    Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    'ws.Cells("AQ18").Value = Format(dt.Rows(0).Item("ProcessInchargeTime"), "yyyy-MM-dd HH:mm:ss")

                    Dim val = dt.Rows(0)("ProcessInchargeTime")

                    ws.Cells("AQ18").Value =
                        If(IsDBNull(val), "",
                           Convert.ToDateTime(val).ToString("yyyy-MM-dd HH:mm:ss"))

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
                    Try
                        Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                            cmd2.CommandType = CommandType.StoredProcedure
                            cmd2.Parameters.AddWithValue("@ID", ID)
                            Dim da2 = New SqlDataAdapter(cmd2)
                            Dim dt2 = New DataTable
                            da2.Fill(dt2)
                            Session("ControlNo") = dt.Rows(0).Item("ControlNumber").ToString()
                        End Using

                        Dim controlNumbers() As String = Session("ControlNo").ToString().Split(","c)

                        For Each ctrlNo As String In controlNumbers
                            ctrlNo = ctrlNo.Trim()

                            ctrlNo = Regex.Replace(ctrlNo, "\(.*?\)", "").Trim()

                            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
                            Dim finfo As FileInfo() = dinfo.GetFiles(ctrlNo & ".*")

                            If finfo.Length > 0 Then
                                Dim ext As String = Path.GetExtension(finfo(0).FullName)

                                ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & ctrlNo & ext, "B27", "AS64")
                            End If
                        Next

                    Catch ex As Exception

                    End Try
                    Dim response As HttpResponse = Me.Response
                    Dim pdfOptions As New PdfSaveOptions() With {
                    .SelectionType = SelectionType.EntireFile
                }
                    wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
                End Using
            End If

        ElseIf e.CommandName = "Return" Then
            Session("AQI1ID") = ID
            Dim ReturnMess As String
            Using cmd = New SqlCommand("dbo.spGetAQI1QCRemarks", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                Try
                    ReturnMess = dt.Rows(0).Item("QCRemarks").ToString
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('" & ReturnMess & "')", True)
                Catch ex As Exception
                End Try
            End Using

            'ElseIf e.CommandName = "Confirm" Then
            '    Session("AQI1ID") = ID

            '    Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
            '        cmd.CommandType = CommandType.StoredProcedure
            '        cmd.Parameters.AddWithValue("@IsActive", True)
            '        cmd.Parameters.AddWithValue("@ID", ID)

            '        Dim da = New SqlDataAdapter(cmd)
            '        Dim dt = New DataTable
            '        da.Fill(dt)
            '        'GET CONTROL NO
            '        Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
            '            cmd2.CommandType = CommandType.StoredProcedure
            '            cmd2.Parameters.AddWithValue("@ID", ID)

            '            Dim da2 = New SqlDataAdapter(cmd2)
            '            Dim dt2 = New DataTable
            '            da2.Fill(dt2)

            '            Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
            '        End Using
            '        Session("LotNumber") = dt.Rows(0).Item("LotNumber")
            '        Session("Process") = dt.Rows(0).Item("FPProcess")
            '        Session("FPMachine") = dt.Rows(0).Item("FPMachine")
            '        Using cmd1 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
            '            cmd1.CommandType = CommandType.StoredProcedure
            '            cmd1.Parameters.AddWithValue("@AQI1ID", ID)

            '            Dim da1 = New SqlDataAdapter(cmd1)
            '            Dim dt1 = New DataTable
            '            da1.Fill(dt1)

            '            If dt1.Rows.Count > 0 Then
            '                Response.Redirect("~\LotTreatmentResult.aspx")
            '            Else
            '                Response.Redirect("~\FeedbackProcess.aspx")
            '            End If
            '        End Using
            '    End Using

        ElseIf e.CommandName = "Confirm" Then
            Session("AQI1ID") = ID

            Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IsActive", True)
                cmd.Parameters.AddWithValue("@ID", ID)

                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)

                Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                    cmd2.CommandType = CommandType.StoredProcedure
                    cmd2.Parameters.AddWithValue("@ID", ID)

                    Dim da2 = New SqlDataAdapter(cmd2)
                    Dim dt2 = New DataTable
                    da2.Fill(dt2)

                    If dt2.Rows.Count > 0 Then
                        Session("ControlNo") = dt2.Rows(0)("ControlNumber")
                    End If
                End Using

                If dt.Rows.Count > 0 Then
                    Session("LotNumber") = dt.Rows(0)("LotNumber")
                    Session("Process") = dt.Rows(0)("FPProcess")
                    Session("FPMachine") = dt.Rows(0)("FPMachine")
                End If

                Using cmd1 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
                    cmd1.CommandType = CommandType.StoredProcedure
                    cmd1.Parameters.AddWithValue("@AQI1ID", ID)

                    'cmd1.Parameters.AddWithValue("@ProcessName", Session("Process").ToString().Trim())

                    Dim da1 = New SqlDataAdapter(cmd1)
                    Dim dt1 = New DataTable
                    da1.Fill(dt1)

                    If dt1.Rows.Count > 0 Then
                        Response.Redirect("~/LotTreatmentResult.aspx", False)
                    Else
                        Response.Redirect("~/FeedbackProcess.aspx", False)
                    End If

                    Context.ApplicationInstance.CompleteRequest()
                End Using
            End Using


        ElseIf e.CommandName = "LotTreatmentSign" Then
            Session("AQI1ID") = ID
            Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                If dt.Rows.Count > 0 Then
                    If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                        Response.Redirect("~\LotTreatmentConfirmation.aspx")
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is not yet done.')", True)
                    End If
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up Lot Treatment first.')", True)
                End If
            End Using

        ElseIf e.CommandName = "4MSign" Then
            Session("AQI1ID") = ID
            Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", ID)
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                If dt.Rows.Count > 0 Then
                    If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
                        Response.Redirect("~\FourMConfirmation.aspx")
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M analysis is not yet done.')", True)
                    End If
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up 4M Analysis first.')", True)
                End If
            End Using
        End If
    End Sub

    'Protected Sub dgvFeedbackProcess_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvFeedbackProcess.RowCommand
    '    If e.CommandName = "View" Then
    '        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
    '        If ID <> Nothing Then
    '            Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
    '                cmd.CommandType = CommandType.StoredProcedure
    '                cmd.Parameters.AddWithValue("@IsActive", True)
    '                cmd.Parameters.AddWithValue("@ID", ID)
    '                Dim da = New SqlDataAdapter(cmd)
    '                Dim dt = New DataTable
    '                da.Fill(dt)
    '                'PRINT DATA USING GEMBOX
    '                SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
    '                Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI 1st Page.xlsx"))
    '                Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
    '                ws.Cells("AO10").Value = dt.Rows(0).Item("IssuedBy")
    '                ws.Cells("AQ13").Value = Format(dt.Rows(0).Item("DateAdded"), "yyyy-MM-dd HH:mm:ss")
    '                ws.Cells("E5").Value = dt.Rows(0).Item("ControlNumber")
    '                ws.Cells("M7").Value = dt.Rows(0).Item("DPDivDept")
    '                ws.Cells("S7").Value = dt.Rows(0).Item("DPSection")
    '                ws.Cells("Y7").Value = dt.Rows(0).Item("DPProcess")
    '                ws.Cells("AD7").Value = dt.Rows(0).Item("DPMachine")
    '                ws.Cells("AI7").Value = Format(dt.Rows(0).Item("DateAdded"), "yyyy-MM-dd HH:mm:ss")
    '                ws.Cells("M8").Value = dt.Rows(0).Item("FPDivDept")
    '                ws.Cells("S8").Value = dt.Rows(0).Item("FPSection")
    '                ws.Cells("Y8").Value = dt.Rows(0).Item("FPProcess")
    '                ws.Cells("AD8").Value = dt.Rows(0).Item("FPMachine")
    '                If dt.Rows(0).Item("Andon") = "YES" Then
    '                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AL4", "AM4")
    '                Else
    '                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AO4", "AP4")
    '                End If
    '                ws.Cells("AE5").Value = dt.Rows(0).Item("AndonPerson1")
    '                ws.Cells("AH5").Value = dt.Rows(0).Item("AndonPerson2")
    '                ws.Cells("AK5").Value = dt.Rows(0).Item("AndonPerson3")
    '                ws.Cells("AN5").Value = dt.Rows(0).Item("AndonPerson4")
    '                ws.Cells("AQ5").Value = dt.Rows(0).Item("AndonPerson5")
    '                ws.Cells("D10").Value = dt.Rows(0).Item("OCCase")
    '                ws.Cells("O16").Value = dt.Rows(0).Item("CondAndTrend")
    '                If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
    '                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "U18", "V18")
    '                Else
    '                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "X18", "Z18")
    '                End If
    '                ws.Cells("AC18").Value = dt.Rows(0).Item("OccurenceTrendText")
    '                ws.Cells("AB10").Value = Format(dt.Rows(0).Item("OccDate"), "yyyy-MM-dd")
    '                ws.Cells("H16").Value = dt.Rows(0).Item("ORPn")
    '                ws.Cells("L16").Value = dt.Rows(0).Item("ORN")
    '                ws.Cells("J18").Value = (CInt(dt.Rows(0).Item("ORPn")) / CInt(dt.Rows(0).Item("ORN"))) * 100
    '                ws.Cells("D13").Value = dt.Rows(0).Item("Package")
    '                ws.Cells("O13").Value = dt.Rows(0).Item("Device")
    '                ws.Cells("AB13").Value = dt.Rows(0).Item("LotNumber")
    '                ws.Cells("AO15").Value = dt.Rows(0).Item("ProcessIncharge")
    '                ws.Cells("AQ18").Value = Format(dt.Rows(0).Item("ProcessInchargeTime"), "yyyy-MM-dd HH:mm:ss")
    '                If dt.Rows(0).Item("DefectMode") = "Critical" Then
    '                    ws.Cells("C22").Value = "✓"
    '                ElseIf dt.Rows(0).Item("DefectMode") = "Major" Then
    '                    ws.Cells("G22").Value = "✓"
    '                ElseIf dt.Rows(0).Item("DefectMode") = "Minor" Then
    '                    ws.Cells("K22").Value = "✓"
    '                End If
    '                If dt.Rows(0).Item("InvOnAffLot") = "Need" Then
    '                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "D25", "E25")
    '                ElseIf dt.Rows(0).Item("InvOnAffLot") = "No Need" Then
    '                    ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "I25", "K25")
    '                End If
    '                If dt.Rows(0).Item("LT100PercentInsp") = True Then
    '                    ws.Cells("N22").Value = "✓"
    '                Else
    '                    ws.Cells("N22").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LTXray") = True Then
    '                    ws.Cells("R22").Value = "✓"
    '                Else
    '                    ws.Cells("R22").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LTEpinSorting") = True Then
    '                    ws.Cells("V22").Value = "✓"
    '                Else
    '                    ws.Cells("V22").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LTLotSplit") = True Then
    '                    ws.Cells("AA22").Value = "✓"
    '                Else
    '                    ws.Cells("AA22").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LTQAT") = True Then
    '                    ws.Cells("N23").Value = "✓"
    '                Else
    '                    ws.Cells("N23").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LT100PercentReflow") = True Then
    '                    ws.Cells("R23").Value = "✓"
    '                Else
    '                    ws.Cells("R23").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LT100PercentRetest") = True Then
    '                    ws.Cells("V23").Value = "✓"
    '                Else
    '                    ws.Cells("V23").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LTLotOut") = True Then
    '                    ws.Cells("AA23").Value = "✓"
    '                Else
    '                    ws.Cells("AA23").Value = ""
    '                End If
    '                If dt.Rows(0).Item("LTOther1") = True Then
    '                    ws.Cells("N24").Value = "✓"
    '                Else
    '                    ws.Cells("N24").Value = ""
    '                End If
    '                ws.Cells("R24").Value = dt.Rows(0).Item("LTOther1Text")
    '                If dt.Rows(0).Item("LTOther2") = True Then
    '                    ws.Cells("N25").Value = "✓"
    '                Else
    '                    ws.Cells("N25").Value = ""
    '                End If
    '                ws.Cells("R25").Value = dt.Rows(0).Item("LTOther2Text")
    '                If dt.Rows(0).Item("TAPMRequest") = True Then
    '                    ws.Cells("AD22").Value = "✓"
    '                Else
    '                    ws.Cells("AD22").Value = ""
    '                End If
    '                If dt.Rows(0).Item("TABanLabelIssue") = True Then
    '                    ws.Cells("AI22").Value = "✓"
    '                Else
    '                    ws.Cells("AI22").Value = ""
    '                End If
    '                If dt.Rows(0).Item("TAMachineStop") = True Then
    '                    ws.Cells("AD23").Value = "✓"
    '                Else
    '                    ws.Cells("AD23").Value = ""
    '                End If
    '                If dt.Rows(0).Item("TAShipmentBand") = True Then
    '                    ws.Cells("AI23").Value = "✓"
    '                Else
    '                    ws.Cells("AI23").Value = ""
    '                End If
    '                If dt.Rows(0).Item("TAOther") = True Then
    '                    ws.Cells("AD24").Value = "✓"
    '                Else
    '                    ws.Cells("AD24").Value = ""
    '                End If
    '                ws.Cells("AF25").Value = dt.Rows(0).Item("TAOtherText")
    '                ws.Cells("AO22").Value = dt.Rows(0).Item("InstructedBy")
    '                ws.Cells("AQ25").Value = Format(dt.Rows(0).Item("InstructedByTime"), "yyyy-MM-dd HH:mm:ss")
    '                'Try
    '                '    'INSERT Case Picture
    '                '    Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
    '                '        cmd2.CommandType = CommandType.StoredProcedure
    '                '        cmd2.Parameters.AddWithValue("@ID", ID)
    '                '        Dim da2 = New SqlDataAdapter(cmd2)
    '                '        Dim dt2 = New DataTable
    '                '        da2.Fill(dt2)
    '                '        Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
    '                '    End Using
    '                '    'GET EXTENSION NAME
    '                '    Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
    '                '    Dim finfo As FileInfo() = dinfo.GetFiles(Session("ControlNo").ToString & ".*")
    '                '    Dim l As Integer = finfo.Length
    '                '    Dim ext = Path.GetExtension(finfo(0).FullName)
    '                '    'PRINT TO FILE
    '                '    ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & Session("ControlNo") & ext, "B27", "AS64")
    '                'Catch ex As Exception
    '                'End Try
    '                'Dim response As HttpResponse = Me.Response
    '                'Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
    '                'wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
    '                Try
    '                    Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
    '                        cmd2.CommandType = CommandType.StoredProcedure
    '                        cmd2.Parameters.AddWithValue("@ID", ID)
    '                        Dim da2 = New SqlDataAdapter(cmd2)
    '                        Dim dt2 = New DataTable
    '                        da2.Fill(dt2)
    '                        Session("ControlNo") = dt.Rows(0).Item("ControlNumber").ToString()
    '                    End Using

    '                    Dim controlNumbers() As String = Session("ControlNo").ToString().Split(","c)

    '                    For Each ctrlNo As String In controlNumbers
    '                        ctrlNo = ctrlNo.Trim()

    '                        ctrlNo = Regex.Replace(ctrlNo, "\(.*?\)", "").Trim()

    '                        Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/"))
    '                        Dim finfo As FileInfo() = dinfo.GetFiles(ctrlNo & ".*")

    '                        If finfo.Length > 0 Then
    '                            Dim ext As String = Path.GetExtension(finfo(0).FullName)

    '                            ws.Pictures.Add(Server.MapPath("~/AQI SYSTEM/Request - Occurence Case/") & ctrlNo & ext, "B27", "AS64")
    '                        End If
    '                    Next

    '                Catch ex As Exception

    '                End Try
    '                Dim response As HttpResponse = Me.Response
    '                Dim pdfOptions As New PdfSaveOptions() With {
    '                    .SelectionType = SelectionType.EntireFile
    '                }
    '                wb.Save(response, "AQI" & My.Computer.Name & ".pdf", pdfOptions)
    '            End Using
    '        End If
    '    ElseIf e.CommandName = "Return" Then
    '        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
    '        Session("AQI1ID") = ID
    '        Dim ReturnMess As String
    '        Using cmd = New SqlCommand("dbo.spGetAQI1QCRemarks", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@ID", ID)
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            Try

    '                ReturnMess = dt.Rows(0).Item("QCRemarks").ToString
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('" & ReturnMess & "')", True)
    '            Catch ex As Exception
    '            End Try
    '        End Using
    '        'ElseIf e.CommandName = "Confirm" Then

    '        '    Dim ID As Integer = Convert.ToInt32(e.CommandArgument)

    '        '    ' ✅ GET CURRENT DATA SOURCE (FILTERED OR FULL)
    '        '    Dim dtSource As DataTable

    '        '    If ViewState("FilteredData") IsNot Nothing Then
    '        '        dtSource = CType(ViewState("FilteredData"), DataTable)
    '        '    Else
    '        '        dtSource = CType(ViewState("AllData"), DataTable)
    '        '    End If

    '        '    ' ✅ FIND EXACT ROW
    '        '    Dim rows() As DataRow = dtSource.Select("ID = '" & ID & "'")
    '        '    Dim dr As DataRow = Nothing
    '        '    If rows.Length > 0 Then
    '        '        dr = rows(0)
    '        '    Else
    '        '        ' fallback to full dataset
    '        '        Dim dtAll As DataTable = CType(ViewState("AllData"), DataTable)
    '        '        rows = dtAll.Select("ID = " & ID)

    '        '        If rows.Length > 0 Then
    '        '            dr = rows(0)
    '        '        Else
    '        '            ' last fallback → DB
    '        '            Throw New Exception("Selected row not found in database.")
    '        '        End If
    '        '    End If

    '        '    ' ✅ CALL YOUR SP (KEEP THIS)
    '        '    Using cmd As New SqlCommand("dbo.spGetAQI1", AQIconn)
    '        '        cmd.CommandType = CommandType.StoredProcedure

    '        '        cmd.Parameters.AddWithValue("@IsActive", 1)
    '        '        cmd.Parameters.AddWithValue("@AQIStatus", Session("AQISTATUS1"))
    '        '        cmd.Parameters.AddWithValue("@FPProcess", dr("FPProcess").ToString())
    '        '        Dim da As New SqlDataAdapter(cmd)
    '        '        Dim dt As New DataTable
    '        '        da.Fill(dt)

    '        '        Dim result() As DataRow = dt.Select("ID = " & ID)

    '        '        If result.Length > 0 Then
    '        '            Session("Treatment") = result(0)("Treatment").ToString()
    '        '            Session("4MAnalysis") = result(0)("4M ANALYSIS").ToString()
    '        '        End If
    '        '    End Using

    '        '    ' ✅ REDIRECT
    '        '    Using cmd1 As New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
    '        '        cmd1.CommandType = CommandType.StoredProcedure
    '        '        cmd1.Parameters.AddWithValue("@AQI1ID", ID)

    '        '        Dim da1 As New SqlDataAdapter(cmd1)
    '        '        Dim dt1 As New DataTable
    '        '        da1.Fill(dt1)

    '        '        If dt1.Rows.Count > 0 Then
    '        '            Response.Redirect("~/LotTreatmentResult.aspx")
    '        '        Else
    '        '            Response.Redirect("~/FeedbackProcess.aspx")
    '        '        End If
    '        '    End Using

    '    ElseIf e.CommandName = "Confirm" Then
    '        'Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
    '        Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)

    '        ' ✅ CORRECT: DataKeys is per page
    '        Dim ID As Integer = Convert.ToInt32(dgvFeedbackProcess.DataKeys(rowIndex).Value)

    '        Session("AQI1ID") = ID

    '        Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@IsActive", True)
    '            cmd.Parameters.AddWithValue("@ID", ID)

    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            'GET CONTROL NO
    '            Using cmd2 = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
    '                cmd2.CommandType = CommandType.StoredProcedure
    '                cmd2.Parameters.AddWithValue("@ID", ID)

    '                Dim da2 = New SqlDataAdapter(cmd2)
    '                Dim dt2 = New DataTable
    '                da2.Fill(dt2)

    '                Session("ControlNo") = dt2.Rows(0).Item("ControlNumber")
    '            End Using
    '            'Session.Remove("AQI1ID")
    '            Session("LotNumber") = dt.Rows(0).Item("LotNumber")
    '            Session("Process") = dt.Rows(0).Item("FPProcess")
    '            Session("FPMachine") = dt.Rows(0).Item("FPMachine")
    '            Using cmd1 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
    '                cmd1.CommandType = CommandType.StoredProcedure
    '                cmd1.Parameters.AddWithValue("@AQI1ID", ID)
    '                'cmd1.Parameters.AddWithValue("@Process", CStr(Session("Process")))

    '                Dim da1 = New SqlDataAdapter(cmd1)
    '                Dim dt1 = New DataTable
    '                da1.Fill(dt1)

    '                If dt1.Rows.Count > 0 Then
    '                    Response.Redirect("~\LotTreatmentResult.aspx")
    '                Else
    '                    Response.Redirect("~\FeedbackProcess.aspx")
    '                End If
    '            End Using

    '            'Using cmd1 = New SqlCommand("dbo.spGetLOTRFinal", AQIconn)
    '            '    cmd1.CommandType = CommandType.StoredProcedure
    '            '    cmd1.Parameters.AddWithValue("@AQI1ID", ID)
    '            '    Dim da1 = New SqlDataAdapter(cmd1)
    '            '    Dim dt1 = New DataTable
    '            '    da1.Fill(dt1)
    '            '    If dt1.Rows.Count > 0 Then
    '            '        Response.Redirect("~\LotTreatmentResult.aspx")
    '            '    Else
    '            '        Response.Redirect("~\FeedbackProcess.aspx")
    '            '    End If
    '            'End Using
    '        End Using
    '    ElseIf e.CommandName = "LotTreatmentSign" Then
    '        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
    '        Session("AQI1ID") = ID
    '        Using cmd = New SqlCommand("dbo.spGetAQI2", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@AQI1ID", ID)
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            If dt.Rows.Count > 0 Then
    '                If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
    '                    Response.Redirect("~\LotTreatmentConfirmation.aspx")
    '                Else
    '                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Lot Treatment is not yet done.')", True)
    '                End If
    '            Else
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up Lot Treatment first.')", True)
    '            End If
    '        End Using
    '    ElseIf e.CommandName = "4MSign" Then
    '        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
    '        Session("AQI1ID") = ID
    '        Using cmd = New SqlCommand("dbo.spGetAQI3", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@AQI1ID", ID)
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '            If dt.Rows.Count > 0 Then
    '                If dt.Rows(0).Item("ForSignatory").ToString = "True" Then
    '                    Response.Redirect("~\FourMConfirmation.aspx")
    '                Else
    '                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('4M analysis is not yet done.')", True)
    '                End If
    '            Else
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Fill up 4M Analysis first.')", True)
    '            End If
    '        End Using
    '    End If
    'End Sub
    Protected Sub dgvPMTEConfirmation_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "View" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            If ID <> Nothing Then
                SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
                Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\AQI All.xlsx"))
                'Dim ws As ExcelWorksheet = wb.Worksheets.ActiveWorksheet
                Dim ws As ExcelWorksheet
                Dim Attachment As ExcelWorksheet
                'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
                Attachment = wb.Worksheets(3)
                'PAGE 1
                ws = wb.Worksheets(0)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                'PAGE 2
                ws = wb.Worksheets(1)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
                    'PRINT DATA USING GEMBOX
                    If dt.Rows.Count <= 15 Then
                        For i = 0 To dt.Rows.Count - 1
                            If dt.Rows(i).Item("DiscoveryLot") = 0 Then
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
                            If dt.Rows(i).Item("HasuuSplit") = "No" Then
                                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (31 + i), "AB" & (31 + i))
                            ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (31 + i), "AD" & (31 + i))
                            End If
                            If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (31 + i), "AF" & (31 + i))
                            ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                                ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (31 + i), "AH" & (31 + i))
                            End If
                            ws.Cells("AI" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                            ws.Cells("AL" & (31 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                            ws.Cells("AO" & (31 + i)).Value = dt.Rows(i).Item("Remarks")
                        Next
                    Else
                        For i = 0 To dt.Rows.Count - 1
                            If dt.Rows(i).Item("DiscoveryLot") = 0 Then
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
                            If dt.Rows(i).Item("HasuuSplit") = "No" Then
                                Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AB" & (4 + i), "AB" & (4 + i))
                            ElseIf dt.Rows(i).Item("HasuuSplit") = "Yes" Then
                                Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AD" & (4 + i), "AD" & (4 + i))
                            End If
                            If dt.Rows(i).Item("HasuuRecalled") = "Done" Then
                                Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AE" & (4 + i), "AF" & (4 + i))
                            ElseIf dt.Rows(i).Item("HasuuRecalled") = "Not Done" Then
                                Attachment.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG" & (4 + i), "AH" & (4 + i))
                            End If
                            Attachment.Cells("AI" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodQty")
                            Attachment.Cells("AL" & (4 + i)).Value = dt.Rows(i).Item("HasuuGoodNGQty")
                            Attachment.Cells("AO" & (4 + i)).Value = dt.Rows(i).Item("Remarks")
                        Next
                    End If
                End Using
                'PAGE 3
                ws = wb.Worksheets(2)
                Using cmd = New SqlCommand("dbo.spGetAQI1ID", AQIconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@IsActive", True)
                    cmd.Parameters.AddWithValue("@ID", ID)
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
                    If dt.Rows(0).Item("Andon") = "YES" Then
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
                    If dt.Rows(0).Item("OccurenceTrend") = "FOUND" Then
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
                    cmd.Parameters.AddWithValue("@AQI1ID", ID)
                    Dim da = New SqlDataAdapter(cmd)
                    Dim dt = New DataTable
                    da.Fill(dt)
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
                    If dt.Rows(0).Item("CountOutCauseAnnexDoc") = "None" Then
                        ws.Pictures.Add(Server.MapPath("~\Resources\Circle.png"), "AG44", "AH44")
                    ElseIf dt.Rows(0).Item("CountOutCauseAnnexDoc") = "Yes" Then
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
                    ws = wb.Worksheets(1)
                    ' ws.Cells("AE59").Value = dt.Rows(0).Item("PDPRIncharge")
                    'ws.Cells("AG62").Value = dt.Rows(0).Item("PDPRInchargeTime")
                End Using
                Dim response As HttpResponse = Me.Response
                Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
                wb.Save(response, "AQI - " & My.Computer.Name & ".pdf", pdfOptions)
            End If
        ElseIf e.CommandName = "Confirm" Then
            Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
            If ID <> Nothing Then
                Session("AQI1ID") = ID
                Response.Redirect("~\PMTEConfirmation.aspx")
            End If
        End If
    End Sub
    Protected Sub btnRequest_Click(sender As Object, e As EventArgs) Handles btnRequest.Click
        If Session("EmployeeNumber") = Nothing Then
            Response.Redirect("~\Login.aspx")
        Else
            Response.Redirect("~\MainForm.aspx")
        End If
    End Sub
    Protected Sub btnMultipleRequest_Click(sender As Object, e As EventArgs) Handles btnMultipleRequest.Click
        If Session("EmployeeNumber") = Nothing Then
            Response.Redirect("~\Login.aspx")
        Else
            Response.Redirect("~\MultipleRequest.aspx")
        End If
    End Sub

    Private Sub loadto_dgvqcapproval()
        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If

        ' Using com As New SqlCommand("SELECT * FROM [AQISDB].[dbo].[AQI1]  WHERE AQIStatus='QC Approval' ORDER BY ID desc", AQIconn)

        Using com As New SqlCommand("
    SELECT *, 
        CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
        CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
    FROM [AQISDB].[dbo].[AQI1]
    WHERE AQIStatus='QC Approval'
    ORDER BY ID DESC", AQIconn)
            Dim sd As New SqlDataAdapter(com)
            Dim dt As New DataTable
            sd.Fill(dt)

            com.ExecuteNonQuery()


            dgvQCApproval.DataSource = dt
            dgvQCApproval.DataBind()

        End Using


        If AQIconn.State = ConnectionState.Closed Then
            AQIconn.Open()
        Else
            AQIconn.Close()
        End If

        For Each row As GridViewRow In dgvQCApproval.Rows
            Dim deviceName As String = row.Cells(6).Text ' Assuming DeviceName is in the first column
            If deviceNamesArray.Contains(deviceName) Then
                row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                row.ForeColor = System.Drawing.Color.White
            End If
        Next

    End Sub


    Private Sub LoadQCCloseData()
        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        End If

        AQIconn.Open()

        Using cmd As New SqlCommand("SELECT * FROM [AQISDB].[dbo].[AQI1] WHERE AQIStatus = 'Done'", AQIconn)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            dgvQCClose.DataSource = dt
            dgvQCClose.DataBind()
        End Using
    End Sub

    Private Sub LoadQCApprovalList()
        Try
            Dim dt As DataTable = GetQCApprovalListData()

            dgvQCApprovalList.DataSource = dt
            dgvQCApprovalList.DataBind()

        Catch ex As Exception
            MessageBox(ex.Message)
        End Try
    End Sub
    'PIC
    'dgvPIncharge datagrid view
    Private Sub load_dgvprocessincharge()
        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If

        'Using com As New SqlCommand("SELECT * FROM [AQISDB].[dbo].[AQI1] WHERE AQIStatus='Process Incharge' order by ID desc", AQIconn)

        Using com As New SqlCommand("
    SELECT *, 
        CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
        CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
    FROM [AQISDB].[dbo].[AQI1]
    WHERE AQIStatus='Process Incharge'
    ORDER BY ID DESC", AQIconn)

            Dim sd As New SqlDataAdapter(com)
            Dim dt As New DataTable
            sd.Fill(dt)

            com.ExecuteNonQuery()


            dgvPIncharge.DataSource = dt
            dgvPIncharge.DataBind()

        End Using


        If AQIconn.State = ConnectionState.Closed Then
            AQIconn.Open()
        Else
            AQIconn.Close()
        End If

        For Each row As GridViewRow In dgvPIncharge.Rows
            Dim deviceName As String = row.Cells(5).Text ' Assuming DeviceName is in the first column
            If deviceNamesArray.Contains(deviceName) Then
                row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                row.ForeColor = System.Drawing.Color.White
            End If
        Next
    End Sub

    Private Sub load_dgvFeedbackProcess()
        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If
        'Romel - update this for Treatment and 4M Analysis columns
        'Using com As New SqlCommand("SELECT * FROM [AQISDB].[dbo].[AQI1] WHERE AQIStatus='Feedback' order by ID desc", AQIconn)
        'Using com As New SqlCommand("
        '    SELECT *, 
        '        CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
        '        CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
        '    FROM [AQISDB].[dbo].[AQI1]
        '    WHERE AQIStatus='Feedback'
        '    ORDER BY ID DESC", AQIconn)
        '    Dim sd As New SqlDataAdapter(com)
        '    Dim dt As New DataTable
        '    sd.Fill(dt)

        '    com.ExecuteNonQuery()


        '    dgvFeedbackProcess.DataSource = dt
        '    dgvFeedbackProcess.DataBind()

        'End Using
        '        Using com As New SqlCommand("
        'SELECT
        '    q1.*,
        '    CASE WHEN q1.AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
        '    CASE
        '        WHEN EXISTS (
        '            SELECT 1
        '            FROM AQISDB.dbo.AQI3 q3
        '            WHERE q3.AQI1ID = q1.ID
        '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDDeptMgr,    CHAR(160), '')))) > 0
        '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTESecMgr,   CHAR(160), '')))) > 0
        '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTEDeptMgr,  CHAR(160), '')))) > 0
        '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDPRIncharge, CHAR(160), '')))) > 0
        '        )
        '        THEN 'DONE' ELSE ''
        '    END AS [4M ANALYSIS]
        'FROM AQISDB.dbo.AQI1 q1
        'WHERE q1.AQIStatus = 'Feedback'
        'ORDER BY q1.ID DESC;", AQIconn)
        Using com As New SqlCommand("SELECT
    q1.*,
    CASE WHEN q1.AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,

    CASE
        WHEN EXISTS (
            SELECT 1
            FROM AQISDB.dbo.AQI3 q3
            WHERE q3.AQI1ID = q1.ID
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDDeptMgr, CHAR(160), '')))) > 0
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTESecMgr, CHAR(160), '')))) > 0
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTEDeptMgr, CHAR(160), '')))) > 0
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDPRIncharge, CHAR(160), '')))) > 0
        )
        THEN 'DONE'
        ELSE ''
    END AS [4M ANALYSIS],

    ISNULL(AL.AffectedLots, 0) AS AffectedLots

FROM AQISDB.dbo.AQI1 q1
OUTER APPLY
(
    SELECT COUNT(*) AS AffectedLots
    FROM AQISDB.dbo.LOTR l
    WHERE l.AQI1ID = q1.ID
      AND ISNULL(l.GoodNGQty, 0) > 0
) AL
WHERE q1.IsActive = 1;", AQIconn)

            Dim sd As New SqlDataAdapter(com)
            Dim dt As New DataTable()
            sd.Fill(dt)

            ' Do NOT call ExecuteNonQuery() for SELECT statements
            dgvFeedbackProcess.DataSource = dt
            dgvFeedbackProcess.DataBind()
        End Using

        If AQIconn.State = ConnectionState.Closed Then
            AQIconn.Open()
        Else
            AQIconn.Close()
        End If

        For Each row As GridViewRow In dgvFeedbackProcess.Rows
            Dim deviceName As String = row.Cells(5).Text ' Assuming DeviceName is in the first column
            If deviceNamesArray.Contains(deviceName) Then
                row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                row.ForeColor = System.Drawing.Color.White
            End If
        Next
    End Sub

    Private Sub load_dgvQCFinalApproval()
        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If

        Using com As New SqlCommand("SELECT * FROM [AQISDB].[dbo].[AQI1] WHERE AQIStatus='QC Final Approval'  order by ID desc", AQIconn)
            Dim sd As New SqlDataAdapter(com)
            Dim dt As New DataTable
            sd.Fill(dt)

            com.ExecuteNonQuery()


            dgvQCFinalApproval.DataSource = dt
            dgvQCFinalApproval.DataBind()

        End Using


        If AQIconn.State = ConnectionState.Closed Then
            AQIconn.Open()
        Else
            AQIconn.Close()
        End If

        For Each row As GridViewRow In dgvQCFinalApproval.Rows
            Dim deviceName As String = row.Cells(5).Text ' Assuming DeviceName is in the first column
            If deviceNamesArray.Contains(deviceName) Then
                row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                row.ForeColor = System.Drawing.Color.White
            End If
        Next
    End Sub
    Protected Sub dgvQCApproval_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvQCApproval.PageIndexChanging

        dgvQCApproval.PageIndex = e.NewPageIndex

        If ViewState("FilteredData_QCApproval") IsNot Nothing Then
            dgvQCApproval.DataSource = CType(ViewState("FilteredData_QCApproval"), DataTable)
        Else
            dgvQCApproval.DataSource = GetQCApprovalData()
        End If

        dgvQCApproval.DataBind()
    End Sub

    Protected Sub dgvPIncharge_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvPIncharge.PageIndexChanging

        dgvPIncharge.PageIndex = e.NewPageIndex

        If ViewState("FilteredData_PIncharge") IsNot Nothing Then
            dgvPIncharge.DataSource = CType(ViewState("FilteredData_PIncharge"), DataTable)
        Else
            dgvPIncharge.DataSource = GetProcessInchargeData()
        End If

        dgvPIncharge.DataBind()
    End Sub


    Protected Sub dgvFeedbackProcess_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvFeedbackProcess.PageIndexChanging
        dgvFeedbackProcess.PageIndex = e.NewPageIndex

        ' ✅ Use stored filtered data
        If ViewState("FilteredData") IsNot Nothing Then
            dgvFeedbackProcess.DataSource = CType(ViewState("FilteredData"), DataTable)
        ElseIf ViewState("AllData") IsNot Nothing Then
            dgvFeedbackProcess.DataSource = CType(ViewState("AllData"), DataTable)
        Else
            dgvFeedbackProcess.DataSource = GetAQIData()
        End If

        dgvFeedbackProcess.DataBind()
    End Sub

    Protected Sub dgvQCApprovalList_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvQCApprovalList.PageIndexChanging
        dgvQCApprovalList.PageIndex = e.NewPageIndex
        If ViewState("FilteredData_QCApprovalList") IsNot Nothing Then
            dgvQCApprovalList.DataSource = CType(ViewState("FilteredData_QCApprovalList"), DataTable)
        Else
            dgvQCApprovalList.DataSource = GetQCFinalApprovalData()
        End If
        dgvQCApprovalList.DataBind()
    End Sub

    Protected Sub dgvQCClose_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvQCClose.PageIndexChanging
        dgvQCClose.PageIndex = e.NewPageIndex
        If ViewState("FilteredData_QCClose") IsNot Nothing Then
            dgvQCClose.DataSource = CType(ViewState("FilteredData_QCClose"), DataTable)
        Else
            dgvQCClose.DataSource = GetQCCloseData()
        End If
        dgvQCClose.DataBind()
    End Sub
    Protected Sub dgvQCFinalApproval_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvQCFinalApproval.PageIndexChanging
        dgvQCFinalApproval.PageIndex = e.NewPageIndex
        If ViewState("FilteredData_QCFinal") IsNot Nothing Then
            dgvQCFinalApproval.DataSource = CType(ViewState("FilteredData_QCFinal"), DataTable)
        Else
            dgvQCFinalApproval.DataSource = GetQCFinalApprovalData()
        End If
        dgvQCFinalApproval.DataBind()
    End Sub

    Protected Sub btnqctreatment_Click(sender As Object, e As EventArgs) Handles btnqctreatment.Click

        pnl_qcapproval.Visible = True
        pnl_processincharge.Visible = False
        pnl_feedbackprocess.Visible = False
        pnl_qcfinalapproval.Visible = False
        pnl_QCApprovalList.Visible = False
        pnl_qcCLose.Visible = False
        Session("AQISTATUS1") = "QC Approval"
    End Sub

    Protected Sub btnprocessincharge_Click(sender As Object, e As EventArgs) Handles btnprocessincharge.Click
        pnl_qcapproval.Visible = False
        pnl_processincharge.Visible = True
        pnl_feedbackprocess.Visible = False
        pnl_qcfinalapproval.Visible = False
        pnl_QCApprovalList.Visible = False
        pnl_qcCLose.Visible = False
        Session("AQISTATUS1") = "Process Incharge"


    End Sub

    Protected Sub btnfeedbackprocess_Click(sender As Object, e As EventArgs) Handles btnfeedbackprocess.Click
        pnl_qcapproval.Visible = False
        pnl_processincharge.Visible = False
        pnl_feedbackprocess.Visible = True
        pnl_qcfinalapproval.Visible = False
        pnl_QCApprovalList.Visible = False
        pnl_qcCLose.Visible = False
        Session("AQISTATUS1") = "Feedback"


    End Sub

    Protected Sub btnqcfinalapproval_Click(sender As Object, e As EventArgs) Handles btnqcfinalapproval.Click
        pnl_qcapproval.Visible = False
        pnl_processincharge.Visible = False
        pnl_feedbackprocess.Visible = False
        pnl_qcfinalapproval.Visible = True
        pnl_QCApprovalList.Visible = False
        pnl_qcCLose.Visible = False
        Session("AQISTATUS1") = "QC Final Approval"
    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim filter As String = TextBox1.Text.Trim()
        Dim selectedFloor As String = ddlFloorQC.SelectedValue.Trim()
        Dim selectedProcess As String = ddlProcessQC.SelectedValue.Trim()

        Dim dateFrom As DateTime
        Dim dateTo As DateTime
        Dim hasDateFrom As Boolean = DateTime.TryParse(txtDateFromQC.Text, dateFrom)
        Dim hasDateTo As Boolean = DateTime.TryParse(txtDateToQC.Text, dateTo)

        Dim dt As DataTable = GetQCApprovalData()
        Dim dv As New DataView(dt)

        Dim filterQuery As String = "1=1"


        If Not String.IsNullOrEmpty(filter) Then
            filterQuery &= " AND (
            ControlNumber LIKE '%" & filter & "%' OR
            LotNumber LIKE '%" & filter & "%' OR
            Device LIKE '%" & filter & "%' OR
            Location LIKE '%" & filter & "%' OR
            FPProcess LIKE '%" & filter & "%'
        )"
        End If

        If Not String.IsNullOrEmpty(selectedFloor) Then
            filterQuery &= " AND Location LIKE '%" & selectedFloor & "%'"
        End If

        If Not String.IsNullOrEmpty(selectedProcess) Then
            filterQuery &= " AND FPProcess LIKE '%" & selectedProcess & "%'"
        End If

        If hasDateFrom Then
            filterQuery &= " AND OccDate >= #" & dateFrom.ToString("MM/dd/yyyy") & "#"
        End If

        If hasDateTo Then
            filterQuery &= " AND OccDate <= #" & dateTo.ToString("MM/dd/yyyy") & "#"
        End If


        dv.RowFilter = filterQuery

        ViewState("FilteredData_QCApproval") = dv.ToTable()


        dgvQCApproval.PageIndex = 0
        dgvQCApproval.DataSource = dv
        dgvQCApproval.DataBind()

    End Sub

    Protected Sub btnSearch_Click1(sender As Object, e As EventArgs) Handles Button1.Click

        Dim filter As String = txtSearch.Text.Trim()
        Dim selectedFloor As String = ddlFloor.SelectedValue.Trim()
        Dim selectedProcess As String = ddlProcess.SelectedValue.Trim()

        Dim dateFrom As DateTime
        Dim dateTo As DateTime
        Dim hasDateFrom As Boolean = DateTime.TryParse(txtDateFrom.Text, dateFrom)
        Dim hasDateTo As Boolean = DateTime.TryParse(txtDateTo.Text, dateTo)

        Dim dt As DataTable = GetProcessInchargeData()
        Dim dv As New DataView(dt)

        Dim filterQuery As String = "1=1"

        ' ✅ TEXT SEARCH
        If Not String.IsNullOrEmpty(filter) Then
            filterQuery &= " AND (
            ControlNumber LIKE '%" & filter & "%' OR
            LotNumber LIKE '%" & filter & "%' OR
            Device LIKE '%" & filter & "%' OR
            Location LIKE '%" & filter & "%' OR
            FPProcess LIKE '%" & filter & "%'
        )"
        End If

        ' ✅ FLOOR
        If Not String.IsNullOrEmpty(selectedFloor) Then
            filterQuery &= " AND Location LIKE '%" & selectedFloor & "%'"
        End If

        ' ✅ PROCESS
        If Not String.IsNullOrEmpty(selectedProcess) Then
            filterQuery &= " AND FPProcess LIKE '%" & selectedProcess & "%'"
        End If

        ' ✅ DATE
        If hasDateFrom Then
            filterQuery &= " AND OccDate >= #" & dateFrom.ToString("MM/dd/yyyy") & "#"
        End If

        If hasDateTo Then
            filterQuery &= " AND OccDate <= #" & dateTo.ToString("MM/dd/yyyy") & "#"
        End If

        dv.RowFilter = filterQuery

        ' ✅ SAVE for pagination
        ViewState("FilteredData_PIncharge") = dv.ToTable()

        dgvPIncharge.PageIndex = 0
        dgvPIncharge.DataSource = dv
        dgvPIncharge.DataBind()
    End Sub
    Public Function GetQCCloseData() As DataTable
        Dim dt As New DataTable()

        Try
            If AQIconn.State = ConnectionState.Closed Then
                AQIconn.Open()
            End If

            Dim query As String = "
                                SELECT *, 
                                    CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
                                    CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
                                FROM AQISDB.dbo.AQI1
                                WHERE AQIStatus = 'Done'
                                ORDER BY ID DESC"

            Using da As New SqlDataAdapter(query, AQIconn)
                da.Fill(dt)
            End Using

        Finally
            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            End If
        End Try

        Return dt
    End Function

    Public Function GetQCApprovalData() As DataTable
        Dim dt As New DataTable()

        Try
            If AQIconn.State = ConnectionState.Closed Then
                AQIconn.Open()
            End If

            Dim query As String = "
        SELECT *, 
            CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
            CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
        FROM AQISDB.dbo.AQI1
        WHERE AQIStatus = 'QC Approval'
        ORDER BY ID DESC"

            Using da As New SqlDataAdapter(query, AQIconn)
                da.Fill(dt)
            End Using

        Finally
            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            End If
        End Try

        Return dt
    End Function

    Public Function GetProcessInchargeData() As DataTable
        Dim dt As New DataTable()

        Try
            If AQIconn.State = ConnectionState.Closed Then
                AQIconn.Open()
            End If

            Dim query As String = "
        SELECT *, 
            CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
            CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
        FROM AQISDB.dbo.AQI1
        WHERE AQIStatus = 'Process Incharge'
        ORDER BY ID DESC"

            Using da As New SqlDataAdapter(query, AQIconn)
                da.Fill(dt)
            End Using

        Catch ex As Exception
            Throw ex
        Finally
            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            End If
        End Try

        Return dt
    End Function
    Public Function GetQCFinalApprovalData() As DataTable
        Dim dt As New DataTable()

        Try
            If AQIconn.State = ConnectionState.Closed Then
                AQIconn.Open()
            End If

            Dim query As String = "
        SELECT *, 
            CASE WHEN AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
            CASE WHEN AQIStatus = 'QC Approval' THEN 'DONE' ELSE '' END AS [4M ANALYSIS]
        FROM AQISDB.dbo.AQI1
        WHERE AQIStatus = 'QC Final Approval'
        ORDER BY ID DESC"

            Using da As New SqlDataAdapter(query, AQIconn)
                da.Fill(dt)
            End Using

        Finally
            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            End If
        End Try

        Return dt
    End Function
    Public Function GetQCApprovalListData() As DataTable
        Dim dt As New DataTable()

        Try
            If AQIconn.State = ConnectionState.Closed Then
                AQIconn.Open()
            End If

            Dim query As String = "
        SELECT
            q1.ID AS ID,
            q1.Location,
            q1.DateAdded,
            q1.OccDate,
            q1.ControlNumber,
            q1.FPProcess,
            q1.FPMachine,
            q1.OCCase,
            q1.DefectMode,
            q1.Package,
            q1.Device,
            q1.LotNumber,
            q1.Rank,
            q1.ORN,
            q1.ORPn,
            q1.CondAndTrend,
            q1.DPProcess,
            q1.DetectCategory,

            STUFF((
                SELECT DISTINCT ', ' + l2.WProcess
                FROM AQISDB.dbo.LOTR l2
                WHERE l2.AQI1ID = q1.ID
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Processes,

            'DONE' AS Treatment,

            CASE
                WHEN
                    ISNULL(q3.PMTESecMgr,'') <> '' AND
                    ISNULL(q3.PMTEDeptMgr,'') <> '' AND
                    ISNULL(q3.PDPRIncharge,'') <> '' AND
                    ISNULL(q3.PDDeptMgr,'') <> ''
                THEN 'DONE'
                ELSE 'PENDING'
            END AS [4M ANALYSIS],

            CASE
                WHEN
                    ISNULL(q2.QCManager,'') <> ''
                    AND ISNULL(q3.QCIncharge,'') <> ''
                    AND ISNULL(q3.QCMgr,'') <> ''
                THEN 'QC DONE'
                ELSE 'FOR QC SIGNING'
            END AS Status

        FROM AQISDB.dbo.AQI1 q1
        LEFT JOIN AQISDB.dbo.AQI2 q2 ON q2.AQI1ID = q1.ID
        LEFT JOIN AQISDB.dbo.AQI3 q3 ON q3.AQI1ID = q1.ID

        WHERE
            EXISTS (
                SELECT 1
                FROM AQISDB.dbo.LOTR l
                WHERE l.AQI1ID = q1.ID
            )
            AND ISNULL(LTRIM(RTRIM(q2.PRInCharge)), '') <> ''

        ORDER BY q1.ID DESC"

            Using cmd As New SqlCommand(query, AQIconn)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Throw
        Finally
            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            End If
        End Try

        Return dt
    End Function
    Public Function GetAQIData() As DataTable
        Dim dt As New DataTable()

        Try
            If AQIconn.State = ConnectionState.Closed Then
                AQIconn.Open()
            End If

            '    Dim query As String = "
            'SELECT
            '    q1.*,
            '    CASE WHEN q1.AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,
            '    CASE
            '        WHEN EXISTS (
            '            SELECT 1
            '            FROM AQISDB.dbo.AQI3 q3
            '            WHERE q3.AQI1ID = q1.ID
            '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDDeptMgr, CHAR(160), '')))) > 0
            '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTESecMgr, CHAR(160), '')))) > 0
            '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTEDeptMgr, CHAR(160), '')))) > 0
            '              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDPRIncharge, CHAR(160), '')))) > 0
            '        )
            '        THEN 'DONE' ELSE ''
            '    END AS [4M ANALYSIS]
            'FROM AQISDB.dbo.AQI1 q1
            'WHERE q1.IsActive = 1"


            Dim query As String = "SELECT
    q1.*,
    CASE WHEN q1.AQIStatus = 'Process Incharge' THEN 'DONE' ELSE '' END AS Treatment,

    CASE
        WHEN EXISTS (
            SELECT 1
            FROM AQISDB.dbo.AQI3 q3
            WHERE q3.AQI1ID = q1.ID
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDDeptMgr, CHAR(160), '')))) > 0
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTESecMgr, CHAR(160), '')))) > 0
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PMTEDeptMgr, CHAR(160), '')))) > 0
              AND LEN(LTRIM(RTRIM(REPLACE(q3.PDPRIncharge, CHAR(160), '')))) > 0
        )
        THEN 'DONE'
        ELSE ''
    END AS [4M ANALYSIS],

    ISNULL(AL.AffectedLots, 0) AS AffectedLots

FROM AQISDB.dbo.AQI1 q1
OUTER APPLY
(
    SELECT COUNT(*) AS AffectedLots
    FROM AQISDB.dbo.LOTR l
    WHERE l.AQI1ID = q1.ID
      AND ISNULL(l.GoodNGQty, 0) > 0
) AL
WHERE q1.IsActive = 1;"

            Using cmd As New SqlCommand(query, AQIconn)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Throw ex
        Finally
            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            End If
        End Try

        Return dt
    End Function
    Protected Sub btnSearch_Click2(sender As Object, e As EventArgs) Handles Button3.Click

        ViewState("FilteredData") = Nothing

        Dim filter As String = TextBox2.Text.Trim()
        Dim selectedFloor As String = ddlFloorFP.SelectedValue.Trim()
        Dim selectedProcess As String = ddlProcessFP.SelectedValue.Trim()

        filter = filter.Replace("'", "''")

        Dim dateFrom As DateTime
        Dim dateTo As DateTime
        Dim hasDateFrom As Boolean = DateTime.TryParse(txtDateFromFP.Text, dateFrom)
        Dim hasDateTo As Boolean = DateTime.TryParse(txtDateToFP.Text, dateTo)

        Dim dt As DataTable


        If ViewState("AllData") IsNot Nothing Then
            dt = CType(ViewState("AllData"), DataTable).Clone()
        Else
            dt = GetAQIData()
            ViewState("AllData") = dt
            dt = dt.Clone()
        End If

        Dim dv As New DataView(CType(ViewState("AllData"), DataTable))
        Dim filters As New List(Of String)


        If Not String.IsNullOrEmpty(filter) Then
            filters.Add("(ControlNumber LIKE '%" & filter & "%' OR " &
                "LotNumber LIKE '%" & filter & "%' OR " &
                "Device LIKE '%" & filter & "%' OR " &
                "Location LIKE '%" & filter & "%' OR " &
                "FPProcess LIKE '%" & filter & "%')")
        End If


        If Not String.IsNullOrEmpty(selectedFloor) Then
            filters.Add("Location LIKE '%" & selectedFloor & "%'")
        End If


        If Not String.IsNullOrEmpty(selectedProcess) Then
            filters.Add("FPProcess LIKE '%" & selectedProcess & "%'")
        End If


        If hasDateFrom Then
            filters.Add("OccDate >= #" & dateFrom.ToString("MM/dd/yyyy") & "#")
        End If


        If hasDateTo Then
            filters.Add("OccDate <= #" & dateTo.ToString("MM/dd/yyyy") & "#")
        End If


        Dim finalFilter As String = String.Join(" AND ", filters)
        dv.RowFilter = finalFilter

        Dim filteredTable As DataTable = dv.ToTable()

        ViewState("FilteredData") = filteredTable

        dgvFeedbackProcess.PageIndex = 0

        dgvFeedbackProcess.DataSource = filteredTable
        dgvFeedbackProcess.DataBind()



    End Sub



    Protected Sub btnSearch_Click3(sender As Object, e As EventArgs) Handles Button4.Click

        Dim filter As String = TextBox3.Text.Trim()
        Dim selectedFloor As String = ddlFloorQCFA.SelectedValue.Trim()
        Dim selectedProcess As String = ddlProcessQCFA.SelectedValue.Trim()

        Dim dateFrom As DateTime
        Dim dateTo As DateTime
        Dim hasDateFrom As Boolean = DateTime.TryParse(txtDateFromQCFA.Text, dateFrom)
        Dim hasDateTo As Boolean = DateTime.TryParse(txtDateToQCFA.Text, dateTo)

        Dim dt As DataTable = CType(ViewState("AllData_QCFinal"), DataTable)
        Dim dv As New DataView(dt)

        Dim filterQuery As String = "1=1"

        If Not String.IsNullOrEmpty(filter) Then
            filter = filter.Replace("'", "''")

            filterQuery &= " AND (
            ControlNumber LIKE '%" & filter & "%' OR
            LotNumber LIKE '%" & filter & "%' OR
            Device LIKE '%" & filter & "%' OR
            Location LIKE '%" & filter & "%' OR
            FPProcess LIKE '%" & filter & "%'
        )"
        End If

        If Not String.IsNullOrEmpty(selectedFloor) Then
            filterQuery &= " AND Location LIKE '%" & selectedFloor & "%'"
        End If

        If Not String.IsNullOrEmpty(selectedProcess) Then
            filterQuery &= " AND FPProcess LIKE '%" & selectedProcess & "%'"
        End If

        If hasDateFrom Then
            filterQuery &= " AND OccDate >= #" & dateFrom.ToString("MM/dd/yyyy") & "#"
        End If

        If hasDateTo Then
            filterQuery &= " AND OccDate <= #" & dateTo.ToString("MM/dd/yyyy") & "#"
        End If

        dv.RowFilter = filterQuery

        Dim filteredTable As DataTable = dv.ToTable()


        ViewState("FilteredData_QCFinal") = filteredTable

        dgvQCFinalApproval.PageIndex = 0


    End Sub

    Private Sub BindGrid()

        Dim dt As DataTable = Nothing

        ' ✅ ALWAYS PRIORITIZE FILTERED DATA
        If ViewState("FilteredData") IsNot Nothing Then
            dt = CType(ViewState("FilteredData"), DataTable)
        ElseIf ViewState("AllData") IsNot Nothing Then
            dt = CType(ViewState("AllData"), DataTable)
        Else
            dt = GetAQIData()
            ViewState("AllData") = dt
        End If

        ' ✅ VERY IMPORTANT: Clear DataKeys first
        dgvFeedbackProcess.DataSource = dt
        dgvFeedbackProcess.DataBind() ' This rebinds the DataKeys too

    End Sub

    Protected Sub btnCloseds_Click(sender As Object, e As EventArgs) Handles btnCloseds.Click

        pnl_qcapproval.Visible = False
        pnl_processincharge.Visible = False
        pnl_feedbackprocess.Visible = False
        pnl_qcfinalapproval.Visible = False
        pnl_QCApprovalList.Visible = False
        pnl_qcCLose.Visible = True

        Session("AQISTATUS1") = "QC Close"

    End Sub

    Protected Sub btnQCApproveList_Click(sender As Object, e As EventArgs) Handles btnQCApproveList.Click

        pnl_qcapproval.Visible = False
        pnl_processincharge.Visible = False
        pnl_feedbackprocess.Visible = False
        pnl_qcfinalapproval.Visible = False
        pnl_qcCLose.Visible = False
        pnl_QCApprovalList.Visible = True
        Session("AQISTATUS1") = "QC Approve List"

    End Sub




    Protected Sub btnSearch_QCClose(sender As Object, e As ImageClickEventArgs) Handles btn4.Click

        Dim filter As String = TextBox5.Text.Trim()
        Dim selectedFloor As String = ddlFloorClose.SelectedValue.Trim()
        Dim selectedProcess As String = ddlProcessClose.SelectedValue.Trim()

        ' ✅ Date
        Dim dateFrom As DateTime
        Dim dateTo As DateTime
        Dim hasDateFrom As Boolean = DateTime.TryParse(txtDateFromClose.Text, dateFrom)
        Dim hasDateTo As Boolean = DateTime.TryParse(txtDateToClose.Text, dateTo)

        Dim dt As DataTable = GetQCCloseData()
        Dim dv As New DataView(dt)

        Dim filterQuery As String = "1=1"

        ' ✅ TEXT SEARCH
        If Not String.IsNullOrEmpty(filter) Then
            filterQuery &= " AND (
            ControlNumber LIKE '%" & filter & "%' OR
            LotNumber LIKE '%" & filter & "%' OR
            Device LIKE '%" & filter & "%' OR
            Location LIKE '%" & filter & "%' OR
            FPProcess LIKE '%" & filter & "%'
        )"
        End If

        ' ✅ FLOOR
        If Not String.IsNullOrEmpty(selectedFloor) Then
            filterQuery &= " AND Location LIKE '%" & selectedFloor & "%'"
        End If

        ' ✅ PROCESS
        If Not String.IsNullOrEmpty(selectedProcess) Then
            filterQuery &= " AND FPProcess LIKE '%" & selectedProcess & "%'"
        End If

        ' ✅ DATE
        If hasDateFrom Then
            filterQuery &= " AND OccDate >= #" & dateFrom.ToString("MM/dd/yyyy") & "#"
        End If

        If hasDateTo Then
            filterQuery &= " AND OccDate <= #" & dateTo.ToString("MM/dd/yyyy") & "#"
        End If
        dv.RowFilter = filterQuery

        Dim filteredTable As DataTable = dv.ToTable()

        ' ✅ SAVE FILTERED DATA
        ViewState("FilteredData_QCClose") = dv.ToTable()

        dgvQCClose.PageIndex = 0
        dgvQCClose.DataSource = dv
        dgvQCClose.DataBind()

    End Sub

    Protected Sub btnSearch_QCApproveList(sender As Object, e As ImageClickEventArgs) Handles btnSearchQCApproveList.Click

        Dim filter As String = TextBox8.Text.Trim().Replace("'", "''")
        Dim selectedFloor As String = ddlFloorQCApprovalList.SelectedValue.Trim().Replace("'", "''")
        Dim selectedProcess As String = ddlProcessQCApprovalList.SelectedValue.Trim().Replace("'", "''")

        Dim dateFrom As DateTime
        Dim dateTo As DateTime
        Dim hasDateFrom As Boolean = DateTime.TryParse(txtDateFromQCApprovalList.Text, dateFrom)
        Dim hasDateTo As Boolean = DateTime.TryParse(txtDateToQCApprovalList.Text, dateTo)

        Dim dt As DataTable = GetQCApprovalListData()
        Dim dv As New DataView(dt)

        Dim filterQuery As String = "1=1"

        If Not String.IsNullOrEmpty(filter) Then
            filterQuery &= String.Format(
                " AND (" &
                "Convert(ControlNumber, 'System.String') LIKE '%{0}%' OR " &
                "Convert(LotNumber, 'System.String') LIKE '%{0}%' OR " &
                "Convert(Device, 'System.String') LIKE '%{0}%' OR " &
                "Convert(Location, 'System.String') LIKE '%{0}%' OR " &
                "Convert(FPProcess, 'System.String') LIKE '%{0}%')",
                filter)
        End If

        If Not String.IsNullOrEmpty(selectedFloor) Then
            filterQuery &= " AND Location LIKE '%" & selectedFloor & "%'"
        End If

        If Not String.IsNullOrEmpty(selectedProcess) Then
            filterQuery &= " AND FPProcess LIKE '%" & selectedProcess & "%'"
        End If

        If hasDateFrom Then
            filterQuery &= " AND OccDate >= #" & dateFrom.ToString("MM/dd/yyyy") & "#"
        End If

        If hasDateTo Then
            filterQuery &= " AND OccDate <= #" & dateTo.ToString("MM/dd/yyyy") & "#"
        End If

        dv.RowFilter = filterQuery

        Dim filteredTable As DataTable = dv.ToTable()

        ViewState("FilteredData_QCApprovalList") = filteredTable

        dgvQCApprovalList.PageIndex = 0
        dgvQCApprovalList.DataSource = filteredTable
        dgvQCApprovalList.DataBind()

    End Sub
End Class