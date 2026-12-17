<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminAddAttendants
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnSubmit = New Button()
        txtFirstName = New TextBox()
        txtDateOfTermination = New TextBox()
        txtLastName = New TextBox()
        txtEmployeeID = New TextBox()
        txtDateOfHire = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        btnExit = New Button()
        txtPassword = New TextBox()
        txtID = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        SuspendLayout()
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnSubmit.FlatAppearance.BorderColor = Color.Black
        btnSubmit.FlatAppearance.BorderSize = 4
        btnSubmit.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnSubmit.FlatAppearance.MouseOverBackColor = Color.Gray
        btnSubmit.FlatStyle = FlatStyle.Flat
        btnSubmit.ForeColor = Color.White
        btnSubmit.Location = New Point(54, 23)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 198)
        btnSubmit.TabIndex = 0
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(478, 92)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(175, 38)
        txtFirstName.TabIndex = 2
        ' 
        ' txtDateOfTermination
        ' 
        txtDateOfTermination.Location = New Point(478, 321)
        txtDateOfTermination.Name = "txtDateOfTermination"
        txtDateOfTermination.Size = New Size(175, 38)
        txtDateOfTermination.TabIndex = 4
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(478, 151)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(175, 38)
        txtLastName.TabIndex = 5
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Location = New Point(478, 211)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(175, 38)
        txtEmployeeID.TabIndex = 6
        ' 
        ' txtDateOfHire
        ' 
        txtDateOfHire.Location = New Point(478, 264)
        txtDateOfHire.Name = "txtDateOfHire"
        txtDateOfHire.Size = New Size(175, 38)
        txtDateOfHire.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(245, 92)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 8
        Label1.Text = "First Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(245, 151)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 9
        Label2.Text = "Last Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(245, 211)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 30)
        Label3.TabIndex = 10
        Label3.Text = "Employee ID:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(245, 264)
        Label4.Name = "Label4"
        Label4.Size = New Size(151, 30)
        Label4.TabIndex = 11
        Label4.Text = "Date of Hire:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(245, 321)
        Label5.Name = "Label5"
        Label5.Size = New Size(229, 30)
        Label5.TabIndex = 12
        Label5.Text = "Date of Termination:"
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnExit.FlatAppearance.BorderColor = Color.Black
        btnExit.FlatAppearance.BorderSize = 4
        btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnExit.FlatAppearance.MouseOverBackColor = Color.Gray
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.ForeColor = Color.White
        btnExit.Location = New Point(54, 264)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 236)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(478, 424)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(175, 38)
        txtPassword.TabIndex = 78
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(478, 373)
        txtID.Name = "txtID"
        txtID.Size = New Size(175, 38)
        txtID.TabIndex = 77
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(245, 424)
        Label7.Name = "Label7"
        Label7.Size = New Size(114, 30)
        Label7.TabIndex = 76
        Label7.Text = "Password:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(245, 373)
        Label6.Name = "Label6"
        Label6.Size = New Size(109, 30)
        Label6.TabIndex = 75
        Label6.Text = "Login ID:"
        ' 
        ' frmAdminAddAttendants
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(724, 518)
        Controls.Add(txtPassword)
        Controls.Add(txtID)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(btnExit)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtDateOfHire)
        Controls.Add(txtEmployeeID)
        Controls.Add(txtLastName)
        Controls.Add(txtDateOfTermination)
        Controls.Add(txtFirstName)
        Controls.Add(btnSubmit)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 6, 5, 6)
        Name = "frmAdminAddAttendants"
        Text = "Attendant Creation"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtDateOfTermination As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents txtDateOfHire As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
End Class
