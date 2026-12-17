<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminMain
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
        btnManagePilots = New Button()
        btnManageAttendants = New Button()
        btnExit = New Button()
        btnAdminFlights = New Button()
        SuspendLayout()
        ' 
        ' btnManagePilots
        ' 
        btnManagePilots.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnManagePilots.FlatAppearance.BorderColor = Color.Black
        btnManagePilots.FlatAppearance.BorderSize = 4
        btnManagePilots.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnManagePilots.FlatAppearance.MouseOverBackColor = Color.Gray
        btnManagePilots.FlatStyle = FlatStyle.Flat
        btnManagePilots.ForeColor = Color.White
        btnManagePilots.Location = New Point(50, 44)
        btnManagePilots.Margin = New Padding(5, 4, 5, 4)
        btnManagePilots.Name = "btnManagePilots"
        btnManagePilots.Size = New Size(228, 115)
        btnManagePilots.TabIndex = 0
        btnManagePilots.Text = "Manage Pilots"
        btnManagePilots.UseVisualStyleBackColor = True
        ' 
        ' btnManageAttendants
        ' 
        btnManageAttendants.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnManageAttendants.FlatAppearance.BorderColor = Color.Black
        btnManageAttendants.FlatAppearance.BorderSize = 4
        btnManageAttendants.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnManageAttendants.FlatAppearance.MouseOverBackColor = Color.Gray
        btnManageAttendants.FlatStyle = FlatStyle.Flat
        btnManageAttendants.ForeColor = Color.White
        btnManageAttendants.Location = New Point(334, 44)
        btnManageAttendants.Margin = New Padding(5, 4, 5, 4)
        btnManageAttendants.Name = "btnManageAttendants"
        btnManageAttendants.Size = New Size(215, 115)
        btnManageAttendants.TabIndex = 1
        btnManageAttendants.Text = "Manage Attendants"
        btnManageAttendants.UseVisualStyleBackColor = True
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
        btnExit.Location = New Point(334, 224)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(215, 104)
        btnExit.TabIndex = 25
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnAdminFlights
        ' 
        btnAdminFlights.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAdminFlights.FlatAppearance.BorderColor = Color.Black
        btnAdminFlights.FlatAppearance.BorderSize = 4
        btnAdminFlights.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAdminFlights.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAdminFlights.FlatStyle = FlatStyle.Flat
        btnAdminFlights.ForeColor = Color.White
        btnAdminFlights.Location = New Point(50, 224)
        btnAdminFlights.Name = "btnAdminFlights"
        btnAdminFlights.Size = New Size(228, 104)
        btnAdminFlights.TabIndex = 26
        btnAdminFlights.Text = "Create Flights"
        btnAdminFlights.UseVisualStyleBackColor = True
        ' 
        ' frmAdminMain
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(600, 363)
        Controls.Add(btnAdminFlights)
        Controls.Add(btnExit)
        Controls.Add(btnManageAttendants)
        Controls.Add(btnManagePilots)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmAdminMain"
        Text = "Administration Menu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnManagePilots As Button
    Friend WithEvents btnManageAttendants As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAdminFlights As Button
End Class
