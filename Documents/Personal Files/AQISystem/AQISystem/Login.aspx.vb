Imports System.Data
Imports System.Data.SqlClient
Public Class Login
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session.Clear
    End Sub
    Protected Sub ValidateUser(ByVal sender As Object, ByVal e As EventArgs)
        
    End Sub
    Protected Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        Using cmd = New SqlCommand("dbo.spGetUSER", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@Username", UserName.Text)
            cmd.Parameters.AddWithValue("@Password", Password.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            if dt.Rows.Count <> 0
                Dim WProcess As String() = dt.Rows(0).Item("ProcType").Split(New Char() {"|"c})
                Session("ProcType") = dt.Rows(0).Item("ProcType")
                If WProcess.Length = 2
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = ""
                    Session("ProcType3") = ""
                    Session("ProcType4") = ""
                    Session("ProcType5") = ""
                    Session("ProcType6") = ""
                    Session("ProcType7") = ""
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 3
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = ""
                    Session("ProcType4") = ""
                    Session("ProcType5") = ""
                    Session("ProcType6") = ""
                    Session("ProcType7") = ""
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 4
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = ""
                    Session("ProcType5") = ""
                    Session("ProcType6") = ""
                    Session("ProcType7") = ""
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 5
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = ""
                    Session("ProcType6") = ""
                    Session("ProcType7") = ""
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 6
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = ""
                    Session("ProcType7") = ""
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 7
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = ""
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 8
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = ""
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 9
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = WProcess(8)
                    Session("ProcType9") = ""
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 10
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = WProcess(8)
                    Session("ProcType9") = WProcess(9)
                    Session("ProcType10") = ""
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 11
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = WProcess(8)
                    Session("ProcType9") = WProcess(9)
                    Session("ProcType10") = WProcess(10)
                    Session("ProcType11") = ""
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 12
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = WProcess(8)
                    Session("ProcType9") = WProcess(9)
                    Session("ProcType10") = WProcess(10)
                    Session("ProcType11") = WProcess(11)
                    Session("ProcType12") = ""
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 13
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = WProcess(8)
                    Session("ProcType9") = WProcess(9)
                    Session("ProcType10") = WProcess(10)
                    Session("ProcType11") = WProcess(11)
                    Session("ProcType12") = WProcess(12)
                    Session("ProcType13") = ""
                ElseIf WProcess.Length = 14
                    Session("ProcType1") = WProcess(1)
                    Session("ProcType2") = WProcess(2)
                    Session("ProcType3") = WProcess(3)
                    Session("ProcType4") = WProcess(4)
                    Session("ProcType5") = WProcess(5)
                    Session("ProcType6") = WProcess(6)
                    Session("ProcType7") = WProcess(7)
                    Session("ProcType8") = WProcess(8)
                    Session("ProcType9") = WProcess(9)
                    Session("ProcType10") = WProcess(10)
                    Session("ProcType11") = WProcess(11)
                    Session("ProcType12") = WProcess(12)
                    Session("ProcType13") = WProcess(13)
                End If
                Session("FirstName") = dt.Rows(0).Item("FirstName")
                Session("LastName") = dt.Rows(0).Item("LastName")
                Session("MiddleInitial") = dt.Rows(0).Item("MiddleInitial")
                Session("EmployeeNumber") = dt.Rows(0).Item("EmployeeNumber")
                Session("ERole") = dt.Rows(0).Item("ERole")
                Session("IsAdmin") = dt.Rows(0).Item("IsAdmin")
                'Session("ProcType") = dt.Rows(0).Item("ProcType")
                Response.Redirect("~/Dashboard.aspx")
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Invalid username or password')", true)
            End If
        End Using
    End Sub
End Class