<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPilotMain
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
        btnUpdatePilots = New Button()
        btnShowPilotFlights = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnUpdatePilots
        ' 
        btnUpdatePilots.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnUpdatePilots.FlatAppearance.BorderColor = Color.Black
        btnUpdatePilots.FlatAppearance.BorderSize = 4
        btnUpdatePilots.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnUpdatePilots.FlatAppearance.MouseOverBackColor = Color.Gray
        btnUpdatePilots.FlatStyle = FlatStyle.Flat
        btnUpdatePilots.ForeColor = Color.White
        btnUpdatePilots.Location = New Point(44, 45)
        btnUpdatePilots.Margin = New Padding(5, 4, 5, 4)
        btnUpdatePilots.Name = "btnUpdatePilots"
        btnUpdatePilots.Size = New Size(192, 117)
        btnUpdatePilots.TabIndex = 0
        btnUpdatePilots.Text = "Update Pilot Profile"
        btnUpdatePilots.UseVisualStyleBackColor = True
        ' 
        ' btnShowPilotFlights
        ' 
        btnShowPilotFlights.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnShowPilotFlights.FlatAppearance.BorderColor = Color.Black
        btnShowPilotFlights.FlatAppearance.BorderSize = 4
        btnShowPilotFlights.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnShowPilotFlights.FlatAppearance.MouseOverBackColor = Color.Gray
        btnShowPilotFlights.FlatStyle = FlatStyle.Flat
        btnShowPilotFlights.ForeColor = Color.White
        btnShowPilotFlights.Location = New Point(44, 208)
        btnShowPilotFlights.Margin = New Padding(5, 4, 5, 4)
        btnShowPilotFlights.Name = "btnShowPilotFlights"
        btnShowPilotFlights.Size = New Size(192, 112)
        btnShowPilotFlights.TabIndex = 1
        btnShowPilotFlights.Text = "Show Flights"
        btnShowPilotFlights.UseVisualStyleBackColor = True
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
        btnExit.Location = New Point(44, 364)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(192, 108)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmPilotMain
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(278, 511)
        Controls.Add(btnExit)
        Controls.Add(btnShowPilotFlights)
        Controls.Add(btnUpdatePilots)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmPilotMain"
        Text = "Pilot Menu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdatePilots As Button
    Friend WithEvents btnShowPilotFlights As Button
    Friend WithEvents btnExit As Button
End Class
