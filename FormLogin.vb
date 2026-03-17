Imports System.Data.OleDb
Imports System.Diagnostics.Eventing
Imports System.IO
Public Class FormLogin
    Private ReadOnly connString As String =
    "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\trizt\OneDrive\Desktop\Final_Exam\online_complaint_feedback_management_stystem\RegForm\bin\Debug\DATABASE.accdb;"

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Exit()
    End Sub

    Private Sub Chckbox_password_CheckedChanged(sender As Object, e As EventArgs) Handles chckbox_password.CheckedChanged
        If chckbox_password.Checked Then
            txt_password.UseSystemPasswordChar = True
        Else
            txt_password.UseSystemPasswordChar = False
        End If
    End Sub

    Sub Login()
        Using con As New OleDbConnection(connString)
            Try
                con.Open()

                Dim query As String = "SELECT UserID, role FROM Users WHERE username=? AND [password]=?"
                Dim cmd As New OleDbCommand(query, con)

                cmd.Parameters.AddWithValue("?", CmboUsername.Text)
                cmd.Parameters.AddWithValue("?", txt_password.Text)

                Dim reader As OleDbDataReader = cmd.ExecuteReader()

                If reader.Read() Then

                    currentUserID = Convert.ToInt32(reader("UserID"))
                    currentUserRole = reader("role").ToString()

                    If currentUserRole = "Admin" Then

                        Form_Admin.TopLevel = False
                        Form1.Panel2.Controls.Clear()
                        Form1.Panel2.Controls.Add(Form_Admin)
                        Form_Admin.Show()

                    ElseIf currentUserRole = "Staff" Then

                        Form_Staff.TopLevel = False
                        Form1.Panel2.Controls.Clear()
                        Form1.Panel2.Controls.Add(Form_Staff)
                        Form_Staff.Show()

                    ElseIf currentUserRole = "Citizen" Then

                        Form_complainant.TopLevel = False
                        Form1.Panel2.Controls.Clear()
                        Form1.Panel2.Controls.Add(Form_complainant)
                        Form_complainant.Show()

                    End If

                Else
                    MessageBox.Show("Invalid email or password")
                End If

                con.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Login()
    End Sub

    Sub LoadUsernamesIntoComboBox()
        CmboUsername.Items.Clear()
        CmboUsername.DropDownStyle = ComboBoxStyle.DropDown   ' or DropDown if you want typing

        Using con As New OleDbConnection(connString)
            Using cmd As New OleDbCommand("SELECT username FROM users ORDER BY username", con)
                Try
                    con.Open()
                    Using dr As OleDbDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            If Not dr.IsDBNull(0) Then
                                CmboUsername.Items.Add(dr.GetString(0).Trim())
                            End If
                        End While
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Failed to load usernames:" & vbCrLf & ex.Message,
                                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsernamesIntoComboBox()
    End Sub


End Class