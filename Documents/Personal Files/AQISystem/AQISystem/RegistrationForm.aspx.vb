Imports System.Data.SqlClient
Public Class RegistrationForm
    Inherits System.Web.UI.Page
    Public AQIconn As SqlConnection = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("AQIConn").ConnectionString)
    Dim ERole As String = ""
    Dim ProcType As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("EmployeeNumber") = Nothing
            Response.Redirect("~\Login.aspx")
        End If
        Page.MaintainScrollPositionOnPostBack = True
    End Sub

    Protected Sub RegisterButton_Click(sender As Object, e As EventArgs) Handles RegisterButton.Click
        Using cmd = New SqlCommand("dbo.spGetRegisteredEmpNo", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmployeeNumber", txtEmployeeNumber.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
            if dt.Rows.Count <> 0
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Employee Number already registered.')", true)
                Exit Sub
            End If
        End Using
        Using cmd = New SqlCommand("dbo.spInsertUSRA", AQIConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@AddedBy", Session("FirstName") & " " & Session("LastName"))
            cmd.Parameters.AddWithValue("@DateAdded", Format(Now, "yyyy-MM-dd HH:mm:ss"))
            cmd.Parameters.AddWithValue("@EmployeeNumber", txtEmployeeNumber.Text)
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
            cmd.Parameters.AddWithValue("@MiddleInitial", txtMiddleInitial.Text)
            cmd.Parameters.AddWithValue("@Username", txtUserName.Text)
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text)
            cmd.Parameters.AddWithValue("@ERole", lblRole.Text)
            cmd.Parameters.AddWithValue("@ProcType", lblProcess.Text)
            Dim da = New SqlDataAdapter(cmd)
            Dim dt = New DataTable
            da.Fill(dt)
        End Using
        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Record saved..')", true)
        Response.Redirect("~/Login.aspx")
    End Sub
    Protected Sub ddRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddRole.SelectedIndexChanged
        If ddRole.Text = "GROUP LEADER"
            ERole = "GL"
            cblProcess.Enabled = True
        ElseIf ddRole.Text = "PROCESS INCHARGE"
            ERole = "PI"
            cblProcess.Enabled = True
        ElseIf ddRole.Text = "PROCESS DEPARTMENT MANAGER"
            ERole = "PDD"
            cblProcess.Enabled = True
        ElseIf ddRole.Text = "PM / TE"
            ERole = "PM"
            cblProcess.Enabled = True
        ElseIf ddRole.Text = "PM / TE SECTION MANAGER"
            ERole = "PMS"
            cblProcess.Enabled = True
        ElseIf ddRole.Text = "PM / TE DEPARTMENT MANAGER"
            ERole = "PMD"
            cblProcess.Enabled = True
        ElseIf ddRole.Text = "QUALITY CONTROL"
            ERole = "QC"
            cblProcess.Items(0).Selected = False
            cblProcess.Items(1).Selected = False
            cblProcess.Items(2).Selected = False
            cblProcess.Items(3).Selected = False
            cblProcess.Items(4).Selected = False
            cblProcess.Items(5).Selected = False
            cblProcess.Items(6).Selected = False
            cblProcess.Items(7).Selected = False
            cblProcess.Items(8).Selected = False
            cblProcess.Items(9).Selected = True
            cblProcess.Items(10).Selected = False
            cblProcess.Items(11).Selected = False
            cblProcess.Items(12).Selected = False
            cblProcess.Enabled = False
        ElseIf ddRole.Text = "QUALITY CONTROL INCHARGE"
            ERole = "QC"
            cblProcess.Items(0).Selected = False
            cblProcess.Items(1).Selected = False
            cblProcess.Items(2).Selected = False
            cblProcess.Items(3).Selected = False
            cblProcess.Items(4).Selected = False
            cblProcess.Items(5).Selected = False
            cblProcess.Items(6).Selected = False
            cblProcess.Items(7).Selected = False
            cblProcess.Items(8).Selected = False
            cblProcess.Items(9).Selected = True
            cblProcess.Items(10).Selected = False
            cblProcess.Items(11).Selected = False
            cblProcess.Items(12).Selected = False
            cblProcess.Enabled = False
        ElseIf ddRole.Text = "QUALITY CONTROL MANAGER"
            ERole = "QCM"
            cblProcess.Items(0).Selected = False
            cblProcess.Items(1).Selected = False
            cblProcess.Items(2).Selected = False
            cblProcess.Items(3).Selected = False
            cblProcess.Items(4).Selected = False
            cblProcess.Items(5).Selected = False
            cblProcess.Items(6).Selected = False
            cblProcess.Items(7).Selected = False
            cblProcess.Items(8).Selected = False
            cblProcess.Items(9).Selected = True
            cblProcess.Items(10).Selected = False
            cblProcess.Items(11).Selected = False
            cblProcess.Items(12).Selected = False
            cblProcess.Enabled = False
        End If
        lblRole.Text = ERole
    End Sub

    Protected Sub cblProcess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cblProcess.SelectedIndexChanged,ddRole.SelectedIndexChanged
        If cblProcess.Items(0).Selected = True
            ProcType = ProcType & "|DC"
        Else
            If ProcType.Contains("DC") = True
                ProcType.Replace("|DC","")
            End If
        End If
        If cblProcess.Items(1).Selected = True
            ProcType = ProcType & "|DB"
        Else
            If ProcType.Contains("DB") = True
                ProcType.Replace("|DB","")
            End If
        End If
        If cblProcess.Items(2).Selected = True
            ProcType = ProcType & "|WB"
        Else
            If ProcType.Contains("WB") = True
                ProcType.Replace("|WB","")
            End If
        End If
        If cblProcess.Items(3).Selected = True
            ProcType = ProcType & "|MP"
        Else
            If ProcType.Contains("MP") = True
                ProcType.Replace("|MP","")
            End If
        End If
        If cblProcess.Items(4).Selected = True
            ProcType = ProcType & "|PL"
        Else
            If ProcType.Contains("PL") = True
                ProcType.Replace("|PL","")
            End If
        End If
        If cblProcess.Items(5).Selected = True
            ProcType = ProcType & "|FL"
        Else
            If ProcType.Contains("FL") = True
                ProcType.Replace("|FL","")
            End If
        End If
        If cblProcess.Items(6).Selected = True
            ProcType = ProcType & "|FT"
        Else
            If ProcType.Contains("FT") = True
                ProcType.Replace("|FT","")
            End If
        End If
        If cblProcess.Items(7).Selected = True
            ProcType = ProcType & "|TP"
        Else
            If ProcType.Contains("TP") = True
                ProcType.Replace("|TP","")
            End If
        End If
        If cblProcess.Items(8).Selected = True
            ProcType = ProcType & "|INSP"
        Else
            If ProcType.Contains("INSP") = True
                ProcType.Replace("|INSP","")
            End If
        End If
        If cblProcess.Items(9).Selected = True
            ProcType = ProcType & "|ALL"
        Else
            If ProcType.Contains("ALL") = True
                ProcType.Replace("|ALL","")
            End If
        End If
        If cblProcess.Items(10).Selected = True
            ProcType = ProcType & "|SH"
        Else
            If ProcType.Contains("SH") = True
                ProcType.Replace("|SH","")
            End If
        End If
        If cblProcess.Items(11).Selected = True
            ProcType = ProcType & "|CB"
        Else
            If ProcType.Contains("CB") = True
                ProcType.Replace("|CB","")
            End If
        End If
        If cblProcess.Items(12).Selected = True
            ProcType = ProcType & "|TC"
        Else
            If ProcType.Contains("TC") = True
                ProcType.Replace("|TC","")
            End If
        End If
        lblProcess.Text = ProcType
    End Sub
End Class