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
        ClientSize = New Size(278, 511)
        Controls.Add(btnExit)
        Controls.Add(btnShowPilotFlights)
        Controls.Add(btnUpdatePilots)
        Font = New Font("Comic Sans MS", 13F)
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmPilotMain"
        Text = "Pilot Menu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdatePilots As Button
    Friend WithEvents btnShowPilotFlights As Button
    Friend WithEvents btnExit As Button
End Class
