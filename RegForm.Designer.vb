<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.date_time = New System.Windows.Forms.DateTimePicker()
        Me.cmbobox_role = New System.Windows.Forms.ComboBox()
        Me.btn_submit = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_exit = New System.Windows.Forms.Button()
        Me.txtsurname = New System.Windows.Forms.TextBox()
        Me.txt_email = New System.Windows.Forms.TextBox()
        Me.txt_password = New System.Windows.Forms.TextBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btn_addpic = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.chckbox_status = New System.Windows.Forms.CheckBox()
        Me.chckbox_pass = New System.Windows.Forms.CheckBox()
        Me.picturebox_user = New System.Windows.Forms.PictureBox()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        CType(Me.picturebox_user, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'date_time
        '
        Me.date_time.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.date_time.Location = New System.Drawing.Point(87, 611)
        Me.date_time.Name = "date_time"
        Me.date_time.Size = New System.Drawing.Size(323, 38)
        Me.date_time.TabIndex = 1
        Me.date_time.Value = New Date(2026, 2, 16, 23, 53, 52, 0)
        '
        'cmbobox_role
        '
        Me.cmbobox_role.BackColor = System.Drawing.SystemColors.MenuBar
        Me.cmbobox_role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbobox_role.FormattingEnabled = True
        Me.cmbobox_role.Items.AddRange(New Object() {"ADMIN", "STAFF", "USER"})
        Me.cmbobox_role.Location = New System.Drawing.Point(477, 610)
        Me.cmbobox_role.Name = "cmbobox_role"
        Me.cmbobox_role.Size = New System.Drawing.Size(323, 39)
        Me.cmbobox_role.TabIndex = 2
        '
        'btn_submit
        '
        Me.btn_submit.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btn_submit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.900001!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_submit.ForeColor = System.Drawing.Color.AliceBlue
        Me.btn_submit.Location = New System.Drawing.Point(87, 790)
        Me.btn_submit.Name = "btn_submit"
        Me.btn_submit.Size = New System.Drawing.Size(713, 86)
        Me.btn_submit.TabIndex = 3
        Me.btn_submit.Text = "Submit"
        Me.btn_submit.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label1.Location = New System.Drawing.Point(249, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(369, 46)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Create an Account"
        '
        'btn_exit
        '
        Me.btn_exit.ForeColor = System.Drawing.Color.Red
        Me.btn_exit.Location = New System.Drawing.Point(794, 19)
        Me.btn_exit.Name = "btn_exit"
        Me.btn_exit.Size = New System.Drawing.Size(76, 66)
        Me.btn_exit.TabIndex = 3
        Me.btn_exit.Text = "x"
        Me.btn_exit.UseVisualStyleBackColor = True
        '
        'txtsurname
        '
        Me.txtsurname.BackColor = System.Drawing.SystemColors.MenuBar
        Me.txtsurname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsurname.Location = New System.Drawing.Point(87, 477)
        Me.txtsurname.Multiline = True
        Me.txtsurname.Name = "txtsurname"
        Me.txtsurname.Size = New System.Drawing.Size(323, 54)
        Me.txtsurname.TabIndex = 6
        '
        'txt_email
        '
        Me.txt_email.BackColor = System.Drawing.SystemColors.MenuBar
        Me.txt_email.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_email.Location = New System.Drawing.Point(477, 477)
        Me.txt_email.Multiline = True
        Me.txt_email.Name = "txt_email"
        Me.txt_email.Size = New System.Drawing.Size(323, 54)
        Me.txt_email.TabIndex = 6
        '
        'txt_password
        '
        Me.txt_password.BackColor = System.Drawing.SystemColors.MenuBar
        Me.txt_password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_password.Location = New System.Drawing.Point(477, 358)
        Me.txt_password.Multiline = True
        Me.txt_password.Name = "txt_password"
        Me.txt_password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_password.Size = New System.Drawing.Size(323, 54)
        Me.txt_password.TabIndex = 6
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btn_back.ForeColor = System.Drawing.SystemColors.Info
        Me.btn_back.Location = New System.Drawing.Point(12, 19)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(116, 66)
        Me.btn_back.TabIndex = 3
        Me.btn_back.Text = "<"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(85, 446)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(129, 32)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Surname"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(85, 573)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(177, 32)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Date Of Birth"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(85, 327)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(144, 32)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Username"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(471, 446)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 32)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Email"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(471, 327)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(138, 32)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Password"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(471, 573)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(73, 32)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Role"
        '
        'btn_addpic
        '
        Me.btn_addpic.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btn_addpic.ForeColor = System.Drawing.SystemColors.Info
        Me.btn_addpic.Location = New System.Drawing.Point(302, 259)
        Me.btn_addpic.Name = "btn_addpic"
        Me.btn_addpic.Size = New System.Drawing.Size(57, 48)
        Me.btn_addpic.TabIndex = 3
        Me.btn_addpic.Text = "+"
        Me.btn_addpic.UseVisualStyleBackColor = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(85, 700)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(95, 32)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "Status"
        '
        'chckbox_status
        '
        Me.chckbox_status.AutoSize = True
        Me.chckbox_status.Location = New System.Drawing.Point(199, 698)
        Me.chckbox_status.Name = "chckbox_status"
        Me.chckbox_status.Size = New System.Drawing.Size(130, 36)
        Me.chckbox_status.TabIndex = 13
        Me.chckbox_status.Text = "Active"
        Me.chckbox_status.UseVisualStyleBackColor = True
        '
        'chckbox_pass
        '
        Me.chckbox_pass.AutoSize = True
        Me.chckbox_pass.Location = New System.Drawing.Point(752, 368)
        Me.chckbox_pass.Name = "chckbox_pass"
        Me.chckbox_pass.Size = New System.Drawing.Size(34, 33)
        Me.chckbox_pass.TabIndex = 14
        Me.chckbox_pass.UseVisualStyleBackColor = True
        '
        'picturebox_user
        '
        Me.picturebox_user.Image = Global.RegForm.My.Resources.Resources.user__1_
        Me.picturebox_user.InitialImage = Nothing
        Me.picturebox_user.Location = New System.Drawing.Point(156, 130)
        Me.picturebox_user.Name = "picturebox_user"
        Me.picturebox_user.Size = New System.Drawing.Size(182, 163)
        Me.picturebox_user.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.picturebox_user.TabIndex = 4
        Me.picturebox_user.TabStop = False
        Me.picturebox_user.WaitOnLoad = True
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.SystemColors.MenuBar
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Location = New System.Drawing.Point(87, 358)
        Me.txtUsername.Multiline = True
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(323, 54)
        Me.txtUsername.TabIndex = 6
        '
        'RegForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(16.0!, 31.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(882, 964)
        Me.Controls.Add(Me.chckbox_pass)
        Me.Controls.Add(Me.chckbox_status)
        Me.Controls.Add(Me.btn_addpic)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_password)
        Me.Controls.Add(Me.txt_email)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.txtsurname)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.picturebox_user)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.btn_exit)
        Me.Controls.Add(Me.btn_submit)
        Me.Controls.Add(Me.cmbobox_role)
        Me.Controls.Add(Me.date_time)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "RegForm"
        Me.Text = "RegForm"
        CType(Me.picturebox_user, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents date_time As DateTimePicker
    Friend WithEvents cmbobox_role As ComboBox
    Friend WithEvents btn_submit As Button
    Friend WithEvents picturebox_user As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_exit As Button
    Friend WithEvents txtsurname As TextBox
    Friend WithEvents txt_email As TextBox
    Friend WithEvents txt_password As TextBox
    Friend WithEvents btn_back As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents btn_addpic As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents chckbox_status As CheckBox
    Friend WithEvents chckbox_pass As CheckBox
    Friend WithEvents txtUsername As TextBox
End Class
