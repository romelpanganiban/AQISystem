Imports System.IO
Imports System.Data.SqlClient
Imports GemBox.Spreadsheet
Public Class AQILedger
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Dim constr As New SqlConnection("Data Source=10.20.10.253;Initial Catalog=AQISDB;Persist Security Info=True;User ID=sa;Password=5dcda45fc424*")

    Dim aqi1idd As Integer
    Dim rowcount As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing Then
            Response.Redirect("~\Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        loadledgerdata()
    End Sub


    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs)
        loadledgerdata()
    End Sub



    Public Sub loadledgerdata()

        Dim sp As String
        If ddlRequestType.Text = "ALL" Then
            sp = "dbo.spGetAQI1LedgerAll"
        Else
            sp = "dbo.spGetAQI1Ledger"
        End If
        Using cmd = New SqlCommand(sp, AQIconn)

            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@IsActive", True)
            'cmd.Parameters.AddWithValue("@DateFrom", dtpFrom.CalendarDate)
            'cmd.Parameters.AddWithValue("@DateTo", dtpTo.CalendarDate)
            cmd.Parameters.AddWithValue("@Search", txtSearch.Text)

            If dtpFrom.CalendarDate <> Date.MinValue Then
                cmd.Parameters.AddWithValue("@DateFrom", dtpFrom.CalendarDate)
            Else
                cmd.Parameters.AddWithValue("@DateFrom", DBNull.Value)
            End If

            If dtpTo.CalendarDate <> Date.MinValue Then
                cmd.Parameters.AddWithValue("@DateTo", dtpTo.CalendarDate)
            Else
                cmd.Parameters.AddWithValue("@DateTo", DBNull.Value)
            End If

            If Not ddlRequestType.Text = "ALL" Then
                cmd.Parameters.AddWithValue("@AQIStatus", ddlRequestType.Text)
            End If


            ' Add Floor filter if not ALL
            If ddlFloor.Text <> "ALL" Then
                cmd.Parameters.AddWithValue("@Floor", ddlFloor.Text)
            End If

            ' Add Process filter if not ALL
            If ddlProcess.Text <> "ALL" Then
                cmd.Parameters.AddWithValue("@Process", ddlProcess.Text)
            End If

            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)


            If Not String.IsNullOrEmpty(txtSearch.Text) Then
                Dim dv As New DataView(dt)
                dv.RowFilter = "LotNumber LIKE '%" & txtSearch.Text.Replace("'", "''") & "%'"
                dt = dv.ToTable()
            End If


            ',[LT100PercentInsp]
            ',[LTXray]
            ',[LTEpinSorting]
            ',[LTLotSplit]
            ',[LTQAT]
            ',[LT100PercentReflow]
            ',[LT100PercentRetest]
            ',[LTLotOut]
            ',[LTOther1]
            ',[LTOther1Text]
            ',[LTOther2]
            ',[LTOther2Text]


            ' Add a new column for the inspection list
            dt.Columns.Add("LOT TREATMENT", GetType(String))
            dt.Columns.Add("temporaryaction", GetType(String))

            For Each row As DataRow In dt.Rows
                Dim inspectionList As New List(Of String)

                If row("LT100PercentInsp").ToString() = "True" Then
                    inspectionList.Add("100% insp")
                End If
                If row("LTXray").ToString() = "True" Then
                    inspectionList.Add("X-ray")
                End If
                If row("LTEpinSorting").ToString() = "True" Then
                    inspectionList.Add("Epin Sorting")
                End If
                If row("LTLotSplit").ToString() = "True" Then
                    inspectionList.Add("Lot Split")
                End If
                If row("LTQAT").ToString() = "True" Then
                    inspectionList.Add("QAT")
                End If
                If row("LT100PercentReflow").ToString() = "True" Then
                    inspectionList.Add("100% Reflow")
                End If
                If row("LT100PercentRetest").ToString() = "True" Then
                    inspectionList.Add("100% Retest")
                End If
                If row("LTLotOut").ToString() = "True" Then
                    inspectionList.Add("Lot Out")
                End If
                If row("LTOther1").ToString() = "True" Then
                    inspectionList.Add("Others1: " & row("LTOther1Text").ToString())
                End If
                If row("LTOther2").ToString() = "True" Then
                    inspectionList.Add("Others2: " & row("LTOther2Text").ToString())
                End If

                ' Add the concatenated list to the new column
                row("LOT TREATMENT") = String.Join(", ", inspectionList)
            Next

            For Each row As DataRow In dt.Rows
                Dim inspectionList As New List(Of String)
                '          [TAPMRequest]
                ',[TABanLabelIssue]
                ',[TAMachineStop]
                ',[TAShipmentBand]
                ',[TAOther]
                ',[TAOtherText]
                ',[InstructedBy]
                If row("TAPMRequest").ToString() = "True" Then
                    inspectionList.Add("PM Request")
                End If
                If row("TABanLabelIssue").ToString() = "True" Then
                    inspectionList.Add("Ban Label Issuance")
                End If
                If row("TAMachineStop").ToString() = "True" Then
                    inspectionList.Add("Machine Stop")
                End If
                If row("TAShipmentBand").ToString() = "True" Then
                    inspectionList.Add("Shipment Band")
                End If
                If row("TAOther").ToString() = "True" Then
                    inspectionList.Add("Other: " & row("TAOtherText").ToString())
                End If

                ' Add the concatenated list to the new column
                row("temporaryaction") = String.Join(", ", inspectionList)
            Next
            dgvRequest.DataSource = dt
            dgvRequest.DataBind()

        End Using


        For Each row As GridViewRow In dgvRequest.Rows
            Dim deviceName As String = row.Cells(4).Text ' Assuming DeviceName is in the first column
            If deviceNamesArray.Contains(deviceName) Then
                row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                row.ForeColor = System.Drawing.Color.White
            End If
        Next
    End Sub


    Private Sub MessageBox(ByVal msg As String)
        ''added by vincent nov 2022
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine &
               "window.alert('" + msg + "')</script>"
        Page.Controls.Add(lbl)
    End Sub

    Protected Sub dgvRequest_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim ID As Integer = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "LotTreatmentForms" Then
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
        End If
    End Sub

    Protected Sub dgvRequest_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvRequest.PageIndexChanging
        dgvRequest.PageIndex = e.NewPageIndex
        Using cmd = New SqlCommand("dbo.spGetAQI1Ledger", AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@IsActive", True)
            cmd.Parameters.AddWithValue("@AQIStatus", ddlRequestType.Text)
            cmd.Parameters.AddWithValue("@DateFrom", Format(dtpFrom.CalendarDate, "yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@DateTo", Format(dtpTo.CalendarDate, "yyyy-MM-dd"))
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)

            dt.Columns.Add("LOT TREATMENT", GetType(String))
            dt.Columns.Add("temporaryaction", GetType(String))

            For Each row As DataRow In dt.Rows
                Dim inspectionList As New List(Of String)

                If row("LT100PercentInsp").ToString() = "True" Then
                    inspectionList.Add("100% insp")
                End If
                If row("LTXray").ToString() = "True" Then
                    inspectionList.Add("X-ray")
                End If
                If row("LTEpinSorting").ToString() = "True" Then
                    inspectionList.Add("Epin Sorting")
                End If
                If row("LTLotSplit").ToString() = "True" Then
                    inspectionList.Add("Lot Split")
                End If
                If row("LTQAT").ToString() = "True" Then
                    inspectionList.Add("QAT")
                End If
                If row("LT100PercentReflow").ToString() = "True" Then
                    inspectionList.Add("100% Reflow")
                End If
                If row("LT100PercentRetest").ToString() = "True" Then
                    inspectionList.Add("100% Retest")
                End If
                If row("LTLotOut").ToString() = "True" Then
                    inspectionList.Add("Lot Out")
                End If
                If row("LTOther1").ToString() = "True" Then
                    inspectionList.Add("Others1: " & row("LTOther1Text").ToString())
                End If
                If row("LTOther2").ToString() = "True" Then
                    inspectionList.Add("Others2: " & row("LTOther2Text").ToString())
                End If

                ' Add the concatenated list to the new column
                row("LOT TREATMENT") = String.Join(", ", inspectionList)
            Next

            For Each row As DataRow In dt.Rows
                Dim inspectionList As New List(Of String)
                ' [TAPMRequest]
                ',[TABanLabelIssue]
                ',[TAMachineStop]
                ',[TAShipmentBand]
                ',[TAOther]
                ',[TAOtherText]
                ',[InstructedBy]
                If row("TAPMRequest").ToString() = "True" Then
                    inspectionList.Add("PM Request")
                End If
                If row("TABanLabelIssue").ToString() = "True" Then
                    inspectionList.Add("Ban Label Issuance")
                End If
                If row("TAMachineStop").ToString() = "True" Then
                    inspectionList.Add("Machine Stop")
                End If
                If row("TAShipmentBand").ToString() = "True" Then
                    inspectionList.Add("Shipment Band")
                End If
                If row("TAOther").ToString() = "True" Then
                    inspectionList.Add("Other: " & row("TAOtherText").ToString())
                End If

                ' Add the concatenated list to the new column
                row("temporaryaction") = String.Join(", ", inspectionList)
            Next



            dgvRequest.DataSource = dt
            dgvRequest.DataBind()

            For Each row As GridViewRow In dgvRequest.Rows
                Dim deviceName As String = row.Cells(4).Text ' Assuming DeviceName is in the first column
                If deviceNamesArray.Contains(deviceName) Then
                    row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                    row.ForeColor = System.Drawing.Color.White
                End If
            Next
        End Using
    End Sub

    Protected Sub lnkRDDownload_Click(sender As Object, e As EventArgs) Handles lnkRDDownload.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("RDA - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "RDA - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "RDA - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub lnkOthers1Download_Click(sender As Object, e As EventArgs) Handles lnkOthers1Download.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("Others1 - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "Others1 - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others1 - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub lnkOthers2Download_Click(sender As Object, e As EventArgs) Handles lnkOthers2Download.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("Others2 - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "Others2 - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others2 - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub lnkOthers3Download_Click(sender As Object, e As EventArgs) Handles lnkOthers3Download.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("Others3 - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "Others3 - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others3 - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub lnkOthers4Download_Click(sender As Object, e As EventArgs) Handles lnkOthers4Download.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("Others4 - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "Others4 - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others4 - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub lnkOthers5Download_Click(sender As Object, e As EventArgs) Handles lnkOthers5Download.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("Others5 - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "Others5 - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Others5 - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub lnkReliability_Click(sender As Object, e As EventArgs) Handles lnkReliability.Click
        Try
            'GET EXTENSION NAME
            Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/"))
            Dim finfo As FileInfo() = dinfo.GetFiles("Reliability - " + lblControlNo.Text & ".*")
            Dim l As Integer = finfo.Length
            Dim ext = Path.GetExtension(finfo(0).FullName)
            'DOWNLOAD
            Dim FileName As String = "Reliability - " + lblControlNo.Text + ext
            Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
            response.ClearContent()
            response.Clear()
            response.ContentType = "pdf"
            response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
            response.TransmitFile(Server.MapPath("~/AQI SYSTEM/Lot Treatment Result/") & "Reliability - " & lblControlNo.Text & ext)
            response.Flush()
            response.End()
        Catch ex As Exception
            ModalPopupExtender.Show()
        End Try
    End Sub

    Protected Sub btnExitLotTreatment_Click(sender As Object, e As EventArgs) Handles btnExitLotTreatment.Click
        MPELotTreatmentForms.Show()
    End Sub

    'Protected Sub lnkOccCDownload_Click(sender As Object, e As EventArgs) Handles lnkOccCDownload.Click
    '    Try
    '        'GET EXTENSION NAME
    '        Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/4M/"))
    '        Dim finfo As FileInfo() = dinfo.GetFiles("Occurence Cause - " + lblControlNo4M.Text & ".*")
    '        Dim l As Integer = finfo.Length
    '        Dim ext = Path.GetExtension(finfo(0).FullName)
    '        'DOWNLOAD
    '        Dim FileName As String = "Occurence Cause - " + lblControlNo4M.Text + ext
    '        Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
    '        response.ClearContent
    '        response.Clear
    '        response.ContentType = "pdf"
    '        response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
    '        response.TransmitFile(Server.MapPath("~/AQI SYSTEM/4M/") & "Occurence Cause - " & lblControlNo4M.Text & ext)
    '        response.Flush
    '        response.End
    '    Catch ex As Exception
    '        MPE4M.Show
    '    End Try
    'End Sub

    'revise by 13486
    Protected Sub lnkOccCDownload_Click(sender As Object, e As EventArgs) Handles lnkOccCDownload.Click
        Download4MFile("Occurence Cause")
    End Sub

    Protected Sub lnkCOccCDownload_Click(sender As Object, e As EventArgs) Handles lnkCOccCDownload.Click
        Download4MFile("Countermeasure for Occurence Cause")
    End Sub

    Protected Sub lnkOutCDownload_Click(sender As Object, e As EventArgs) Handles lnkOutCDownload.Click
        Download4MFile("Outflow Cause")
    End Sub

    Protected Sub lnkCOutCDownload_Click(sender As Object, e As EventArgs) Handles lnkCOutCDownload.Click
        Download4MFile("Countermeasure for Outflow Cause")
    End Sub
    Protected Sub btnlSlip_Click(sender As Object, e As EventArgs) Handles btnlSlip.Click
        Download4MFile("Lot Slip")
    End Sub
    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        Download4MFile("Work Record")
    End Sub
    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        Download4MFile("PM Records")
    End Sub
    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        Download4MFile("Inspection Record")
    End Sub
    Protected Sub LinkButton4_Click(sender As Object, e As EventArgs) Handles LinkButton4.Click
        Download4MFile("Defect Analysis Sheet")
    End Sub
    Private Sub Download4MFile(filePrefix As String)
        Try
            Dim folderPath As String = Server.MapPath("~/AQI SYSTEM/4M/")
            Dim searchPattern As String = filePrefix & " - " & lblControlNo4M.Text & ".*"

            Dim files As String() = Directory.GetFiles(folderPath, searchPattern)
            If files.Length = 0 Then
                MessageBox("File not found!")
                Exit Sub
            End If

            Dim filePath As String = files(0)
            Dim fileName As String = Path.GetFileName(filePath)

            Response.Clear()
            Response.ClearContent()
            Response.ClearHeaders()

            Response.ContentType = "application/octet-stream"

            Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
            Response.TransmitFile(filePath)

            Response.Flush()
            Response.End()

        Catch ex As Exception
            MPE4M.Show()
        End Try
    End Sub


    'Protected Sub lnkOccCDownload_Click(sender As Object, e As EventArgs) Handles lnkOccCDownload.Click
    '    Try
    '        Dim folderPath As String = Server.MapPath("~/AQI SYSTEM/4M/")
    '        Dim searchPattern As String = "Occurence Cause - " & lblControlNo4M.Text & ".*"

    '        Dim files As String() = Directory.GetFiles(folderPath, searchPattern)

    '        ' ✅ Check if file exists
    '        If files.Length > 0 Then
    '            Dim filePath As String = files(0)
    '            Dim fileName As String = Path.GetFileName(filePath)

    '            Response.Clear()
    '            Response.ClearContent()
    '            Response.ClearHeaders()

    '            ' ✅ Set correct MIME type (auto-detect)
    '            Response.ContentType = "application/octet-stream"

    '            Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
    '            Response.TransmitFile(filePath)

    '            Response.Flush()
    '            Response.End()
    '        Else
    '            MessageBox("File not found!")
    '        End If

    '    Catch ex As Exception
    '        MPE4M.Show()
    '    End Try
    'End Sub

    'Protected Sub lnkCOccCDownload_Click(sender As Object, e As EventArgs) Handles lnkCOccCDownload.Click
    '    Try
    '        'GET EXTENSION NAME
    '        Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/4M/"))
    '        Dim finfo As FileInfo() = dinfo.GetFiles("Countermeasure for Occurence Cause - " + lblControlNo4M.Text & ".*")
    '        Dim l As Integer = finfo.Length
    '        Dim ext = Path.GetExtension(finfo(0).FullName)
    '        'DOWNLOAD
    '        Dim FileName As String = "Countermeasure for Occurence Cause - " + lblControlNo4M.Text + ext
    '        Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
    '        response.ClearContent
    '        response.Clear
    '        response.ContentType = "pdf"
    '        response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
    '        response.TransmitFile(Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Occurence Cause - " & lblControlNo4M.Text & ext)
    '        response.Flush
    '        response.End
    '    Catch ex As Exception
    '        MPE4M.Show
    '    End Try
    'End Sub
    'Protected Sub lnkOutCDownload_Click(sender As Object, e As EventArgs) Handles lnkOutCDownload.Click
    '    Try
    '        'GET EXTENSION NAME
    '        Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/4M/"))
    '        Dim finfo As FileInfo() = dinfo.GetFiles("Outflow Cause - " + lblControlNo4M.Text & ".*")
    '        Dim l As Integer = finfo.Length
    '        Dim ext = Path.GetExtension(finfo(0).FullName)
    '        'DOWNLOAD
    '        Dim FileName As String = "Outflow Cause - " + lblControlNo4M.Text + ext
    '        Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
    '        response.ClearContent
    '        response.Clear
    '        response.ContentType = "pdf"
    '        response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
    '        response.TransmitFile(Server.MapPath("~/AQI SYSTEM/4M/") & "Outflow Cause - " & lblControlNo4M.Text & ext)
    '        response.Flush
    '        response.End
    '    Catch ex As Exception
    '        MPE4M.Show
    '    End Try
    'End Sub

    'Protected Sub lnkCOutCDownload_Click(sender As Object, e As EventArgs) Handles lnkCOutCDownload.Click
    '    Try
    '        'GET EXTENSION NAME
    '        Dim dinfo As DirectoryInfo = New DirectoryInfo(Server.MapPath("~/AQI SYSTEM/4M/"))
    '        Dim finfo As FileInfo() = dinfo.GetFiles("Countermeasure for Outflow Cause - " + lblControlNo4M.Text & ".*")
    '        Dim l As Integer = finfo.Length
    '        Dim ext = Path.GetExtension(finfo(0).FullName)
    '        'DOWNLOAD
    '        Dim FileName As String = "Countermeasure for Outflow Cause - " + lblControlNo4M.Text + ext
    '        Dim response As System.Web.HttpResponse = System.Web.HttpContext.Current.Response
    '        response.ClearContent
    '        response.Clear
    '        response.ContentType = "pdf"
    '        response.AddHeader("Content-Disposition", "attachment; filename=" + FileName + ";")
    '        response.TransmitFile(Server.MapPath("~/AQI SYSTEM/4M/") & "Countermeasure for Outflow Cause - " & lblControlNo4M.Text & ext)
    '        response.Flush
    '        response.End
    '    Catch ex As Exception
    '        MPE4M.Show
    '    End Try
    'End Sub




    Protected Sub btnExit4M_Click(sender As Object, e As EventArgs) Handles btnExit4M.Click
        MPEFourMForms.Show()
    End Sub

    Protected Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click

        ''NEXT >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
        Dim sp As String
        If ddlRequestType.Text = "ALL" Then
            sp = "dbo.spGetAQI1LedgerDownloadAll"
        Else
            sp = "dbo.spGetAQI1LedgerDownload"
        End If
        SpreadsheetInfo.SetLicense("E5M9-UYGW-HF3O-VETZ")
        Dim wb As ExcelFile = ExcelFile.Load(Server.MapPath("~\Resources\Raw Data.xlsx"))
        Dim ws As ExcelWorksheet
        Dim minSqlDate As New DateTime(1753, 1, 1)
        'FOR ATTACHMENT "GREATER THAN 15 RECORDS"
        'PAGE 2
        ws = wb.Worksheets(0)
        Using cmd = New SqlCommand(sp, AQIconn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@IsActive", True)




            If dtpFrom.CalendarDate = DateTime.MinValue Then
                cmd.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = DBNull.Value
            Else
                cmd.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = dtpFrom.CalendarDate
            End If

            If dtpTo.CalendarDate = DateTime.MinValue Then
                cmd.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = DBNull.Value
            Else
                cmd.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = dtpTo.CalendarDate
            End If

            'cmd.Parameters.AddWithValue("@DateFrom", Format(dtpFrom.CalendarDate, "yyyy-MM-dd"))
            'cmd.Parameters.AddWithValue("@DateTo", Format(dtpTo.CalendarDate, "yyyy-MM-dd"))
            If Not ddlRequestType.Text = "ALL" Then
                cmd.Parameters.AddWithValue("@AQIStatus", ddlRequestType.Text)
            End If
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            'PRINT USING GEMBOX
            ws.InsertDataTable(dt, New InsertDataTableOptions() With
                {
                    .ColumnHeaders = False,
                    .StartRow = 5,
                    .StartColumn = 1
                })
            Dim response As HttpResponse = Me.Response
            'Dim pdfOptions = New PdfSaveOptions() With {.SelectionType = SelectionType.EntireFile}
            wb.Save(response, "AQI Ledger - " & ddlRequestType.Text & ".xlsx")
        End Using

    End Sub


    Protected Sub dgvRequest_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgvRequest.PageIndexChanging
        dgvRequest.PageIndex = e.NewPageIndex
        loadledgerdata()
    End Sub
End Class