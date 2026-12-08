Public Class SiteMaster
    Inherits MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

    End Sub
    Public Property ShowNavbar As Boolean
        Get
            Return navBarContainer.Visible
        End Get
        Set(value As Boolean)
            navBarContainer.Visible = value
        End Set
    End Property

    Public Property ShowFooter As Boolean
        Get
            Return footer.Visible
        End Get
        Set(value As Boolean)
            footer.Visible = value
        End Set
    End Property
End Class