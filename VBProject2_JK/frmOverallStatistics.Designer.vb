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
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15F)
        Label1.Location = New Point(12, 97)
        Label1.Name = "Label1"
        Label1.Size = New Size(198, 35)
        Label1.TabIndex = 0
        Label1.Text = "Total Customers:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 15F)
        Label2.Location = New Point(12, 241)
        Label2.Name = "Label2"
        Label2.Size = New Size(221, 35)
        Label2.TabIndex = 1
        Label2.Text = "Total Flights Taken:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 15F)
        Label3.Location = New Point(12, 378)
        Label3.Name = "Label3"
        Label3.Size = New Size(248, 35)
        Label3.TabIndex = 2
        Label3.Text = "Average Miles Flown:"
        ' 
        ' lblTotalCustomers
        ' 
        lblTotalCustomers.AutoSize = True
        lblTotalCustomers.Font = New Font("Segoe UI", 15F)
        lblTotalCustomers.Location = New Point(216, 97)
        lblTotalCustomers.Name = "lblTotalCustomers"
        lblTotalCustomers.Size = New Size(0, 35)
        lblTotalCustomers.TabIndex = 3
        ' 
        ' lblTotalFlights
        ' 
        lblTotalFlights.AutoSize = True
        lblTotalFlights.Font = New Font("Segoe UI", 15F)
        lblTotalFlights.Location = New Point(239, 241)
        lblTotalFlights.Name = "lblTotalFlights"
        lblTotalFlights.Size = New Size(0, 35)
        lblTotalFlights.TabIndex = 4
        ' 
        ' lblAverageMiles
        ' 
        lblAverageMiles.AutoSize = True
        lblAverageMiles.Font = New Font("Segoe UI", 15F)
        lblAverageMiles.Location = New Point(266, 378)
        lblAverageMiles.Name = "lblAverageMiles"
        lblAverageMiles.Size = New Size(0, 35)
        lblAverageMiles.TabIndex = 5
        ' 
        ' lstPilots
        ' 
        lstPilots.FormattingEnabled = True
        lstPilots.Location = New Point(494, 278)
        lstPilots.Name = "lstPilots"
        lstPilots.Size = New Size(465, 224)
        lstPilots.TabIndex = 6
        ' 
        ' lstAttendants
        ' 
        lstAttendants.FormattingEnabled = True
        lstAttendants.Location = New Point(494, 12)
        lstAttendants.Name = "lstAttendants"
        lstAttendants.Size = New Size(465, 224)
        lstAttendants.TabIndex = 7
        ' 
        ' frmOverallStatistics
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(991, 528)
        Controls.Add(lstAttendants)
        Controls.Add(lstPilots)
        Controls.Add(lblAverageMiles)
        Controls.Add(lblTotalFlights)
        Controls.Add(lblTotalCustomers)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmOverallStatistics"
        Text = "frmOverallStatistics"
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
End Class
