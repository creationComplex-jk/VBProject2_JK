<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantMain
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
        btnUpdateAttendants = New Button()
        btnShowAttendantFlights = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnUpdateAttendants
        ' 
        btnUpdateAttendants.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnUpdateAttendants.FlatAppearance.BorderColor = Color.Black
        btnUpdateAttendants.FlatAppearance.BorderSize = 4
        btnUpdateAttendants.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnUpdateAttendants.FlatAppearance.MouseOverBackColor = Color.Gray
        btnUpdateAttendants.FlatStyle = FlatStyle.Flat
        btnUpdateAttendants.ForeColor = Color.White
        btnUpdateAttendants.Location = New Point(28, 34)
        btnUpdateAttendants.Margin = New Padding(5, 4, 5, 4)
        btnUpdateAttendants.Name = "btnUpdateAttendants"
        btnUpdateAttendants.Size = New Size(200, 127)
        btnUpdateAttendants.TabIndex = 0
        btnUpdateAttendants.Text = "Update Attendant Profile"
        btnUpdateAttendants.UseVisualStyleBackColor = True
        ' 
        ' btnShowAttendantFlights
        ' 
        btnShowAttendantFlights.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnShowAttendantFlights.FlatAppearance.BorderColor = Color.Black
        btnShowAttendantFlights.FlatAppearance.BorderSize = 4
        btnShowAttendantFlights.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnShowAttendantFlights.FlatAppearance.MouseOverBackColor = Color.Gray
        btnShowAttendantFlights.FlatStyle = FlatStyle.Flat
        btnShowAttendantFlights.ForeColor = Color.White
        btnShowAttendantFlights.Location = New Point(28, 195)
        btnShowAttendantFlights.Margin = New Padding(5, 4, 5, 4)
        btnShowAttendantFlights.Name = "btnShowAttendantFlights"
        btnShowAttendantFlights.Size = New Size(200, 116)
        btnShowAttendantFlights.TabIndex = 1
        btnShowAttendantFlights.Text = "Show Flights"
        btnShowAttendantFlights.UseVisualStyleBackColor = True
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
        btnExit.Location = New Point(28, 347)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(200, 122)
        btnExit.TabIndex = 25
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmAttendantMain
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(257, 502)
        Controls.Add(btnExit)
        Controls.Add(btnShowAttendantFlights)
        Controls.Add(btnUpdateAttendants)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmAttendantMain"
        Text = "Attendant Menu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdateAttendants As Button
    Friend WithEvents btnShowAttendantFlights As Button
    Friend WithEvents btnExit As Button
End Class
