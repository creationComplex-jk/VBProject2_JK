<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCustomerUpdate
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
        btnExit = New Button()
        btnSubmit = New Button()
        cboStates = New ComboBox()
        txtEmail = New TextBox()
        txtPhoneNumber = New TextBox()
        txtZip = New TextBox()
        txtCity = New TextBox()
        txtAddress = New TextBox()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txtPassword = New TextBox()
        txtID = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        SuspendLayout()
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
        btnExit.Location = New Point(554, 332)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 74)
        btnExit.TabIndex = 19
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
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
        btnSubmit.Location = New Point(554, 162)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 74)
        btnSubmit.TabIndex = 36
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' cboStates
        ' 
        cboStates.FormattingEnabled = True
        cboStates.Location = New Point(283, 276)
        cboStates.Name = "cboStates"
        cboStates.Size = New Size(180, 38)
        cboStates.TabIndex = 35
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(283, 426)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(180, 38)
        txtEmail.TabIndex = 34
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.Location = New Point(283, 376)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(180, 38)
        txtPhoneNumber.TabIndex = 33
        ' 
        ' txtZip
        ' 
        txtZip.Location = New Point(283, 326)
        txtZip.Name = "txtZip"
        txtZip.Size = New Size(180, 38)
        txtZip.TabIndex = 32
        ' 
        ' txtCity
        ' 
        txtCity.Location = New Point(283, 224)
        txtCity.Name = "txtCity"
        txtCity.Size = New Size(180, 38)
        txtCity.TabIndex = 31
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(283, 171)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(180, 38)
        txtAddress.TabIndex = 30
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(283, 118)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(180, 38)
        txtLastName.TabIndex = 29
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(283, 69)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(180, 38)
        txtFirstName.TabIndex = 28
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(49, 426)
        Label8.Name = "Label8"
        Label8.Size = New Size(167, 30)
        Label8.TabIndex = 27
        Label8.Text = "Email Address:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(49, 376)
        Label7.Name = "Label7"
        Label7.Size = New Size(167, 30)
        Label7.TabIndex = 26
        Label7.Text = "Phone Number:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(49, 326)
        Label6.Name = "Label6"
        Label6.Size = New Size(53, 30)
        Label6.TabIndex = 25
        Label6.Text = "Zip:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(49, 276)
        Label5.Name = "Label5"
        Label5.Size = New Size(78, 30)
        Label5.TabIndex = 24
        Label5.Text = "State:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(49, 224)
        Label4.Name = "Label4"
        Label4.Size = New Size(60, 30)
        Label4.TabIndex = 23
        Label4.Text = "City:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(49, 171)
        Label3.Name = "Label3"
        Label3.Size = New Size(106, 30)
        Label3.TabIndex = 22
        Label3.Text = "Address:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(49, 118)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 21
        Label2.Text = "Last Name:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(50, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 20
        Label1.Text = "First Name:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(283, 530)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(180, 38)
        txtPassword.TabIndex = 78
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(283, 479)
        txtID.Name = "txtID"
        txtID.Size = New Size(180, 38)
        txtID.TabIndex = 77
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(49, 530)
        Label9.Name = "Label9"
        Label9.Size = New Size(114, 30)
        Label9.TabIndex = 76
        Label9.Text = "Password:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(50, 479)
        Label10.Name = "Label10"
        Label10.Size = New Size(109, 30)
        Label10.TabIndex = 75
        Label10.Text = "Login ID:"
        ' 
        ' frmCustomerUpdate
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(741, 630)
        Controls.Add(txtPassword)
        Controls.Add(txtID)
        Controls.Add(Label9)
        Controls.Add(Label10)
        Controls.Add(btnSubmit)
        Controls.Add(cboStates)
        Controls.Add(txtEmail)
        Controls.Add(txtPhoneNumber)
        Controls.Add(txtZip)
        Controls.Add(txtCity)
        Controls.Add(txtAddress)
        Controls.Add(txtLastName)
        Controls.Add(txtFirstName)
        Controls.Add(Label8)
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
        Margin = New Padding(5, 6, 5, 6)
        Name = "frmCustomerUpdate"
        Text = "Update Profile"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents btnSubmit As Button
    Friend WithEvents cboStates As ComboBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtZip As TextBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
End Class
