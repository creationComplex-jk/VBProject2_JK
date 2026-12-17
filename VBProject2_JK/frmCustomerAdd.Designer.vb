<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCustomerAdd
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        txtFirstName = New TextBox()
        txtLastName = New TextBox()
        txtAddress = New TextBox()
        txtCity = New TextBox()
        txtZip = New TextBox()
        txtPhoneNumber = New TextBox()
        txtEmail = New TextBox()
        cboStates = New ComboBox()
        btnSubmit = New Button()
        btnExit = New Button()
        txtPassword = New TextBox()
        txtID = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(55, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 0
        Label1.Text = "First Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(52, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 1
        Label2.Text = "Last Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(52, 141)
        Label3.Name = "Label3"
        Label3.Size = New Size(106, 30)
        Label3.TabIndex = 2
        Label3.Text = "Address:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(52, 194)
        Label4.Name = "Label4"
        Label4.Size = New Size(60, 30)
        Label4.TabIndex = 3
        Label4.Text = "City:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(52, 246)
        Label5.Name = "Label5"
        Label5.Size = New Size(78, 30)
        Label5.TabIndex = 4
        Label5.Text = "State:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(52, 296)
        Label6.Name = "Label6"
        Label6.Size = New Size(53, 30)
        Label6.TabIndex = 5
        Label6.Text = "Zip:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(52, 346)
        Label7.Name = "Label7"
        Label7.Size = New Size(167, 30)
        Label7.TabIndex = 6
        Label7.Text = "Phone Number:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(52, 396)
        Label8.Name = "Label8"
        Label8.Size = New Size(167, 30)
        Label8.TabIndex = 7
        Label8.Text = "Email Address:"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(288, 39)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(180, 38)
        txtFirstName.TabIndex = 8
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(288, 88)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(180, 38)
        txtLastName.TabIndex = 9
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(288, 141)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(180, 38)
        txtAddress.TabIndex = 10
        ' 
        ' txtCity
        ' 
        txtCity.Location = New Point(288, 194)
        txtCity.Name = "txtCity"
        txtCity.Size = New Size(180, 38)
        txtCity.TabIndex = 11
        ' 
        ' txtZip
        ' 
        txtZip.Location = New Point(288, 296)
        txtZip.Name = "txtZip"
        txtZip.Size = New Size(180, 38)
        txtZip.TabIndex = 13
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.Location = New Point(288, 346)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(180, 38)
        txtPhoneNumber.TabIndex = 14
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(288, 396)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(180, 38)
        txtEmail.TabIndex = 15
        ' 
        ' cboStates
        ' 
        cboStates.FormattingEnabled = True
        cboStates.Location = New Point(288, 246)
        cboStates.Name = "cboStates"
        cboStates.Size = New Size(180, 38)
        cboStates.TabIndex = 16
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
        btnSubmit.Location = New Point(117, 567)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 74)
        btnSubmit.TabIndex = 17
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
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
        btnExit.Location = New Point(288, 567)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 74)
        btnExit.TabIndex = 18
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(289, 503)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(180, 38)
        txtPassword.TabIndex = 78
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(289, 452)
        txtID.Name = "txtID"
        txtID.Size = New Size(180, 38)
        txtID.TabIndex = 77
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(55, 503)
        Label9.Name = "Label9"
        Label9.Size = New Size(114, 30)
        Label9.TabIndex = 76
        Label9.Text = "Password:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(56, 452)
        Label10.Name = "Label10"
        Label10.Size = New Size(109, 30)
        Label10.TabIndex = 75
        Label10.Text = "Login ID:"
        ' 
        ' frmCustomerAdd
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(562, 690)
        Controls.Add(txtPassword)
        Controls.Add(txtID)
        Controls.Add(Label9)
        Controls.Add(Label10)
        Controls.Add(btnExit)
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
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 6, 5, 6)
        Name = "frmCustomerAdd"
        Text = "New Customer"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents txtZip As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents cboStates As ComboBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
End Class
