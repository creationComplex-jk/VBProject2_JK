<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantUpdate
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
        txtTerminationDate = New TextBox()
        txtHireDate = New TextBox()
        txtEmployeeID = New TextBox()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnExit = New Button()
        Label6 = New Label()
        Label7 = New Label()
        txtID = New TextBox()
        txtPassword = New TextBox()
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
        btnSubmit.Location = New Point(548, 60)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 74)
        btnSubmit.TabIndex = 70
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' txtTerminationDate
        ' 
        txtTerminationDate.Location = New Point(280, 243)
        txtTerminationDate.Name = "txtTerminationDate"
        txtTerminationDate.Size = New Size(180, 38)
        txtTerminationDate.TabIndex = 68
        ' 
        ' txtHireDate
        ' 
        txtHireDate.Location = New Point(280, 190)
        txtHireDate.Name = "txtHireDate"
        txtHireDate.Size = New Size(180, 38)
        txtHireDate.TabIndex = 66
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Location = New Point(280, 138)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(180, 38)
        txtEmployeeID.TabIndex = 65
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(280, 86)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(180, 38)
        txtLastName.TabIndex = 64
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(280, 36)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(180, 38)
        txtFirstName.TabIndex = 63
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(46, 243)
        Label5.Name = "Label5"
        Label5.Size = New Size(199, 30)
        Label5.TabIndex = 60
        Label5.Text = "Termination Date:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(46, 190)
        Label4.Name = "Label4"
        Label4.Size = New Size(121, 30)
        Label4.TabIndex = 59
        Label4.Text = "Hire Date:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(46, 138)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 30)
        Label3.TabIndex = 58
        Label3.Text = "Employee ID:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(46, 86)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 30)
        Label2.TabIndex = 57
        Label2.Text = "Last Name:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(47, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(135, 30)
        Label1.TabIndex = 56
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
        btnExit.Location = New Point(548, 243)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 74)
        btnExit.TabIndex = 55
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(47, 300)
        Label6.Name = "Label6"
        Label6.Size = New Size(109, 30)
        Label6.TabIndex = 71
        Label6.Text = "Login ID:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(46, 351)
        Label7.Name = "Label7"
        Label7.Size = New Size(114, 30)
        Label7.TabIndex = 72
        Label7.Text = "Password:"
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(280, 300)
        txtID.Name = "txtID"
        txtID.Size = New Size(180, 38)
        txtID.TabIndex = 73
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(280, 351)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(180, 38)
        txtPassword.TabIndex = 74
        ' 
        ' frmAttendantUpdate
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(739, 426)
        Controls.Add(txtPassword)
        Controls.Add(txtID)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(btnSubmit)
        Controls.Add(txtTerminationDate)
        Controls.Add(txtHireDate)
        Controls.Add(txtEmployeeID)
        Controls.Add(txtLastName)
        Controls.Add(txtFirstName)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmAttendantUpdate"
        Text = "Update Profile"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtTerminationDate As TextBox
    Friend WithEvents txtHireDate As TextBox
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtID As TextBox
    Friend WithEvents txtPassword As TextBox
End Class
