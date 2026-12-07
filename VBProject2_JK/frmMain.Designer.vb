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
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnPilot
        ' 
        btnPilot.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnPilot.FlatAppearance.BorderColor = Color.Black
        btnPilot.FlatAppearance.BorderSize = 4
        btnPilot.FlatAppearance.MouseDownBackColor = Color.DimGray
        btnPilot.FlatAppearance.MouseOverBackColor = Color.Gray
        btnPilot.FlatStyle = FlatStyle.Flat
        btnPilot.ForeColor = SystemColors.ButtonHighlight
        btnPilot.Location = New Point(302, 38)
        btnPilot.Margin = New Padding(5, 4, 5, 4)
        btnPilot.Name = "btnPilot"
        btnPilot.Size = New Size(182, 90)
        btnPilot.TabIndex = 9
        btnPilot.Text = "Pilot"
        btnPilot.UseVisualStyleBackColor = False
        ' 
        ' btnAttendant
        ' 
        btnAttendant.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAttendant.FlatAppearance.BorderColor = Color.Black
        btnAttendant.FlatAppearance.BorderSize = 4
        btnAttendant.FlatAppearance.MouseDownBackColor = Color.DimGray
        btnAttendant.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAttendant.FlatStyle = FlatStyle.Flat
        btnAttendant.ForeColor = SystemColors.ButtonHighlight
        btnAttendant.Location = New Point(51, 171)
        btnAttendant.Margin = New Padding(5, 4, 5, 4)
        btnAttendant.Name = "btnAttendant"
        btnAttendant.Size = New Size(182, 90)
        btnAttendant.TabIndex = 8
        btnAttendant.Text = "Attendant"
        btnAttendant.UseVisualStyleBackColor = False
        ' 
        ' btnAdministration
        ' 
        btnAdministration.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAdministration.FlatAppearance.BorderColor = Color.Black
        btnAdministration.FlatAppearance.BorderSize = 4
        btnAdministration.FlatAppearance.MouseDownBackColor = Color.DimGray
        btnAdministration.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAdministration.FlatStyle = FlatStyle.Flat
        btnAdministration.ForeColor = SystemColors.ButtonHighlight
        btnAdministration.Location = New Point(302, 171)
        btnAdministration.Margin = New Padding(5, 4, 5, 4)
        btnAdministration.Name = "btnAdministration"
        btnAdministration.Size = New Size(182, 90)
        btnAdministration.TabIndex = 7
        btnAdministration.Text = "Administration"
        btnAdministration.UseVisualStyleBackColor = False
        ' 
        ' btnStatistics
        ' 
        btnStatistics.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnStatistics.FlatAppearance.BorderColor = Color.Black
        btnStatistics.FlatAppearance.BorderSize = 4
        btnStatistics.FlatAppearance.MouseDownBackColor = Color.DimGray
        btnStatistics.FlatAppearance.MouseOverBackColor = Color.Gray
        btnStatistics.FlatStyle = FlatStyle.Flat
        btnStatistics.ForeColor = SystemColors.ButtonHighlight
        btnStatistics.Location = New Point(51, 312)
        btnStatistics.Margin = New Padding(5, 4, 5, 4)
        btnStatistics.Name = "btnStatistics"
        btnStatistics.Size = New Size(199, 93)
        btnStatistics.TabIndex = 6
        btnStatistics.Text = "FLyMe2theMoon Statistics"
        btnStatistics.UseVisualStyleBackColor = False
        ' 
        ' btnCustomer
        ' 
        btnCustomer.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnCustomer.FlatAppearance.BorderColor = Color.Black
        btnCustomer.FlatAppearance.BorderSize = 4
        btnCustomer.FlatAppearance.MouseDownBackColor = Color.DimGray
        btnCustomer.FlatAppearance.MouseOverBackColor = Color.Gray
        btnCustomer.FlatStyle = FlatStyle.Flat
        btnCustomer.ForeColor = SystemColors.ButtonHighlight
        btnCustomer.Location = New Point(51, 38)
        btnCustomer.Margin = New Padding(5, 4, 5, 4)
        btnCustomer.Name = "btnCustomer"
        btnCustomer.Size = New Size(182, 90)
        btnCustomer.TabIndex = 5
        btnCustomer.Text = "Customer"
        btnCustomer.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnExit.FlatAppearance.BorderColor = Color.Black
        btnExit.FlatAppearance.BorderSize = 4
        btnExit.FlatAppearance.MouseDownBackColor = Color.DimGray
        btnExit.FlatAppearance.MouseOverBackColor = Color.Gray
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.ForeColor = SystemColors.ButtonHighlight
        btnExit.Location = New Point(289, 312)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(195, 93)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(527, 443)
        Controls.Add(btnExit)
        Controls.Add(btnPilot)
        Controls.Add(btnAttendant)
        Controls.Add(btnAdministration)
        Controls.Add(btnStatistics)
        Controls.Add(btnCustomer)
        Cursor = Cursors.Hand
        Font = New Font("Comic Sans MS", 13F)
        ForeColor = SystemColors.ActiveCaptionText
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmMain"
        Text = "User Selection"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnPilot As Button
    Friend WithEvents btnAttendant As Button
    Friend WithEvents btnAdministration As Button
    Friend WithEvents btnStatistics As Button
    Friend WithEvents btnCustomer As Button
    Friend WithEvents btnExit As Button

End Class
