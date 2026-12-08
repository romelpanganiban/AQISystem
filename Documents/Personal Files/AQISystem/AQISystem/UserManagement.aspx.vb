Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class UserManagement
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadUsers()
        End If

    End Sub

    Private Sub LoadUsers()
        Dim connStr As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString

        Using conn As New SqlConnection(connStr)
            Dim query As String = "SELECT ID,AddedBy, DateAdded, UpdatedBy, DateUpdated, EmployeeNumber, FirstName, LastName, MiddleInitial, Username, Password, ERole, ProcType FROM [AQISDB].[dbo].[USRA]"

            Using cmd As New SqlCommand(query, conn)
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                gvUsers.DataSource = dt
                gvUsers.DataBind()
            End Using
        End Using
    End Sub
    Protected Sub gvUsers_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "EditUser" Then
            Dim userID As Integer = Convert.ToInt32(e.CommandArgument)
            Response.Redirect("EditUser.aspx?ID=" & userID)
        End If
    End Sub

    Protected Sub gvUsers_PreRender(sender As Object, e As EventArgs)

        If gvUsers.Rows.Count > 0 Then
            gvUsers.UseAccessibleHeader = True
            gvUsers.HeaderRow.TableSection = TableRowSection.TableHeader
        End If

    End Sub

End Class