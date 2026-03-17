Public Class Form_complainant

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Application.Exit()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Form1.Show()
        Me.Hide()
    End Sub
    Private Sub Form_complainant_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComplaintDashboard_frm.TopLevel = False
        Panel2.Controls.Add(ComplaintDashboard_frm)
        ComplaintDashboard_frm.BringToFront()
        ComplaintDashboard_frm.Show()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ComplaintDashboard_frm.TopLevel = False
        Panel2.Controls.Add(ComplaintDashboard_frm)
        ComplaintDashboard_frm.BringToFront()
        ComplaintDashboard_frm.Show()
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ComplaintForm.TopLevel = False
        Panel2.Controls.Add(ComplaintForm)
        ComplaintForm.BringToFront()
        ComplaintForm.Show()
    End Sub
End Class