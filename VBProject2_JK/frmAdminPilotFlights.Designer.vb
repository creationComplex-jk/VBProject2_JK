<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminPilotFlights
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
        cboPilots = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        cboFlights = New ComboBox()
        btnSubmit = New Button()
        SuspendLayout()
        ' 
        ' cboPilots
        ' 
        cboPilots.FormattingEnabled = True
        cboPilots.Location = New Point(94, 30)
        cboPilots.Name = "cboPilots"
        cboPilots.Size = New Size(151, 28)
        cboPilots.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(35, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(42, 20)
        Label1.TabIndex = 1
        Label1.Text = "Pilot:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(35, 84)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 20)
        Label2.TabIndex = 3
        Label2.Text = "Flight:"
        ' 
        ' cboFlights
        ' 
        cboFlights.FormattingEnabled = True
        cboFlights.Location = New Point(94, 81)
        cboFlights.Name = "cboFlights"
        cboFlights.Size = New Size(151, 28)
        cboFlights.TabIndex = 2
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(49, 134)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(208, 95)
        btnSubmit.TabIndex = 7
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' frmAdminPilotFlights
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(287, 260)
        Controls.Add(btnSubmit)
        Controls.Add(Label2)
        Controls.Add(cboFlights)
        Controls.Add(Label1)
        Controls.Add(cboPilots)
        Name = "frmAdminPilotFlights"
        Text = "frmAdminPilotFlights"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cboPilots As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents btnSubmit As Button
End Class
