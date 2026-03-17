Imports System.Data.OleDb

Public Class Form1
    Dim provider As String
    Dim dataFile As String
    Dim connString As String
    Dim conn As New OleDbConnection()

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        provider = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source="
        dataFile = "C:\Users\trizt\OneDrive\Desktop\Access Database\Database.mdb"
        connString = provider & dataFile
        conn.ConnectionString = connString

        Dim str As String
        str = "INSERT INTO Table1 ([ID], [User], [Password]) VALUES (?, ?, ?)"
        Dim cmd As New OleDbCommand(str, conn)
        cmd.Parameters.Add(New OleDbParameter("?", CInt(TextBox1.Text)))
        cmd.Parameters.Add(New OleDbParameter("?", CType(TextBox2.Text, String)))
        cmd.Parameters.Add(New OleDbParameter("?", CType(TextBox3.Text, String)))
        conn.Open()



        Try
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            MessageBox.Show("Data Inserted Successfully")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try

    End Sub
End Class
