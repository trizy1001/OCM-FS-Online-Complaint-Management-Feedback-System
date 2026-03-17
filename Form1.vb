Imports System.Data.OleDb

Public Class Form1
    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FormLogin.TopLevel = False
        Panel2.Controls.Add(FormLogin)
        FormLogin.BringToFront()
        FormLogin.Show()
    End Sub

    Private Sub BtnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        RegForm.TopLevel = False
        Panel2.Controls.Add(RegForm)
        RegForm.BringToFront()
        RegForm.Show()
    End Sub
End Class