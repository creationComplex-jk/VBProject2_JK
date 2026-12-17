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
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' cboPilots
        ' 
        cboPilots.FormattingEnabled = True
        cboPilots.Location = New Point(153, 45)
        cboPilots.Margin = New Padding(5, 4, 5, 4)
        cboPilots.Name = "cboPilots"
        cboPilots.Size = New Size(243, 38)
        cboPilots.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(57, 50)
        Label1.Margin = New Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(65, 30)
        Label1.TabIndex = 1
        Label1.Text = "Pilot:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(57, 126)
        Label2.Margin = New Padding(5, 0, 5, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(79, 30)
        Label2.TabIndex = 3
        Label2.Text = "Flight:"
        ' 
        ' cboFlights
        ' 
        cboFlights.FormattingEnabled = True
        cboFlights.Location = New Point(153, 122)
        cboFlights.Margin = New Padding(5, 4, 5, 4)
        cboFlights.Name = "cboFlights"
        cboFlights.Size = New Size(243, 38)
        cboFlights.TabIndex = 2
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnSubmit.FlatAppearance.BorderColor = Color.Black
        btnSubmit.FlatAppearance.BorderSize = 4
        btnSubmit.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnSubmit.FlatAppearance.MouseOverBackColor = Color.Gray
        btnSubmit.FlatStyle = FlatStyle.Flat
        btnSubmit.ForeColor = Color.White
        btnSubmit.Location = New Point(57, 201)
        btnSubmit.Margin = New Padding(5, 4, 5, 4)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(167, 142)
        btnSubmit.TabIndex = 7
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnExit.FlatAppearance.BorderColor = Color.Black
        btnExit.FlatAppearance.BorderSize = 4
        btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnExit.FlatAppearance.MouseOverBackColor = Color.Gray
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.ForeColor = Color.White
        btnExit.Location = New Point(261, 201)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(151, 142)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmAdminPilotFlights
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(466, 390)
        Controls.Add(btnExit)
        Controls.Add(btnSubmit)
        Controls.Add(Label2)
        Controls.Add(cboFlights)
        Controls.Add(Label1)
        Controls.Add(cboPilots)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmAdminPilotFlights"
        Text = "Assign Pilot to Flight"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cboPilots As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
End Class
