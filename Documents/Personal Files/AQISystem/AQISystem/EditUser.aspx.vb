Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class EditUser
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Request.QueryString("ID") IsNot Nothing Then
                Dim userID As Integer = Convert.ToInt32(Request.QueryString("ID"))
                LoadUser(userID)
            End If
        End If
    End Sub

    Private Sub LoadUser(ByVal userID As Integer)
        Dim connStr As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
        Using conn As New SqlConnection(connStr)
            Dim query As String = "SELECT * FROM [AQISDB].[dbo].[USRA] WHERE ID = @ID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", userID)
                conn.Open()
                Dim dr As SqlDataReader = cmd.ExecuteReader()
                If dr.Read() Then

                    txtEmployeeNumber.Text = dr("EmployeeNumber").ToString()
                    txtFirstName.Text = dr("FirstName").ToString()
                    txtLastName.Text = dr("LastName").ToString()
                    txtMiddleInitial.Text = dr("MiddleInitial").ToString()
                    txtUserName.Text = dr("Username").ToString()
                    txtPassword.Text = dr("Password").ToString()
                    If Session("FirstName") IsNot Nothing AndAlso Session("LastName") IsNot Nothing Then
                        txtUpdatedBy.Text = Session("FirstName").ToString() & " " &
                        Session("LastName").ToString()
                    End If

                    txtUpdatedDate.Text = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss")
                    Dim roleValue As String = dr("ERole").ToString().Trim()
                    If ddRole.Items.FindByValue(roleValue) IsNot Nothing Then
                        ddRole.ClearSelection()
                        ddRole.Items.FindByValue(roleValue).Selected = True
                    End If

                    For Each item As ListItem In cblProcess.Items
                        item.Selected = False
                    Next
                    Dim procType As String = dr("ProcType").ToString()

                    For Each item As ListItem In cblProcess.Items
                        item.Selected = False

                        If procType.Contains(item.Value) Then
                            item.Selected = True
                        End If
                    Next
                End If
                dr.Close()
            End Using
        End Using
    End Sub


    Protected Sub UpdateButton_Click(sender As Object, e As EventArgs) Handles UpdateButton.Click
        Dim userID As Integer = Convert.ToInt32(Request.QueryString("ID"))
        Dim selectedProcesses As String = ""
        For Each item As ListItem In cblProcess.Items
            If item.Selected Then
                If selectedProcesses <> "" Then
                    selectedProcesses &= ""
                End If
                selectedProcesses &= item.Value
            End If
        Next
        Dim connStr As String = ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString
        Using conn As New SqlConnection(connStr)
            Dim query As String =
                "UPDATE USRA
                 SET EmployeeNumber=@EmployeeNumber,
                     FirstName=@FirstName,
                     LastName=@LastName,
                     MiddleInitial=@MiddleInitial,
                     Username=@Username,
                     [Password]=@Password,
                     UpdatedBy = @UpdatedBy,
                     DateUpdated = @DateUpdated,
                     ERole=@ERole,
                     ProcType=@ProcType                     
                 WHERE ID=@ID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", userID)
                cmd.Parameters.AddWithValue("@EmployeeNumber", txtEmployeeNumber.Text.Trim())
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim())
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim())
                cmd.Parameters.AddWithValue("@MiddleInitial", txtMiddleInitial.Text.Trim())
                cmd.Parameters.AddWithValue("@Username", txtUserName.Text.Trim())
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                cmd.Parameters.AddWithValue("@UpdatedBy", txtUpdatedBy.Text.Trim())
                cmd.Parameters.Add("@DateUpdated", SqlDbType.DateTime).Value = DateTime.Now
                'cmd.Parameters.Add("@DateUpdated", SqlDbType.DateTime).Value = Convert.ToDateTime(txtUpdatedDate.Text)
                cmd.Parameters.AddWithValue("@ERole", ddRole.SelectedValue)
                cmd.Parameters.AddWithValue("@ProcType", selectedProcesses)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        Response.Redirect("UserManagement.aspx", False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub
End Class