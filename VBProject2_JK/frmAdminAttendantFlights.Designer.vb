<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminAttendantFlights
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
        Label1 = New Label()
        cboAttendants = New ComboBox()
        Label2 = New Label()
        cboFlights = New ComboBox()
        btnSubmit = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(17, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(78, 20)
        Label1.TabIndex = 3
        Label1.Text = "Attendant:"
        ' 
        ' cboAttendants
        ' 
        cboAttendants.FormattingEnabled = True
        cboAttendants.Location = New Point(96, 29)
        cboAttendants.Name = "cboAttendants"
        cboAttendants.Size = New Size(151, 28)
        cboAttendants.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(37, 85)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 20)
        Label2.TabIndex = 5
        Label2.Text = "Flight:"
        ' 
        ' cboFlights
        ' 
        cboFlights.FormattingEnabled = True
        cboFlights.Location = New Point(96, 82)
        cboFlights.Name = "cboFlights"
        cboFlights.Size = New Size(151, 28)
        cboFlights.TabIndex = 4
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(48, 141)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(208, 95)
        btnSubmit.TabIndex = 6
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' frmAdminAttendantFlights
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(301, 260)
        Controls.Add(btnSubmit)
        Controls.Add(Label2)
        Controls.Add(cboFlights)
        Controls.Add(Label1)
        Controls.Add(cboAttendants)
        Name = "frmAdminAttendantFlights"
        Text = "frmAdminAttendantFlights"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents cboAttendants As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents btnSubmit As Button
End Class
