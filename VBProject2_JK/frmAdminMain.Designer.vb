<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminMain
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
        btnManagePilots = New Button()
        btnManageAttendants = New Button()
        SuspendLayout()
        ' 
        ' btnManagePilots
        ' 
        btnManagePilots.Location = New Point(31, 29)
        btnManagePilots.Name = "btnManagePilots"
        btnManagePilots.Size = New Size(140, 126)
        btnManagePilots.TabIndex = 0
        btnManagePilots.Text = "Manage Pilots"
        btnManagePilots.UseVisualStyleBackColor = True
        ' 
        ' btnManageAttendants
        ' 
        btnManageAttendants.Location = New Point(31, 196)
        btnManageAttendants.Name = "btnManageAttendants"
        btnManageAttendants.Size = New Size(140, 126)
        btnManageAttendants.TabIndex = 1
        btnManageAttendants.Text = "Manage Attendants"
        btnManageAttendants.UseVisualStyleBackColor = True
        ' 
        ' frmAdminMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(203, 363)
        Controls.Add(btnManageAttendants)
        Controls.Add(btnManagePilots)
        Name = "frmAdminMain"
        Text = "frmAdminMain"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnManagePilots As Button
    Friend WithEvents btnManageAttendants As Button
End Class
