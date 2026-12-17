<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminAttendants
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
        btnAddAttendantFlights = New Button()
        btnAddAttendants = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnAddAttendantFlights
        ' 
        btnAddAttendantFlights.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddAttendantFlights.FlatAppearance.BorderColor = Color.Black
        btnAddAttendantFlights.FlatAppearance.BorderSize = 4
        btnAddAttendantFlights.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddAttendantFlights.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAddAttendantFlights.FlatStyle = FlatStyle.Flat
        btnAddAttendantFlights.ForeColor = Color.White
        btnAddAttendantFlights.Location = New Point(20, 182)
        btnAddAttendantFlights.Margin = New Padding(5, 4, 5, 4)
        btnAddAttendantFlights.Name = "btnAddAttendantFlights"
        btnAddAttendantFlights.Size = New Size(228, 128)
        btnAddAttendantFlights.TabIndex = 3
        btnAddAttendantFlights.Text = "Add Attendants to Flights"
        btnAddAttendantFlights.UseVisualStyleBackColor = True
        ' 
        ' btnAddAttendants
        ' 
        btnAddAttendants.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddAttendants.FlatAppearance.BorderColor = Color.Black
        btnAddAttendants.FlatAppearance.BorderSize = 4
        btnAddAttendants.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddAttendants.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAddAttendants.FlatStyle = FlatStyle.Flat
        btnAddAttendants.ForeColor = Color.White
        btnAddAttendants.Location = New Point(20, 18)
        btnAddAttendants.Margin = New Padding(5, 4, 5, 4)
        btnAddAttendants.Name = "btnAddAttendants"
        btnAddAttendants.Size = New Size(228, 130)
        btnAddAttendants.TabIndex = 2
        btnAddAttendants.Text = "Add Attendants"
        btnAddAttendants.UseVisualStyleBackColor = True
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
        btnExit.Location = New Point(20, 350)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(228, 115)
        btnExit.TabIndex = 25
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmAdminAttendants
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(280, 489)
        Controls.Add(btnExit)
        Controls.Add(btnAddAttendantFlights)
        Controls.Add(btnAddAttendants)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmAdminAttendants"
        Text = "Manage Attendants"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnAddAttendantFlights As Button
    Friend WithEvents btnAddAttendants As Button
    Friend WithEvents btnExit As Button
End Class
