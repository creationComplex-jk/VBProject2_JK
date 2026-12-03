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
        cboPilotRoles = New ComboBox()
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
        Label7 = New Label()
        NumericUpDown1 = New NumericUpDown()
        txtEmployeeID = New TextBox()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(56, 132)
        btnSubmit.Margin = New Padding(2)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(148, 163)
        btnSubmit.TabIndex = 0
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' cboPilotRoles
        ' 
        cboPilotRoles.FormattingEnabled = True
        cboPilotRoles.Location = New Point(442, 333)
        cboPilotRoles.Margin = New Padding(2)
        cboPilotRoles.Name = "cboPilotRoles"
        cboPilotRoles.Size = New Size(76, 28)
        cboPilotRoles.TabIndex = 1
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(449, 31)
        txtFirstName.Margin = New Padding(2)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(63, 27)
        txtFirstName.TabIndex = 2
        ' 
        ' txtDateOfLicense
        ' 
        txtDateOfLicense.Location = New Point(449, 277)
        txtDateOfLicense.Margin = New Padding(2)
        txtDateOfLicense.Name = "txtDateOfLicense"
        txtDateOfLicense.Size = New Size(63, 27)
        txtDateOfLicense.TabIndex = 3
        ' 
        ' txtDateOfTermination
        ' 
        txtDateOfTermination.Location = New Point(449, 227)
        txtDateOfTermination.Margin = New Padding(2)
        txtDateOfTermination.Name = "txtDateOfTermination"
        txtDateOfTermination.Size = New Size(63, 27)
        txtDateOfTermination.TabIndex = 4
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(449, 83)
        txtLastName.Margin = New Padding(2)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(63, 27)
        txtLastName.TabIndex = 5
        ' 
        ' txtDateOfHire
        ' 
        txtDateOfHire.Location = New Point(449, 181)
        txtDateOfHire.Margin = New Padding(2)
        txtDateOfHire.Name = "txtDateOfHire"
        txtDateOfHire.Size = New Size(63, 27)
        txtDateOfHire.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(302, 37)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(83, 20)
        Label1.TabIndex = 8
        Label1.Text = "First Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(302, 89)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 20)
        Label2.TabIndex = 9
        Label2.Text = "Last Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(302, 137)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(97, 20)
        Label3.TabIndex = 10
        Label3.Text = "Employee ID:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(300, 186)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(94, 20)
        Label4.TabIndex = 11
        Label4.Text = "Date of Hire:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(300, 233)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(145, 20)
        Label5.TabIndex = 12
        Label5.Text = "Date of Termination:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(302, 282)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(114, 20)
        Label6.TabIndex = 13
        Label6.Text = "Date of License:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(302, 333)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(76, 20)
        Label7.TabIndex = 14
        Label7.Text = "Pilot Role:"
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
        txtEmployeeID.Location = New Point(449, 134)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(63, 27)
        txtEmployeeID.TabIndex = 15
        ' 
        ' frmAdminAddPilots
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(668, 374)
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
        Font = New Font("Segoe UI", 9F)
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmAdminAddPilots"
        Text = "frmAdminAddPilots"
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents cboPilotRoles As ComboBox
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
    Friend WithEvents Label7 As Label
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents txtEmployeeID As TextBox
End Class
