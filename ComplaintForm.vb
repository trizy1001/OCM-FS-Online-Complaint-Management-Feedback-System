Imports System.Data.OleDb


Public Class ComplaintForm
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\trizt\OneDrive\Desktop\Final_Exam\online_complaint_feedback_management_stystem\RegForm\bin\Debug\DATABASE.accdb")

    Private Sub SubmitComplaintForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            con.Open()
            Dim query As String = "SELECT CategoryID, CategoryName FROM Categories"
            Dim cmd As New OleDbCommand(query, con)
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            Dim dt As New DataTable()
            dt.Load(reader)

            cmbCategory.DataSource = dt
            cmbCategory.DisplayMember = "CategoryName"
            cmbCategory.ValueMember = "CategoryID"

            con.Close()

        Catch ex As Exception
            MessageBox.Show("Error loading categories: " & ex.Message)
        End Try
    End Sub
    Private Sub btnSubmit_Click_1(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtTitle.Text = "" Or txtDescriptionbox.Text = "" Or cmbCategory.SelectedIndex = -1 Then
            MessageBox.Show("Please fill all fields.")
            Exit Sub
        End If

        Try
            con.Open()
            Dim query As String = "INSERT INTO Complaints (CategoryID, Title, Description, Status, DateSubmitted) " &
                              "VALUES (?, ?, ?, ?, ?)"
            Dim cmd As New OleDbCommand(query, con)

            ' Assume currentUserID is the logged-in user's ID
            cmd.Parameters.AddWithValue("?", currentUserID)
            cmd.Parameters.AddWithValue("?", cmbCategory.SelectedValue)
            cmd.Parameters.AddWithValue("?", txtTitle.Text)
            cmd.Parameters.AddWithValue("?", txtDescriptionbox.Text)
            cmd.Parameters.AddWithValue("?", "Pending") ' default status
            cmd.Parameters.AddWithValue("?", DateTime.Now)

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Complaint submitted successfully!")
            txtTitle.Clear()
            txtDescriptionbox.Clear()
            cmbCategory.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Error submitting complaint: " & ex.Message)
        End Try
    End Sub
End Class