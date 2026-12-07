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
        btnExit = New Button()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(91, 198)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(240, 244)
        btnSubmit.TabIndex = 0
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' cboPilotRoles
        ' 
        cboPilotRoles.FormattingEnabled = True
        cboPilotRoles.Location = New Point(674, 500)
        cboPilotRoles.Name = "cboPilotRoles"
        cboPilotRoles.Size = New Size(121, 38)
        cboPilotRoles.TabIndex = 1
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(686, 46)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(100, 38)
        txtFirstName.TabIndex = 2
        ' 
        ' txtDateOfLicense
        ' 
        txtDateOfLicense.Location = New Point(686, 416)
        txtDateOfLicense.Name = "txtDateOfLicense"
        txtDateOfLicense.Size = New Size(100, 38)
        txtDateOfLicense.TabIndex = 3
        ' 
        ' txtDateOfTermination
        ' 
        txtDateOfTermination.Location = New Point(686, 340)
        txtDateOfTermination.Name = "txtDateOfTermination"
        txtDateOfTermination.Size = New Size(100, 38)
        txtDateOfTermination.TabIndex = 4
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(686, 124)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(100, 38)
        txtLastName.TabIndex = 5
        ' 
        ' txtDateOfHire
        ' 
        txtDateOfHire.Location = New Point(686, 272)
        txtDateOfHire.Name = "txtDateOfHire"
        txtDateOfHire.Size = New Size(100, 38)
        txtDateOfHire.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(447, 56)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 8
        Label1.Text = "First Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(447, 134)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 9
        Label2.Text = "Last Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(447, 206)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 30)
        Label3.TabIndex = 10
        Label3.Text = "Employee ID:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(444, 279)
        Label4.Name = "Label4"
        Label4.Size = New Size(151, 30)
        Label4.TabIndex = 11
        Label4.Text = "Date of Hire:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(444, 350)
        Label5.Name = "Label5"
        Label5.Size = New Size(229, 30)
        Label5.TabIndex = 12
        Label5.Text = "Date of Termination:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(447, 423)
        Label6.Name = "Label6"
        Label6.Size = New Size(182, 30)
        Label6.TabIndex = 13
        Label6.Text = "Date of License:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(447, 500)
        Label7.Name = "Label7"
        Label7.Size = New Size(116, 30)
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
        txtEmployeeID.Location = New Point(686, 201)
        txtEmployeeID.Margin = New Padding(5, 4, 5, 4)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(100, 38)
        txtEmployeeID.TabIndex = 15
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(920, 125)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 327)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmAdminAddPilots
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1086, 561)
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
        Margin = New Padding(5, 6, 5, 6)
        Name = "frmAdminAddPilots"
        Text = "Pilot Creation"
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
    Friend WithEvents btnExit As Button
End Class
