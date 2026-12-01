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
        SuspendLayout()
        ' 
        ' btnUpdateAttendants
        ' 
        btnUpdateAttendants.Location = New Point(56, 55)
        btnUpdateAttendants.Name = "btnUpdateAttendants"
        btnUpdateAttendants.Size = New Size(123, 106)
        btnUpdateAttendants.TabIndex = 0
        btnUpdateAttendants.Text = "Update Attendant Profile"
        btnUpdateAttendants.UseVisualStyleBackColor = True
        ' 
        ' btnShowAttendantFlights
        ' 
        btnShowAttendantFlights.Location = New Point(56, 256)
        btnShowAttendantFlights.Name = "btnShowAttendantFlights"
        btnShowAttendantFlights.Size = New Size(123, 110)
        btnShowAttendantFlights.TabIndex = 1
        btnShowAttendantFlights.Text = "Show Flights"
        btnShowAttendantFlights.UseVisualStyleBackColor = True
        ' 
        ' frmAttendantMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(241, 450)
        Controls.Add(btnShowAttendantFlights)
        Controls.Add(btnUpdateAttendants)
        Name = "frmAttendantMain"
        Text = "frmAttendantMain"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdateAttendants As Button
    Friend WithEvents btnShowAttendantFlights As Button
End Class
