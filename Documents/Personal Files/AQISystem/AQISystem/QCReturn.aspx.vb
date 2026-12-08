Imports System.Data
Imports System.Data.SqlClient
Public Class QCReturn
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing
            Response.Redirect("~/Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
    End Sub

    Protected Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        If txtRemarks.Text = ""
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please add remarks')", true)
            Exit Sub
        End If
        If cblReturn.Items(0).Selected = False And cblReturn.Items(1).Selected = False
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select what to return')", true)
            Exit Sub
        End If
        If cblReturn.Items(0).Selected = True Then
            Using cmd = New SqlCommand("dbo.spUpdateAQI2Return", AQIconn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                cmd.Parameters.AddWithValue("@ForSignatory", "False")
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
            End Using
        End If
        If cblReturn.Items(1).Selected = True
            Using cmd = New SqlCommand("dbo.spUpdateAQI3Return", AQIConn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@AQI1ID", Session("AQI1ID"))
                cmd.Parameters.AddWithValue("@ForSignatory", "False")
                Dim da = New SqlDataAdapter(cmd)
                Dim dt = New DataTable
                da.Fill(dt)
            End Using
        End If
        Using cmd = New SqlCommand("dbo.spUpdateAQI1Return", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@IsActive", True)
            cmd.Parameters.AddWithValue("@AQIStatus", "Feedback")
            cmd.Parameters.AddWithValue("@ID", Session("AQI1ID"))
            cmd.Parameters.AddWithValue("@QCRemarks", txtRemarks.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
        End Using
        Response.Redirect("~\Dashboard.aspx")
    End Sub
End Class