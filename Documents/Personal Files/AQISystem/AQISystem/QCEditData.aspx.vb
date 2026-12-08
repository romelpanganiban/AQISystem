Imports System.Data.SqlClient

Public Class QCEditData
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        MessageBox(Session("AQI1ID"))
        If constrring.State = ConnectionState.Open Then
            constrring.Close()
        Else
            constrring.Open()
        End If

        Using cmd As New SqlCommand("select ControlNumber from AQI1 where ID = '" & updatecontrolnumber & "'", constrring)
            Dim sa As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            sa.Fill(dt)
            cmd.ExecuteNonQuery()
            If dt.Rows.Count > 0 Then
                tbcontrolnumber.Text = dt.Rows(0).Item("ControlNumber").ToString
            End If
        End Using

        If constrring.State = ConnectionState.Open Then
            constrring.Close()
        Else
            constrring.Open()
        End If

    End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Response.Redirect("~\Dashboard.aspx")
    End Sub


    Sub clearpagedata()
        updatecontrolnumber = ""
        tbcontrolnumber.Text = ""
    End Sub


    'added by vincent 7/5/2023 for viewing variables
    Private Sub MessageBox(ByVal msg As String)
        ''Messagebox  alert popup
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine &
               "window.alert('" + msg + "')</script>"
        Page.Controls.Add(lbl)
    End Sub

End Class