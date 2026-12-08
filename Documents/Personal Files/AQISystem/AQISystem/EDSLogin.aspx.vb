Imports System.Configuration
Imports System.Data.SqlClient
Imports AjaxControlToolkit.HtmlEditor.ToolbarButtons
Public Class EDSLogin
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        'If Session("EmpNo") Is Nothing Then
        '    Response.Redirect("~/EDSLogin.aspx")
        'End If
        Dim master As SiteMaster = CType(Me.Master, SiteMaster)
        master.ShowNavbar = False
        master.ShowFooter = False

    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        Dim connStr As String =
            ConfigurationManager.ConnectionStrings("LSIDB").ConnectionString

        Using conn As New SqlConnection(connStr)
            Dim sql As String =
                "SELECT EmpNo, Password FROM [LSIDB].[dbo].[UserAccount]
                 WHERE EmpNo = @EmpNo
                 AND Password = @Password"

            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@EmpNo", empno.Value.Trim())
                cmd.Parameters.AddWithValue("@Password", password.Value.Trim())
                conn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        'Session("UserID") = reader("UserID")
                        Session("EmpNo") = reader("EmpNo")
                        Response.Redirect("~/EDSForm.aspx")
                    Else
                        lblMessage.Text = "Invalid EmpNo or password."
                    End If

                End Using
            End Using
        End Using
    End Sub


End Class