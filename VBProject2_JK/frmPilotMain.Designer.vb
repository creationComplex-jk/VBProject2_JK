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
        SuspendLayout()
        ' 
        ' btnUpdatePilots
        ' 
        btnUpdatePilots.Location = New Point(77, 69)
        btnUpdatePilots.Name = "btnUpdatePilots"
        btnUpdatePilots.Size = New Size(118, 98)
        btnUpdatePilots.TabIndex = 0
        btnUpdatePilots.Text = "Update Pilot Profile"
        btnUpdatePilots.UseVisualStyleBackColor = True
        ' 
        ' btnShowPilotFlights
        ' 
        btnShowPilotFlights.Location = New Point(77, 252)
        btnShowPilotFlights.Name = "btnShowPilotFlights"
        btnShowPilotFlights.Size = New Size(118, 105)
        btnShowPilotFlights.TabIndex = 1
        btnShowPilotFlights.Text = "Show Flights"
        btnShowPilotFlights.UseVisualStyleBackColor = True
        ' 
        ' frmPilotMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(271, 450)
        Controls.Add(btnShowPilotFlights)
        Controls.Add(btnUpdatePilots)
        Name = "frmPilotMain"
        Text = "frmPilotMain"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdatePilots As Button
    Friend WithEvents btnShowPilotFlights As Button
End Class
