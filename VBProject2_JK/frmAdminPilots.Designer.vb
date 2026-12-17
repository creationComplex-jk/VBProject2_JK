<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminPilots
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
        btnAddPilotFlights = New Button()
        btnAddPilots = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnAddPilotFlights
        ' 
        btnAddPilotFlights.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddPilotFlights.FlatAppearance.BorderColor = Color.Black
        btnAddPilotFlights.FlatAppearance.BorderSize = 4
        btnAddPilotFlights.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddPilotFlights.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAddPilotFlights.FlatStyle = FlatStyle.Flat
        btnAddPilotFlights.ForeColor = Color.White
        btnAddPilotFlights.Location = New Point(20, 176)
        btnAddPilotFlights.Margin = New Padding(5, 4, 5, 4)
        btnAddPilotFlights.Name = "btnAddPilotFlights"
        btnAddPilotFlights.Size = New Size(228, 122)
        btnAddPilotFlights.TabIndex = 3
        btnAddPilotFlights.Text = "Add Pilots to Flights"
        btnAddPilotFlights.UseVisualStyleBackColor = True
        ' 
        ' btnAddPilots
        ' 
        btnAddPilots.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddPilots.FlatAppearance.BorderColor = Color.Black
        btnAddPilots.FlatAppearance.BorderSize = 4
        btnAddPilots.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddPilots.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAddPilots.FlatStyle = FlatStyle.Flat
        btnAddPilots.ForeColor = Color.White
        btnAddPilots.Location = New Point(20, 18)
        btnAddPilots.Margin = New Padding(5, 4, 5, 4)
        btnAddPilots.Name = "btnAddPilots"
        btnAddPilots.Size = New Size(228, 127)
        btnAddPilots.TabIndex = 2
        btnAddPilots.Text = "Add Pilots"
        btnAddPilots.UseVisualStyleBackColor = True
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
        btnExit.Location = New Point(20, 329)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(228, 118)
        btnExit.TabIndex = 25
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmAdminPilots
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(275, 482)
        Controls.Add(btnExit)
        Controls.Add(btnAddPilotFlights)
        Controls.Add(btnAddPilots)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmAdminPilots"
        Text = "Manage Pilots"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnAddPilotFlights As Button
    Friend WithEvents btnAddPilots As Button
    Friend WithEvents btnExit As Button
End Class
