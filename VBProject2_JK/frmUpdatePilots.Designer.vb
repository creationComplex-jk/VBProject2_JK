<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpdatePilots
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
        SuspendLayout()
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(345, 104)
        btnSubmit.Margin = New Padding(2)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(75, 49)
        btnSubmit.TabIndex = 54
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' cboPilotRole
        ' 
        cboPilotRole.FormattingEnabled = True
        cboPilotRole.Location = New Point(178, 247)
        cboPilotRole.Margin = New Padding(2)
        cboPilotRole.Name = "cboPilotRole"
        cboPilotRole.Size = New Size(112, 28)
        cboPilotRole.TabIndex = 53
        ' 
        ' txtTerminationDate
        ' 
        txtTerminationDate.Location = New Point(178, 179)
        txtTerminationDate.Margin = New Padding(2)
        txtTerminationDate.Name = "txtTerminationDate"
        txtTerminationDate.Size = New Size(112, 27)
        txtTerminationDate.TabIndex = 51
        ' 
        ' txtLicenseDate
        ' 
        txtLicenseDate.Location = New Point(178, 213)
        txtLicenseDate.Margin = New Padding(2)
        txtLicenseDate.Name = "txtLicenseDate"
        txtLicenseDate.Size = New Size(112, 27)
        txtLicenseDate.TabIndex = 50
        ' 
        ' txtHireDate
        ' 
        txtHireDate.Location = New Point(178, 145)
        txtHireDate.Margin = New Padding(2)
        txtHireDate.Name = "txtHireDate"
        txtHireDate.Size = New Size(112, 27)
        txtHireDate.TabIndex = 49
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Location = New Point(178, 110)
        txtEmployeeID.Margin = New Padding(2)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(112, 27)
        txtEmployeeID.TabIndex = 48
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(178, 75)
        txtLastName.Margin = New Padding(2)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(112, 27)
        txtLastName.TabIndex = 47
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(178, 42)
        txtFirstName.Margin = New Padding(2)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(112, 27)
        txtFirstName.TabIndex = 46
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(34, 247)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(76, 20)
        Label7.TabIndex = 44
        Label7.Text = "Pilot Role:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(34, 213)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 20)
        Label6.TabIndex = 43
        Label6.Text = "License Date:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(34, 180)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(127, 20)
        Label5.TabIndex = 42
        Label5.Text = "Termination Date:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(34, 145)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(76, 20)
        Label4.TabIndex = 41
        Label4.Text = "Hire Date:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(34, 110)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(97, 20)
        Label3.TabIndex = 40
        Label3.Text = "Employee ID:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(34, 75)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 20)
        Label2.TabIndex = 39
        Label2.Text = "Last Name:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(35, 42)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(83, 20)
        Label1.TabIndex = 38
        Label1.Text = "First Name:"
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(345, 191)
        btnExit.Margin = New Padding(2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 49)
        btnExit.TabIndex = 37
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmUpdatePilots
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(453, 322)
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
        Name = "frmUpdatePilots"
        Text = "frmUpdatePilots"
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
End Class
