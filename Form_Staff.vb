Imports System.Data.OleDb
Public Class Form_Staff
    Dim con As New OleDb.OleDbConnection(
        "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\trizt\OneDrive\Desktop\Final_Exam\online_complaint_feedback_management_stystem\RegForm\bin\DATABASE.accdb"
        )

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Application.Exit()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class