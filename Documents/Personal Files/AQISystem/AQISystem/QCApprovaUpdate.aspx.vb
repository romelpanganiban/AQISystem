Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports External.Pdf
Imports Microsoft.Ajax.Utilities

Public Class QCApprovaUpdate
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Dim dtloadtodb As DataTable


    Dim andonvar As String
    Dim occurencetrendvar As String
    'Dim defectmodevar As String
    'Dim invonafflotvar As String
    'Dim qatvar As String
    'Dim xrayvar As String
    'Dim lotoutvar As String
    'Dim lotsplitvar As String
    'Dim hundredinspvar As String
    'Dim hundredretestvar As String
    'Dim hundredreflowvar As String
    'Dim epinsortingvar As String
    'Dim other1var As String
    'Dim other2var As String
    'Dim pmrequestvar As String
    'Dim machinestopvar As String
    'Dim shipmentbanvar As String
    'Dim banissuancevar As String
    'Dim other1avar As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Session("EmployeeNumber") = Nothing Then
                Response.Redirect("~/Login.aspx")
            End If
            Page.MaintainScrollPositionOnPostBack = False
            Using cmd = New SqlCommand("dbo.spGetControlNoQC", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@ID", CInt(updatecontrolnumber))
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                'Session("ControlNo") = 
                lblcontrolnumber.Text = dt.Rows(0).Item("ControlNumber").ToString
            End Using

            Using cmd = New SqlCommand("dbo.spSelect_DefectList", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
                For i = 0 To dt.Rows.Count - 1
                    ddlCase.Items.Add(dt.Rows(i).Item("DefectMode"))
                Next
            End Using

            ''>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>


            Try
                '"~/AQI SYSTEM/Request - Occurence Case/" & Session("ControlNo") & ".jpg"

                ''added by vincent december  2022
                'for getting the appropriate picture in server by reading the extension file name in db
                Dim contno As String = lblcontrolnumber.Text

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

            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            Else
                AQIconn.Open()
            End If
            Using cmd = New SqlCommand("SELECT *   FROM [AQISDB].[dbo].[AQI1] WHERE ControlNumber='" & lblcontrolnumber.Text & "'", AQIconn)
                Dim sa = New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                sa.Fill(ds)
                dtloadtodb = ds.Tables(0)
                cmd.ExecuteNonQuery()
                If dtloadtodb.Rows.Count > 0 Then
                    loaddata_to_datatable()
                Else

                End If

            End Using

            If AQIconn.State = ConnectionState.Open Then
                AQIconn.Close()
            Else
                AQIconn.Open()
            End If
        End If
    End Sub

    Sub loaddata_to_datatable()
        'tboccurrencecase.Text = dtloadtodb.Rows(0).Item("OCCase").ToString
        tbpackage.Text = dtloadtodb.Rows(0).Item("Package").ToString
        tbdevice.Text = dtloadtodb.Rows(0).Item("Device").ToString
        tblotnumber.Text = dtloadtodb.Rows(0).Item("LotNumber").ToString
        lblupdatedby.Text = Session("EmployeeNumber")

        'Dim andon As String = dtloadtodb.Rows(0).Item("Andon").ToString
        andonvar = dtloadtodb.Rows(0).Item("Andon").ToString
        If andonvar = "YES" Then
            rbtnandon.SelectedIndex = 0
        ElseIf andonvar = "" Then
            rbtnandon.SelectedIndex = 1
        Else
            rbtnandon.SelectedIndex = -1
        End If

        tbandonperson1.Text = dtloadtodb.Rows(0).Item("AndonPerson1").ToString
        tbandonperson2.Text = dtloadtodb.Rows(0).Item("AndonPerson2").ToString
        tbandonperson3.Text = dtloadtodb.Rows(0).Item("AndonPerson3").ToString
        tbandonperson4.Text = dtloadtodb.Rows(0).Item("AndonPerson4").ToString
        tbandonperson5.Text = dtloadtodb.Rows(0).Item("AndonPerson5").ToString

        tbdpdivdept.Text = dtloadtodb.Rows(0).Item("DPDivDept").ToString
        tbdpsection.Text = dtloadtodb.Rows(0).Item("DPSection").ToString
        cbdpprocess.Text = dtloadtodb.Rows(0).Item("DPProcess").ToString
        tbdpmachine.Text = dtloadtodb.Rows(0).Item("DPMachine").ToString

        fpdivdept.Text = dtloadtodb.Rows(0).Item("FPDivDept").ToString
        tbfpsection.Text = dtloadtodb.Rows(0).Item("FPSection").ToString
        cbfpprocess.Text = dtloadtodb.Rows(0).Item("FPProcess").ToString
        tbfpmachine.Text = dtloadtodb.Rows(0).Item("FPMachine").ToString

        ' Dim occtrend As String = dtloadtodb.Rows(0).Item("OccurenceTrend").ToString
        occurencetrendvar = dtloadtodb.Rows(0).Item("OccurenceTrend").ToString
        If occurencetrendvar = "FOUND" Then
            rbtnoccurrencetrend.SelectedIndex = 0
            tbOccurenceTrend.Enabled = True
        ElseIf occurencetrendvar = "NOT FOUND" Then
            rbtnoccurrencetrend.SelectedIndex = 1
            tbOccurenceTrend.Enabled = False
        Else
            rbtnoccurrencetrend.SelectedIndex = -1
            'tbOccurenceTrend.Enabled = False
        End If

        tbOccurenceTrend.Text = dtloadtodb.Rows(0).Item("OccurenceTrendText").ToString
        ddlCase.Text = dtloadtodb.Rows(0).Item("OCCase").ToString
        tbConditionAndTrend.Text = dtloadtodb.Rows(0).Item("CondAndTrend").ToString
        'tbOccurenceDate.Text = dtloadtodb.Rows(0).Item("OccDate").ToString("yyyy-MM-dd")
        tbOccurenceDate.Text = Convert.ToDateTime(dtloadtodb.Rows(0)("OccDate")).ToString("yyyy-MM-dd")
        tbPn.Text = dtloadtodb.Rows(0).Item("ORPn").ToString
        tbN.Text = dtloadtodb.Rows(0).Item("ORN").ToString
        cbWireType.Text = dtloadtodb.Rows(0).Item("WireType").ToString
        cbLocation.Text = dtloadtodb.Rows(0).Item("Location").ToString
        tbrank.Text = dtloadtodb.Rows(0).Item("Rank").ToString

        'Dim defectmode As String = dtloadtodb.Rows(0).Item("DefectMode").ToString
        Image2.ImageUrl = "~/AQI SYSTEM/Request - Occurence Case/" & lblcontrolnumber.Text & dtloadtodb.Rows(0).Item("CaseAttached").ToString

    End Sub


    Sub clearthisform()
        lblcontrolnumber.Text = ""
        tbpackage.Text = ""
        tbdevice.Text = ""
        tblotnumber.Text = ""
        lblupdatedby.Text = ""
        rbtnandon.SelectedIndex = -1
        tbandonperson1.Text = ""
        tbandonperson2.Text = ""
        tbandonperson3.Text = ""
        tbandonperson4.Text = ""
        tbandonperson5.Text = ""

        tbdpdivdept.Text = ""
        tbdpsection.Text = ""
        cbdpprocess.SelectedIndex = -1
        tbdpmachine.Text = ""

        fpdivdept.Text = ""
        tbfpsection.Text = ""
        cbfpprocess.SelectedIndex = -1
        tbfpmachine.Text = ""

        rbtnoccurrencetrend.SelectedIndex = -1
        tbOccurenceTrend.Text = ""
        ddlCase.SelectedIndex = -1
        tbConditionAndTrend.Text = ""
        tbOccurenceDate.Text = ""
        tbPn.Text = ""
        tbN.Text = ""
        cbWireType.SelectedIndex = -1
        cbLocation.SelectedIndex = -1
        tbrank.SelectedIndex = -1
        dpdefcat.SelectedIndex = -1


        Response.Redirect("~\Dashboard.aspx")


    End Sub




    Private Sub MessageBox(ByVal msg As String)
        ''added by vincent nov 2022
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine &
               "window.alert('" + msg + "')</script>"
        Page.Controls.Add(lbl)
    End Sub

    Protected Sub rbtnoccurrencetrend_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbtnoccurrencetrend.SelectedIndexChanged
        If rbtnoccurrencetrend.SelectedIndex = 0 Then
            tbOccurenceTrend.Enabled = True
        Else
            tbOccurenceTrend.Enabled = False
            tbOccurenceTrend.Text = ""
        End If
    End Sub

    Protected Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click
        'FOR UPDATING AQI1 DATA

        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If

        If lblcontrolnumber.Text = "" Then
            MessageBox("EMPTY!")
        Else


            If rbtnandon.SelectedIndex = 0 Then
                andonvar = "YES"
            Else
                andonvar = ""
            End If

            If rbtnoccurrencetrend.SelectedIndex = 0 Then
                occurencetrendvar = "FOUND"
            Else
                occurencetrendvar = "NOT FOUND"
            End If

            Using com As New SqlCommand("UPDATE AQI1 SET 
      UpdatedBy = '" & lblupdatedby.Text & "'
      ,DateUpdated = '" & Format(Now, "yyyy-MM-dd HH:mm:ss.fff") & "'
      ,Andon = '" & andonvar & "'
      ,AndonPerson1 = '" & tbandonperson1.Text & "'
      ,AndonPerson2 = '" & tbandonperson2.Text & "'
      ,AndonPerson3 = '" & tbandonperson3.Text & "'
      ,AndonPerson4 = '" & tbandonperson4.Text & "'
      ,AndonPerson5 = '" & tbandonperson5.Text & "'
      ,DPDivDept = '" & tbdpdivdept.Text & "'
      ,DPSection = '" & tbdpsection.Text & "'
      ,DPProcess = '" & cbdpprocess.Text & "'
      ,DPMachine = '" & tbdpmachine.Text & "'
      ,FPDivDept = '" & fpdivdept.Text & "'
      ,FPSection = '" & tbfpsection.Text & "'
      ,FPProcess = '" & cbfpprocess.Text & "'
      ,FPMachine = '" & tbfpmachine.Text & "'
      ,OCCase = '" & ddlCase.Text & "'
      ,OccDate  = '" & tbOccurenceDate.Text & "'
      ,Package = '" & tbpackage.Text & "'
      ,Device = '" & tbdevice.Text & "'
      ,LotNumber = '" & tblotnumber.Text & "'
      ,ORPn = '" & tbPn.Text & "'
      ,ORN = '" & tbN.Text & "'
      ,CondAndTrend = '" & tbConditionAndTrend.Text & "'
      ,OccurenceTrend = '" & occurencetrendvar & "'
      ,OccurenceTrendText = '" & tbOccurenceTrend.Text & "'
      ,WireType = '" & cbWireType.Text & "'
      ,Location = '" & cbLocation.Text & "'
      ,Rank = '" & tbrank.Text & "'
      ,DetectCategory = '" & dpdefcat.Text & "'
  WHERE ControlNumber = '" & lblcontrolnumber.Text & "'", AQIconn)
                com.ExecuteNonQuery()

            End Using
            ' MessageBox("Successfully updated " & lblcontrolnumber.Text & ".")
        End If

        If AQIconn.State = ConnectionState.Open Then
            AQIconn.Close()
        Else
            AQIconn.Open()
        End If

        clearthisform()

    End Sub

    'Protected Sub rbtnandon_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbtnandon.SelectedIndexChanged
    '    ' MessageBox(rbtnandon.SelectedIndex)
    '    If rbtnandon.SelectedIndex = 0 Then
    '        andonvar = "Yes"
    '    ElseIf rbtnandon.SelectedIndex = -1 Then
    '        andonvar = "No"
    '    End If
    'End Sub

    Protected Sub btnSave3_Click(sender As Object, e As EventArgs) Handles btnSave3.Click
        Response.Redirect("~\Dashboard.aspx")
    End Sub
End Class