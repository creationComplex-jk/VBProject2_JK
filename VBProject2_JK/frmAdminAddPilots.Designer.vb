<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminAddPilots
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
        txtDateOfLicense = New TextBox()
        txtDateOfTermination = New TextBox()
        txtLastName = New TextBox()
        txtDateOfHire = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        NumericUpDown1 = New NumericUpDown()
        txtEmployeeID = New TextBox()
        btnExit = New Button()
        txtPassword = New TextBox()
        txtID = New TextBox()
        Label8 = New Label()
        Label9 = New Label()
        cboPilotRoles = New ComboBox()
        Label7 = New Label()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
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
        btnSubmit.Location = New Point(59, 100)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 209)
        btnSubmit.TabIndex = 0
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(506, 100)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(182, 38)
        txtFirstName.TabIndex = 2
        ' 
        ' txtDateOfLicense
        ' 
        txtDateOfLicense.Location = New Point(508, 357)
        txtDateOfLicense.Name = "txtDateOfLicense"
        txtDateOfLicense.Size = New Size(182, 38)
        txtDateOfLicense.TabIndex = 3
        ' 
        ' txtDateOfTermination
        ' 
        txtDateOfTermination.Location = New Point(508, 300)
        txtDateOfTermination.Name = "txtDateOfTermination"
        txtDateOfTermination.Size = New Size(182, 38)
        txtDateOfTermination.TabIndex = 4
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(506, 152)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(182, 38)
        txtLastName.TabIndex = 5
        ' 
        ' txtDateOfHire
        ' 
        txtDateOfHire.Location = New Point(508, 246)
        txtDateOfHire.Name = "txtDateOfHire"
        txtDateOfHire.Size = New Size(182, 38)
        txtDateOfHire.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(266, 100)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 8
        Label1.Text = "First Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(264, 152)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 9
        Label2.Text = "Last Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(264, 197)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 30)
        Label3.TabIndex = 10
        Label3.Text = "Employee ID:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(266, 246)
        Label4.Name = "Label4"
        Label4.Size = New Size(151, 30)
        Label4.TabIndex = 11
        Label4.Text = "Date of Hire:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(266, 300)
        Label5.Name = "Label5"
        Label5.Size = New Size(229, 30)
        Label5.TabIndex = 12
        Label5.Text = "Date of Termination:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(266, 357)
        Label6.Name = "Label6"
        Label6.Size = New Size(182, 30)
        Label6.TabIndex = 13
        Label6.Text = "Date of License:"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(0, 0)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(120, 27)
        NumericUpDown1.TabIndex = 0
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Location = New Point(506, 197)
        txtEmployeeID.Margin = New Padding(5, 4, 5, 4)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(182, 38)
        txtEmployeeID.TabIndex = 15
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
        btnExit.Location = New Point(59, 343)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 210)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(508, 462)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(180, 38)
        txtPassword.TabIndex = 78
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(508, 411)
        txtID.Name = "txtID"
        txtID.Size = New Size(180, 38)
        txtID.TabIndex = 77
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(268, 462)
        Label8.Name = "Label8"
        Label8.Size = New Size(114, 30)
        Label8.TabIndex = 76
        Label8.Text = "Password:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(266, 411)
        Label9.Name = "Label9"
        Label9.Size = New Size(109, 30)
        Label9.TabIndex = 75
        Label9.Text = "Login ID:"
        ' 
        ' cboPilotRoles
        ' 
        cboPilotRoles.FormattingEnabled = True
        cboPilotRoles.Location = New Point(506, 515)
        cboPilotRoles.Name = "cboPilotRoles"
        cboPilotRoles.Size = New Size(180, 38)
        cboPilotRoles.TabIndex = 1
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(264, 515)
        Label7.Name = "Label7"
        Label7.Size = New Size(116, 30)
        Label7.TabIndex = 14
        Label7.Text = "Pilot Role:"
        ' 
        ' frmAdminAddPilots
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(793, 667)
        Controls.Add(txtPassword)
        Controls.Add(txtID)
        Controls.Add(Label8)
        Controls.Add(Label9)
        Controls.Add(btnExit)
        Controls.Add(txtEmployeeID)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtDateOfHire)
        Controls.Add(txtLastName)
        Controls.Add(txtDateOfTermination)
        Controls.Add(txtDateOfLicense)
        Controls.Add(txtFirstName)
        Controls.Add(cboPilotRoles)
        Controls.Add(btnSubmit)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 6, 5, 6)
        Name = "frmAdminAddPilots"
        Text = "Pilot Creation"
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtDateOfLicense As TextBox
    Friend WithEvents txtDateOfTermination As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtDateOfHire As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents btnExit As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents cboPilotRoles As ComboBox
    Friend WithEvents Label7 As Label
End Class
