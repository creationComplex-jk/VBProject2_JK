<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnPilot = New Button()
        btnAttendant = New Button()
        btnAdministration = New Button()
        btnStatistics = New Button()
        btnCustomer = New Button()
        SuspendLayout()
        ' 
        ' btnPilot
        ' 
        btnPilot.Location = New Point(531, 97)
        btnPilot.Name = "btnPilot"
        btnPilot.Size = New Size(107, 60)
        btnPilot.TabIndex = 9
        btnPilot.Text = "Pilot"
        btnPilot.UseVisualStyleBackColor = True
        ' 
        ' btnAttendant
        ' 
        btnAttendant.Location = New Point(163, 294)
        btnAttendant.Name = "btnAttendant"
        btnAttendant.Size = New Size(107, 60)
        btnAttendant.TabIndex = 8
        btnAttendant.Text = "Attendant"
        btnAttendant.UseVisualStyleBackColor = True
        ' 
        ' btnAdministration
        ' 
        btnAdministration.Location = New Point(531, 294)
        btnAdministration.Name = "btnAdministration"
        btnAdministration.Size = New Size(107, 60)
        btnAdministration.TabIndex = 7
        btnAdministration.Text = "Administration"
        btnAdministration.UseVisualStyleBackColor = True
        ' 
        ' btnStatistics
        ' 
        btnStatistics.Location = New Point(341, 191)
        btnStatistics.Name = "btnStatistics"
        btnStatistics.Size = New Size(131, 60)
        btnStatistics.TabIndex = 6
        btnStatistics.Text = "FLyMe2theMoon Statistics"
        btnStatistics.UseVisualStyleBackColor = True
        ' 
        ' btnCustomer
        ' 
        btnCustomer.Location = New Point(163, 97)
        btnCustomer.Name = "btnCustomer"
        btnCustomer.Size = New Size(107, 60)
        btnCustomer.TabIndex = 5
        btnCustomer.Text = "Customer"
        btnCustomer.UseVisualStyleBackColor = True
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnPilot)
        Controls.Add(btnAttendant)
        Controls.Add(btnAdministration)
        Controls.Add(btnStatistics)
        Controls.Add(btnCustomer)
        Name = "frmMain"
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnPilot As Button
    Friend WithEvents btnAttendant As Button
    Friend WithEvents btnAdministration As Button
    Friend WithEvents btnStatistics As Button
    Friend WithEvents btnCustomer As Button

End Class
