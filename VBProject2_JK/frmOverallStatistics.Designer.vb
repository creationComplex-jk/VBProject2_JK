<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOverallStatistics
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
        Label2 = New Label()
        Label3 = New Label()
        lblTotalCustomers = New Label()
        lblTotalFlights = New Label()
        lblAverageMiles = New Label()
        lstPilots = New ListBox()
        lstAttendants = New ListBox()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Comic Sans MS", 13F)
        Label1.Location = New Point(34, 36)
        Label1.Margin = New Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(188, 30)
        Label1.TabIndex = 0
        Label1.Text = "Total Customers:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Comic Sans MS", 13F)
        Label2.Location = New Point(34, 252)
        Label2.Margin = New Padding(5, 0, 5, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(221, 30)
        Label2.TabIndex = 1
        Label2.Text = "Total Flights Taken:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Comic Sans MS", 13F)
        Label3.Location = New Point(34, 457)
        Label3.Margin = New Padding(5, 0, 5, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(230, 30)
        Label3.TabIndex = 2
        Label3.Text = "Average Miles Flown:"
        ' 
        ' lblTotalCustomers
        ' 
        lblTotalCustomers.AutoSize = True
        lblTotalCustomers.Font = New Font("Comic Sans MS", 13F)
        lblTotalCustomers.Location = New Point(228, 36)
        lblTotalCustomers.Margin = New Padding(5, 0, 5, 0)
        lblTotalCustomers.Name = "lblTotalCustomers"
        lblTotalCustomers.Size = New Size(0, 30)
        lblTotalCustomers.TabIndex = 3
        ' 
        ' lblTotalFlights
        ' 
        lblTotalFlights.AutoSize = True
        lblTotalFlights.Font = New Font("Comic Sans MS", 13F)
        lblTotalFlights.Location = New Point(265, 252)
        lblTotalFlights.Margin = New Padding(5, 0, 5, 0)
        lblTotalFlights.Name = "lblTotalFlights"
        lblTotalFlights.Size = New Size(0, 30)
        lblTotalFlights.TabIndex = 4
        ' 
        ' lblAverageMiles
        ' 
        lblAverageMiles.AutoSize = True
        lblAverageMiles.Font = New Font("Comic Sans MS", 13F)
        lblAverageMiles.Location = New Point(274, 457)
        lblAverageMiles.Margin = New Padding(5, 0, 5, 0)
        lblAverageMiles.Name = "lblAverageMiles"
        lblAverageMiles.Size = New Size(0, 30)
        lblAverageMiles.TabIndex = 5
        ' 
        ' lstPilots
        ' 
        lstPilots.BackColor = SystemColors.ControlLight
        lstPilots.FormattingEnabled = True
        lstPilots.Location = New Point(482, 426)
        lstPilots.Margin = New Padding(5, 4, 5, 4)
        lstPilots.Name = "lstPilots"
        lstPilots.Size = New Size(604, 334)
        lstPilots.TabIndex = 6
        ' 
        ' lstAttendants
        ' 
        lstAttendants.BackColor = SystemColors.ControlLight
        lstAttendants.FormattingEnabled = True
        lstAttendants.Location = New Point(482, 27)
        lstAttendants.Margin = New Padding(5, 4, 5, 4)
        lstAttendants.Name = "lstAttendants"
        lstAttendants.Size = New Size(604, 334)
        lstAttendants.TabIndex = 7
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
        btnExit.Location = New Point(97, 586)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(225, 112)
        btnExit.TabIndex = 8
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmOverallStatistics
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(1130, 792)
        Controls.Add(btnExit)
        Controls.Add(lstAttendants)
        Controls.Add(lstPilots)
        Controls.Add(lblAverageMiles)
        Controls.Add(lblTotalFlights)
        Controls.Add(lblTotalCustomers)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmOverallStatistics"
        Text = "Statistics"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblTotalCustomers As Label
    Friend WithEvents lblTotalFlights As Label
    Friend WithEvents lblAverageMiles As Label
    Friend WithEvents lstPilots As ListBox
    Friend WithEvents lstAttendants As ListBox
    Friend WithEvents btnExit As Button
End Class
