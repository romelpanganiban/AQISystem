Imports System.Data
Imports System.Data.SqlClient
Public Class FeedbackProcess
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Public RAISconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("RAISConn").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load




        If Session("EmployeeNumber") = Nothing Then
            Response.Redirect("~\Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
        'Load data to Lot summary
        If Not IsPostBack Then


            lblLotNo.Text = Session("LotNumber")
            lblProcess.Text = Session("Process")
            lblMachineNo.Text = Session("FPMachine")

            Using cmd = New SqlCommand("dbo.spGetLotSummary", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@LotNumber", Session("LotNumber"))
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)


                dgvAffectedLots.DataSource = dt
                dgvAffectedLots.DataBind()


                'Session("LotNumber") = lblLotNo.Text
                'lblMachineNo.Text = dgvAffectedLots.SelectedDataKey(0)
                'lblLotNo.Text = dgvAffectedLots.SelectedDataKey(1)
                'lblProcess.Text = dgvAffectedLots.SelectedDataKey(2)

                For Each row As GridViewRow In dgvAffectedLots.Rows
                    Dim deviceName As String = row.Cells(5).Text ' Assuming DeviceName is in the first column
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
            lblFeedbackProcess.Text = "Feedback Process : " & Session("Process")
        End If
    End Sub

    Protected Sub dgvAffectedLots_SelectedIndexChanged(sender As Object, e As EventArgs) Handles dgvAffectedLots.SelectedIndexChanged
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
        Session("LotNumber") = lblLotNo.Text
        lblMachineNo.Text = dgvAffectedLots.SelectedDataKey(0)
        lblLotNo.Text = dgvAffectedLots.SelectedDataKey(1)
        lblProcess.Text = dgvAffectedLots.SelectedDataKey(2)
        Using cmd = New SqlCommand("dbo.spGetFeedbackLots2", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@MachineNo", lblMachineNo.Text)
            cmd.Parameters.AddWithValue("@Assylotno", lblLotNo.Text)
            cmd.Parameters.AddWithValue("@ProcessName", lblProcess.Text)
            cmd.Parameters.AddWithValue("@Minus", txtMinusLots.Text)
            cmd.Parameters.AddWithValue("@Plus", txtPlusLots.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)

            dgvAffectedLotsInMachine.DataSource = dt
            dgvAffectedLotsInMachine.DataBind()
            Session("AffectedLotsData") = dt
            For Each row As GridViewRow In dgvAffectedLotsInMachine.Rows
                Dim deviceName As String = row.Cells(4).Text ' Assuming DeviceName is in the first column
                If deviceNamesArray.Contains(deviceName) Then
                    row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                    row.ForeColor = System.Drawing.Color.White
                End If

                If deviceNamesArray1.Contains(deviceName) Then
                    row.BackColor = System.Drawing.ColorTranslator.FromHtml("#337ab7")
                    row.ForeColor = System.Drawing.Color.White
                End If
            Next

            dgvAffectedLotsInMachine.Rows(CInt(txtMinusLots.Text)).BackColor = System.Drawing.Color.Yellow
            dgvAffectedLotsInMachine.Rows(CInt(txtMinusLots.Text)).ForeColor = System.Drawing.Color.Black
        End Using
        ModalAffectedLots.Show
    End Sub

    Protected Sub btnLotTreatment_Click(sender As Object, e As EventArgs) Handles btnLotTreatment.Click

        btnLotTreatment.Enabled = False

        AQIconn.Open()
        RAISconn.Open()

        Dim tran As SqlTransaction = AQIconn.BeginTransaction()

        Try
            ' Update feedback machine
            Using cmd As New SqlCommand("dbo.spUpdateFeedbackMachine", AQIconn, tran)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@FPMachine", lblMachineNo.Text)
                cmd.Parameters.AddWithValue("@FeedbackTime", Date.Now)
                cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                cmd.ExecuteNonQuery()
            End Using

            Dim discoveryLot As Integer = CInt(txtMinusLots.Text) * -1
            Dim insertedLots As New HashSet(Of String)

            For Each row As GridViewRow In dgvAffectedLotsInMachine.Rows

                Dim lotNumber As String = row.Cells(2).Text
                If insertedLots.Contains(lotNumber) Then Continue For
                insertedLots.Add(lotNumber)

                ' Insert LOTR
                Using cmd As New SqlCommand("dbo.spInsertLOTR", AQIconn, tran)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@AddedBy", Session("FirstName") & " " & Session("LastName"))
                    cmd.Parameters.AddWithValue("@DateAdded", Date.Now)
                    cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                    cmd.Parameters.AddWithValue("@PDDate", CDate(row.Cells(7).Text))
                    cmd.Parameters.AddWithValue("@Package", row.Cells(3).Text)
                    cmd.Parameters.AddWithValue("@DeviceName", row.Cells(4).Text)
                    cmd.Parameters.AddWithValue("@LotNumber", lotNumber)
                    cmd.Parameters.AddWithValue("@MachineNo", row.Cells(0).Text)
                    cmd.Parameters.AddWithValue("@WProcess", row.Cells(1).Text)
                    cmd.Parameters.AddWithValue("@DiscoveryLot", discoveryLot)
                    cmd.ExecuteNonQuery()
                End Using

                ' Lot hold (RAIS DB)
                Using cmd As New SqlCommand("dbo.sprAQISystemRAISLotHold", RAISconn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@action", "HOLD")
                    cmd.Parameters.AddWithValue("@AssyLotNo", lotNumber)
                    cmd.Parameters.AddWithValue("@HoldDate", Date.Now)
                    cmd.Parameters.AddWithValue("@Empname", Session("FirstName") & " " & Session("LastName"))
                    cmd.Parameters.AddWithValue("@Empno", Session("EmployeeNumber"))
                    cmd.Parameters.AddWithValue("@Division", "")
                    cmd.Parameters.AddWithValue("@Process", row.Cells(1).Text)
                    cmd.Parameters.AddWithValue("@ReleasebyEmpno", Session("EmployeeNumber"))
                    cmd.Parameters.AddWithValue("@AccountLevel", Session("ERole"))
                    cmd.ExecuteNonQuery()
                End Using

                discoveryLot += 1
            Next

            tran.Commit()

            Session("LotNumber") = lblLotNo.Text
            Response.Redirect("~/LotTreatmentResult.aspx", False)

        Catch ex As Exception
            tran.Rollback()
            Throw

        Finally
            If AQIconn.State = ConnectionState.Open Then AQIconn.Close()
            If RAISconn.State = ConnectionState.Open Then RAISconn.Close()
            btnLotTreatment.Enabled = True
        End Try

    End Sub

    'Protected Sub btnLotTreatment_Click(sender As Object, e As EventArgs) Handles btnLotTreatment.Click
    '    Using cmd = New SqlCommand("dbo.spUpdateFeedbackMachine", AQIconn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.AddWithValue("@FPMachine", lblMachineNo.Text)
    '        cmd.Parameters.AddWithValue("@FeedbackTime", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
    '        cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '        Dim da = New SqlDataAdapter(cmd)
    '        Dim dt = New DataTable
    '        da.Fill(dt)
    '    End Using
    '    Dim DiscoveryNumber As Integer = CInt(txtMinusLots.Text) * -1
    '    For i = 0 To dgvAffectedLotsInMachine.Rows.Count - 1
    '        Using cmd = New SqlCommand("dbo.spInsertLOTR", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@AddedBy", Session("FirstName") & " " & Session("LastName"))
    '            cmd.Parameters.AddWithValue("@DateAdded", Format(Date.Now, "yyyy-MM-dd HH:mm:ss"))
    '            cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
    '            cmd.Parameters.AddWithValue("@PDDate", dgvAffectedLotsInMachine.Rows(i).Cells(7).Text)
    '            cmd.Parameters.AddWithValue("@Package", dgvAffectedLotsInMachine.Rows(i).Cells(3).Text)
    '            cmd.Parameters.AddWithValue("@DeviceName", dgvAffectedLotsInMachine.Rows(i).Cells(4).Text)
    '            cmd.Parameters.AddWithValue("@LotNumber", dgvAffectedLotsInMachine.Rows(i).Cells(2).Text)
    '            cmd.Parameters.AddWithValue("@MachineNo", dgvAffectedLotsInMachine.Rows(i).Cells(0).Text)
    '            cmd.Parameters.AddWithValue("@WProcess", dgvAffectedLotsInMachine.Rows(i).Cells(1).Text)
    '            cmd.Parameters.AddWithValue("@DiscoveryLot", DiscoveryNumber)
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '        End Using
    '        'Lot Hold Function
    '        Using cmd = New SqlCommand("dbo.sprAQISystemRAISLotHold", RAISconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@action", "HOLD")
    '            cmd.Parameters.AddWithValue("@AssyLotNo", dgvAffectedLotsInMachine.Rows(i).Cells(2).Text)
    '            cmd.Parameters.AddWithValue("@HoldDate", Format(Now, "yyyy-MM-dd HH:mm:ss.fff"))
    '            cmd.Parameters.AddWithValue("@Empname", Session("FirstName") & " " & Session("LastName"))
    '            cmd.Parameters.AddWithValue("@Empno", Session("EmployeeNumber"))
    '            cmd.Parameters.AddWithValue("@Division", "")
    '            cmd.Parameters.AddWithValue("@Process", dgvAffectedLotsInMachine.Rows(i).Cells(1).Text)
    '            cmd.Parameters.AddWithValue("@ReleasebyEmpno", Session("EmployeeNumber"))
    '            cmd.Parameters.AddWithValue("@AccountLevel", Session("ERole"))
    '            Dim da = New SqlDataAdapter(cmd)
    '            Dim dt = New DataTable
    '            da.Fill(dt)
    '        End Using
    '        DiscoveryNumber += 1
    '    Next
    '    Session("LotNumber") = lblLotNo.Text
    '    Response.Redirect("~\LotTreatmentResult.aspx")
    'End Sub



    'Protected Sub btnLotTreatment_Click(sender As Object, e As EventArgs) Handles btnLotTreatment.Click
    '    Dim aqiConnStr As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
    '    Dim raisConnStr As String = ConfigurationManager.ConnectionStrings("RAISConn").ConnectionString

    '    ' 1) Update feedback machine (AQI)
    '    Using AQIconn As New SqlConnection(aqiConnStr)
    '        AQIconn.Open()
    '        Using cmd As New SqlCommand("dbo.spUpdateFeedbackMachine", AQIconn)
    '            cmd.CommandType = CommandType.StoredProcedure
    '            cmd.Parameters.AddWithValue("@FPMachine", lblMachineNo.Text)
    '            cmd.Parameters.AddWithValue("@FeedbackTime", DateTime.Now)
    '            cmd.Parameters.AddWithValue("@AQI1ID", Convert.ToInt32(Session("AQI1ID")))
    '            Using da As New SqlDataAdapter(cmd)
    '                Dim dt As New DataTable()
    '                da.Fill(dt)
    '            End Using
    '        End Using
    '    End Using

    '    ' Discovery start
    '    Dim startNum As Integer = 0
    '    Integer.TryParse(txtMinusLots.Text, startNum)
    '    Dim DiscoveryNumber As Integer = startNum * -1

    '    ' 2) Insert per lot (AQI) and hold in RAIS
    '    For i As Integer = 0 To dgvAffectedLotsInMachine.Rows.Count - 1
    '        ' Insert LOTR (AQI)
    '        Using AQIconn As New SqlConnection(aqiConnStr)
    '            AQIconn.Open()
    '            Using cmd As New SqlCommand("dbo.spInsertLOTR", AQIconn)
    '                cmd.CommandType = CommandType.StoredProcedure
    '                cmd.Parameters.AddWithValue("@AddedBy", (Convert.ToString(Session("FirstName")) & " " & Convert.ToString(Session("LastName"))).Trim())
    '                cmd.Parameters.AddWithValue("@DateAdded", DateTime.Now)
    '                cmd.Parameters.AddWithValue("@AQI1ID", Convert.ToInt32(Session("AQI1ID")))
    '                cmd.Parameters.AddWithValue("@PDDate", dgvAffectedLotsInMachine.Rows(i).Cells(7).Text)
    '                cmd.Parameters.AddWithValue("@Package", dgvAffectedLotsInMachine.Rows(i).Cells(3).Text)
    '                cmd.Parameters.AddWithValue("@DeviceName", dgvAffectedLotsInMachine.Rows(i).Cells(4).Text)
    '                cmd.Parameters.AddWithValue("@LotNumber", dgvAffectedLotsInMachine.Rows(i).Cells(2).Text)
    '                cmd.Parameters.AddWithValue("@MachineNo", dgvAffectedLotsInMachine.Rows(i).Cells(0).Text)
    '                cmd.Parameters.AddWithValue("@WProcess", dgvAffectedLotsInMachine.Rows(i).Cells(1).Text)
    '                cmd.Parameters.AddWithValue("@DiscoveryLot", DiscoveryNumber)
    '                Using da As New SqlDataAdapter(cmd)
    '                    Dim dt As New DataTable()
    '                    da.Fill(dt)
    '                End Using
    '            End Using
    '        End Using

    '        ' Hold lot (RAIS)
    '        Using RAISconn As New SqlConnection(raisConnStr)
    '            RAISconn.Open()
    '            Using cmd As New SqlCommand("dbo.sprAQISystemRAISLotHold", RAISconn)
    '                cmd.CommandType = CommandType.StoredProcedure
    '                cmd.Parameters.AddWithValue("@action", "HOLD")
    '                cmd.Parameters.AddWithValue("@AssyLotNo", dgvAffectedLotsInMachine.Rows(i).Cells(2).Text)
    '                cmd.Parameters.AddWithValue("@HoldDate", DateTime.Now)
    '                cmd.Parameters.AddWithValue("@Empname", (Convert.ToString(Session("FirstName")) & " " & Convert.ToString(Session("LastName"))).Trim())
    '                cmd.Parameters.AddWithValue("@Empno", Convert.ToString(Session("EmployeeNumber")))
    '                cmd.Parameters.AddWithValue("@Division", "")
    '                cmd.Parameters.AddWithValue("@Process", dgvAffectedLotsInMachine.Rows(i).Cells(1).Text)
    '                cmd.Parameters.AddWithValue("@ReleasebyEmpno", Convert.ToString(Session("EmployeeNumber")))
    '                cmd.Parameters.AddWithValue("@AccountLevel", Convert.ToString(Session("ERole")))
    '                Using da As New SqlDataAdapter(cmd)
    '                    Dim dt As New DataTable()
    '                    da.Fill(dt)
    '                End Using
    '            End Using
    '        End Using

    '        DiscoveryNumber += 1
    '    Next

    '    Session("LotNumber") = lblLotNo.Text
    '    Response.Redirect("~\LotTreatmentResult.aspx", False)
    '    Context.ApplicationInstance.CompleteRequest()
    'End Sub

    '    Protected Sub btnLotTreatment_Click(sender As Object, e As EventArgs) Handles btnLotTreatment.Click
    '        Dim aqiConnStr As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
    '        Dim raisConnStr As String = ConfigurationManager.ConnectionStrings("RAISConn").ConnectionString

    '1) Update feedback machine (AQI)
    '        Using AQIconn As New SqlConnection(aqiConnStr)
    '            AQIconn.Open()
    '            Using cmd As New SqlCommand("dbo.spUpdateFeedbackMachine", AQIconn)
    '                cmd.CommandType = CommandType.StoredProcedure
    '                cmd.Parameters.AddWithValue("@FPMachine", lblMachineNo.Text)
    '                cmd.Parameters.AddWithValue("@FeedbackTime", DateTime.Now)
    '                cmd.Parameters.AddWithValue("@AQI1ID", Convert.ToString(Session("AQI1ID")))
    '                Using da As New SqlDataAdapter(cmd)
    '                    Dim dt As New DataTable()
    '                    da.Fill(dt)
    '                End Using
    '            End Using
    '        End Using

    '        Discovery start
    '        Dim startNum As Integer = 0
    '        Integer.TryParse(txtMinusLots.Text, startNum)
    '        Dim DiscoveryNumber As Integer = startNum * -1

    '2) Insert per lot (AQI) and hold in RAIS
    '        For i As Integer = 0 To dgvAffectedLotsInMachine.Rows.Count - 1
    '            Insert LOTR(AQI)
    '            Using AQIconn As New SqlConnection(aqiConnStr)
    '                AQIconn.Open()
    '                Using cmd As New SqlCommand("dbo.spInsertLOTR", AQIconn)
    '                    cmd.CommandType = CommandType.StoredProcedure
    '                    cmd.Parameters.AddWithValue("@AddedBy", (Convert.ToString(Session("FirstName")) & " " & Convert.ToString(Session("LastName"))).Trim())
    '                    cmd.Parameters.AddWithValue("@DateAdded", DateTime.Now)
    '                    cmd.Parameters.AddWithValue("@AQI1ID", Convert.ToString(Session("AQI1ID")))
    '                    cmd.Parameters.AddWithValue("@PDDate", dgvAffectedLotsInMachine.Rows(i).Cells(7).Text)
    '                    cmd.Parameters.AddWithValue("@Package", dgvAffectedLotsInMachine.Rows(i).Cells(3).Text)
    '                    cmd.Parameters.AddWithValue("@DeviceName", dgvAffectedLotsInMachine.Rows(i).Cells(4).Text)
    '                    cmd.Parameters.AddWithValue("@LotNumber", dgvAffectedLotsInMachine.Rows(i).Cells(2).Text)
    '                    cmd.Parameters.AddWithValue("@MachineNo", dgvAffectedLotsInMachine.Rows(i).Cells(0).Text)
    '                    cmd.Parameters.AddWithValue("@WProcess", dgvAffectedLotsInMachine.Rows(i).Cells(1).Text)
    '                    cmd.Parameters.AddWithValue("@DiscoveryLot", DiscoveryNumber)
    '                    Using da As New SqlDataAdapter(cmd)
    '                        Dim dt As New DataTable()
    '                        da.Fill(dt)
    '                    End Using
    '                End Using
    '            End Using

    '            Hold lot(RAIS)
    '            Using RAISconn As New SqlConnection(raisConnStr)
    '                RAISconn.Open()
    '                Using cmd As New SqlCommand("dbo.sprAQISystemRAISLotHold", RAISconn)
    '                    cmd.CommandType = CommandType.StoredProcedure
    '                    cmd.Parameters.AddWithValue("@action", "HOLD")
    '                    cmd.Parameters.AddWithValue("@AssyLotNo", dgvAffectedLotsInMachine.Rows(i).Cells(2).Text)
    '                    cmd.Parameters.AddWithValue("@HoldDate", DateTime.Now)
    '                    cmd.Parameters.AddWithValue("@Empname", (Convert.ToString(Session("FirstName")) & " " & Convert.ToString(Session("LastName"))).Trim())
    '                    cmd.Parameters.AddWithValue("@Empno", Convert.ToString(Session("EmployeeNumber")))
    '                    cmd.Parameters.AddWithValue("@Division", "")
    '                    cmd.Parameters.AddWithValue("@Process", dgvAffectedLotsInMachine.Rows(i).Cells(1).Text)
    '                    cmd.Parameters.AddWithValue("@ReleasebyEmpno", Convert.ToString(Session("EmployeeNumber")))
    '                    cmd.Parameters.AddWithValue("@AccountLevel", Convert.ToString(Session("ERole")))
    '                    Using da As New SqlDataAdapter(cmd)
    '                        Dim dt As New DataTable()
    '                        da.Fill(dt)
    '                    End Using
    '                End Using
    '            End Using

    '            DiscoveryNumber += 1
    '        Next

    '        Session("LotNumber") = lblLotNo.Text
    '        Response.Redirect("~\LotTreatmentResult.aspx", False)
    '        Context.ApplicationInstance.CompleteRequest()
    '    End Sub


    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ModalAffectedLots.Hide
    End Sub
End Class