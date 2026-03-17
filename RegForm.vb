Imports System.Data.OleDb
Imports System.IO
Public Class RegForm
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\trizt\OneDrive\Desktop\Final_Exam\online_complaint_feedback_management_stystem\RegForm\bin\Debug\DATABASE.accdb")
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Application.Exit()
    End Sub
    Private Sub Btnback_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        FormLogin.Show()
        Me.Hide()
    End Sub
    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles chckbox_pass.CheckedChanged
        If chckbox_pass.Checked Then
            txt_password.UseSystemPasswordChar = False
        Else
            txt_password.UseSystemPasswordChar = True
        End If
    End Sub
    Private Sub Btn_addpic_Click(sender As Object, e As EventArgs) Handles btn_addpic.Click
        Dim pic As New OpenFileDialog With {
            .Filter = "Choose Image(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif"
        }
        If pic.ShowDialog() = DialogResult.OK Then
            picturebox_user.Image = Image.FromFile(pic.FileName)
        End If
    End Sub
    Private Sub SaveUser()
        Dim access As String =
            "INSERT INTO users ([username], [surname], [password], [email], [role], [DOB], [status], [profile]) " &
            "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
        Using cmd As New OleDbCommand(access, con)
            Try
                con.Open()
                ' 1. username
                cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim())
                ' 2. surname
                cmd.Parameters.AddWithValue("?", txtsurname.Text.Trim())
                ' 3. password – WARNING: store hashed password in real app!
                cmd.Parameters.AddWithValue("?", txt_password.Text)
                ' 4. email
                cmd.Parameters.AddWithValue("?", txt_email.Text.Trim())
                ' 5. role
                cmd.Parameters.AddWithValue("?", cmbobox_role.Text)
                ' 6. DOB
                Dim dob As Date
                If Date.TryParse(date_time.Text.Trim(), dob) Then
                    cmd.Parameters.AddWithValue("?", dob)
                Else
                    cmd.Parameters.AddWithValue("?", DBNull.Value)
                End If
                ' 7. status (checkbox → Boolean)
                cmd.Parameters.AddWithValue("?", chckbox_status.Checked)
                ' 8. profile picture (binary)
                Using ms As New MemoryStream()
                    picturebox_user.Image.Save(ms, Imaging.ImageFormat.Png)
                    Dim imageBytes As Byte() = ms.ToArray()
                    cmd.Parameters.AddWithValue("?", imageBytes)
                End Using
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Dispose() ' or Me.Hide() / Me.Close()
                Else
                    MessageBox.Show("Registration failed – no rows inserted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As OleDbException
                MessageBox.Show("Database error: " & ex.Message & vbCrLf &
                                   "(Error code: " & ex.ErrorCode & ")", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show("Unexpected error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            con.Close()
            FormLogin.LoadUsernamesIntoComboBox()
        End Using
    End Sub
    Private Function SqlStatement() As String
        Throw New NotImplementedException()
    End Function
    Private Sub Btn_submit_Click(sender As Object, e As EventArgs) Handles btn_submit.Click
        SaveUser()
    End Sub
End Class