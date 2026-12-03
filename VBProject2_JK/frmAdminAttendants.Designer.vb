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
        SuspendLayout()
        ' 
        ' btnAddAttendantFlights
        ' 
        btnAddAttendantFlights.Location = New Point(12, 179)
        btnAddAttendantFlights.Name = "btnAddAttendantFlights"
        btnAddAttendantFlights.Size = New Size(140, 126)
        btnAddAttendantFlights.TabIndex = 3
        btnAddAttendantFlights.Text = "Add Attendants to Flights"
        btnAddAttendantFlights.UseVisualStyleBackColor = True
        ' 
        ' btnAddAttendants
        ' 
        btnAddAttendants.Location = New Point(12, 12)
        btnAddAttendants.Name = "btnAddAttendants"
        btnAddAttendants.Size = New Size(140, 126)
        btnAddAttendants.TabIndex = 2
        btnAddAttendants.Text = "Add Attendants"
        btnAddAttendants.UseVisualStyleBackColor = True
        ' 
        ' frmAdminAttendants
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(172, 326)
        Controls.Add(btnAddAttendantFlights)
        Controls.Add(btnAddAttendants)
        Name = "frmAdminAttendants"
        Text = "frmAdminAttendants"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnAddAttendantFlights As Button
    Friend WithEvents btnAddAttendants As Button
End Class
