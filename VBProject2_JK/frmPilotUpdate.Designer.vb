<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPilotUpdate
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
        btnSubmit = New Button()
        cboPilotRole = New ComboBox()
        txtTerminationDate = New TextBox()
        txtLicenseDate = New TextBox()
        txtHireDate = New TextBox()
        txtEmployeeID = New TextBox()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnExit = New Button()
        txtPassword = New TextBox()
        txtID = New TextBox()
        Label8 = New Label()
        Label9 = New Label()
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
        btnSubmit.Location = New Point(561, 156)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 74)
        btnSubmit.TabIndex = 54
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' cboPilotRole
        ' 
        cboPilotRole.FormattingEnabled = True
        cboPilotRole.Location = New Point(289, 370)
        cboPilotRole.Name = "cboPilotRole"
        cboPilotRole.Size = New Size(180, 38)
        cboPilotRole.TabIndex = 53
        ' 
        ' txtTerminationDate
        ' 
        txtTerminationDate.Location = New Point(289, 268)
        txtTerminationDate.Name = "txtTerminationDate"
        txtTerminationDate.Size = New Size(180, 38)
        txtTerminationDate.TabIndex = 51
        ' 
        ' txtLicenseDate
        ' 
        txtLicenseDate.Location = New Point(289, 320)
        txtLicenseDate.Name = "txtLicenseDate"
        txtLicenseDate.Size = New Size(180, 38)
        txtLicenseDate.TabIndex = 50
        ' 
        ' txtHireDate
        ' 
        txtHireDate.Location = New Point(289, 218)
        txtHireDate.Name = "txtHireDate"
        txtHireDate.Size = New Size(180, 38)
        txtHireDate.TabIndex = 49
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Location = New Point(289, 165)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(180, 38)
        txtEmployeeID.TabIndex = 48
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(289, 112)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(180, 38)
        txtLastName.TabIndex = 47
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(289, 63)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(180, 38)
        txtFirstName.TabIndex = 46
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(55, 370)
        Label7.Name = "Label7"
        Label7.Size = New Size(116, 30)
        Label7.TabIndex = 44
        Label7.Text = "Pilot Role:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(55, 320)
        Label6.Name = "Label6"
        Label6.Size = New Size(152, 30)
        Label6.TabIndex = 43
        Label6.Text = "License Date:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(55, 270)
        Label5.Name = "Label5"
        Label5.Size = New Size(199, 30)
        Label5.TabIndex = 42
        Label5.Text = "Termination Date:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(55, 218)
        Label4.Name = "Label4"
        Label4.Size = New Size(121, 30)
        Label4.TabIndex = 41
        Label4.Text = "Hire Date:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(55, 165)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 30)
        Label3.TabIndex = 40
        Label3.Text = "Employee ID:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(55, 112)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 39
        Label2.Text = "Last Name:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(57, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 38
        Label1.Text = "First Name:"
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
        btnExit.Location = New Point(561, 286)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 74)
        btnExit.TabIndex = 37
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(288, 474)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(180, 38)
        txtPassword.TabIndex = 78
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(288, 423)
        txtID.Name = "txtID"
        txtID.Size = New Size(180, 38)
        txtID.TabIndex = 77
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(54, 474)
        Label8.Name = "Label8"
        Label8.Size = New Size(114, 30)
        Label8.TabIndex = 76
        Label8.Text = "Password:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(55, 423)
        Label9.Name = "Label9"
        Label9.Size = New Size(109, 30)
        Label9.TabIndex = 75
        Label9.Text = "Login ID:"
        ' 
        ' frmPilotUpdate
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(736, 581)
        Controls.Add(txtPassword)
        Controls.Add(txtID)
        Controls.Add(Label8)
        Controls.Add(Label9)
        Controls.Add(btnSubmit)
        Controls.Add(cboPilotRole)
        Controls.Add(txtTerminationDate)
        Controls.Add(txtLicenseDate)
        Controls.Add(txtHireDate)
        Controls.Add(txtEmployeeID)
        Controls.Add(txtLastName)
        Controls.Add(txtFirstName)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmPilotUpdate"
        Text = "Update Profile"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents cboPilotRole As ComboBox
    Friend WithEvents txtTerminationDate As TextBox
    Friend WithEvents txtLicenseDate As TextBox
    Friend WithEvents txtHireDate As TextBox
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
End Class
