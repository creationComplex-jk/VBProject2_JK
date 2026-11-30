<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantSelect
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
        btnSubmit = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(262, 137)
        Label1.Name = "Label1"
        Label1.Size = New Size(84, 20)
        Label1.TabIndex = 7
        Label1.Text = "Attendants:"
        ' 
        ' cboAttendants
        ' 
        cboAttendants.FormattingEnabled = True
        cboAttendants.Location = New Point(352, 134)
        cboAttendants.Name = "cboAttendants"
        cboAttendants.Size = New Size(151, 28)
        cboAttendants.TabIndex = 6
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(352, 254)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(110, 63)
        btnSubmit.TabIndex = 5
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' frmAttendantSelect
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label1)
        Controls.Add(cboAttendants)
        Controls.Add(btnSubmit)
        Name = "frmAttendantSelect"
        Text = "frmAttendantSelect"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents cboAttendants As ComboBox
    Friend WithEvents btnSubmit As Button
End Class
