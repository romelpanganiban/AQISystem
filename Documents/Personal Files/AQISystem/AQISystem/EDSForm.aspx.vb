Public Class EDSForm
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Dim master As SiteMaster = CType(Me.Master, SiteMaster)
        master.ShowNavbar = False
        master.ShowFooter = False
    End Sub

    Protected Sub btnLogout_Click(sender As Object, e As EventArgs)
        Session.Clear()
        Session.Abandon()
        Response.Redirect("~/EDSLogin.aspx")
    End Sub
End Class