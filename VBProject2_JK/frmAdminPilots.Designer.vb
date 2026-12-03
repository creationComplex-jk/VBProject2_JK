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
        SuspendLayout()
        ' 
        ' btnAddPilotFlights
        ' 
        btnAddPilotFlights.Location = New Point(12, 179)
        btnAddPilotFlights.Name = "btnAddPilotFlights"
        btnAddPilotFlights.Size = New Size(140, 126)
        btnAddPilotFlights.TabIndex = 3
        btnAddPilotFlights.Text = "Add Pilots to Flights"
        btnAddPilotFlights.UseVisualStyleBackColor = True
        ' 
        ' btnAddPilots
        ' 
        btnAddPilots.Location = New Point(12, 12)
        btnAddPilots.Name = "btnAddPilots"
        btnAddPilots.Size = New Size(140, 126)
        btnAddPilots.TabIndex = 2
        btnAddPilots.Text = "Add Pilots"
        btnAddPilots.UseVisualStyleBackColor = True
        ' 
        ' frmAdminPilots
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(169, 321)
        Controls.Add(btnAddPilotFlights)
        Controls.Add(btnAddPilots)
        Name = "frmAdminPilots"
        Text = "frmAdminPilots"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnAddPilotFlights As Button
    Friend WithEvents btnAddPilots As Button
End Class
