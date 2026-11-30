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
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(34, 26)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(83, 20)
        Label1.TabIndex = 0
        Label1.Text = "First Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(32, 59)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 20)
        Label2.TabIndex = 1
        Label2.Text = "Last Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(32, 94)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(65, 20)
        Label3.TabIndex = 2
        Label3.Text = "Address:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(32, 129)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(37, 20)
        Label4.TabIndex = 3
        Label4.Text = "City:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(32, 164)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(46, 20)
        Label5.TabIndex = 4
        Label5.Text = "State:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(32, 197)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(34, 20)
        Label6.TabIndex = 5
        Label6.Text = "Zip:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(32, 231)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(111, 20)
        Label7.TabIndex = 6
        Label7.Text = "Phone Number:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(32, 264)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(106, 20)
        Label8.TabIndex = 7
        Label8.Text = "Email Address:"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(177, 26)
        txtFirstName.Margin = New Padding(2)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(112, 27)
        txtFirstName.TabIndex = 8
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(177, 59)
        txtLastName.Margin = New Padding(2)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(112, 27)
        txtLastName.TabIndex = 9
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(177, 94)
        txtAddress.Margin = New Padding(2)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(112, 27)
        txtAddress.TabIndex = 10
        ' 
        ' txtCity
        ' 
        txtCity.Location = New Point(177, 129)
        txtCity.Margin = New Padding(2)
        txtCity.Name = "txtCity"
        txtCity.Size = New Size(112, 27)
        txtCity.TabIndex = 11
        ' 
        ' txtZip
        ' 
        txtZip.Location = New Point(177, 197)
        txtZip.Margin = New Padding(2)
        txtZip.Name = "txtZip"
        txtZip.Size = New Size(112, 27)
        txtZip.TabIndex = 13
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.Location = New Point(177, 231)
        txtPhoneNumber.Margin = New Padding(2)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(112, 27)
        txtPhoneNumber.TabIndex = 14
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(177, 264)
        txtEmail.Margin = New Padding(2)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(112, 27)
        txtEmail.TabIndex = 15
        ' 
        ' cboStates
        ' 
        cboStates.FormattingEnabled = True
        cboStates.Location = New Point(177, 164)
        cboStates.Margin = New Padding(2)
        cboStates.Name = "cboStates"
        cboStates.Size = New Size(112, 28)
        cboStates.TabIndex = 16
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(72, 325)
        btnSubmit.Margin = New Padding(2)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(75, 49)
        btnSubmit.TabIndex = 17
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(177, 325)
        btnExit.Margin = New Padding(2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 49)
        btnExit.TabIndex = 18
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmCustomerAdd
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(346, 405)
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
        Font = New Font("Segoe UI", 9F)
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmCustomerAdd"
        Text = "frmCustomerAdd"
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
End Class
