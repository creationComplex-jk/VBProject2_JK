<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPilotShowFlights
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
        lblTotalMilesFlown = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnExit = New Button()
        lstPilotFlights = New ListBox()
        SuspendLayout()
        ' 
        ' lblTotalMilesFlown
        ' 
        lblTotalMilesFlown.AutoSize = True
        lblTotalMilesFlown.Location = New Point(234, 543)
        lblTotalMilesFlown.Margin = New Padding(5, 0, 5, 0)
        lblTotalMilesFlown.Name = "lblTotalMilesFlown"
        lblTotalMilesFlown.Size = New Size(20, 30)
        lblTotalMilesFlown.TabIndex = 27
        lblTotalMilesFlown.Text = " "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(18, 543)
        Label2.Margin = New Padding(5, 0, 5, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(200, 30)
        Label2.TabIndex = 26
        Label2.Text = "Total Miles Flown:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(3, 30)
        Label1.Margin = New Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(1376, 30)
        Label1.TabIndex = 25
        Label1.Text = "Flight ID, Flight Number, Flight Date, Departure Time, Landing Time, Origin Airport, Destination Airport, Miles Flown, Plane Number"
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
        btnExit.Location = New Point(1332, 128)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 327)
        btnExit.TabIndex = 24
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lstPilotFlights
        ' 
        lstPilotFlights.BackColor = SystemColors.ControlLight
        lstPilotFlights.FormattingEnabled = True
        lstPilotFlights.Location = New Point(18, 78)
        lstPilotFlights.Name = "lstPilotFlights"
        lstPilotFlights.Size = New Size(1262, 424)
        lstPilotFlights.TabIndex = 23
        ' 
        ' frmPilotShowFlights
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(1498, 592)
        Controls.Add(lblTotalMilesFlown)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Controls.Add(lstPilotFlights)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmPilotShowFlights"
        Text = "Assigned Flights"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTotalMilesFlown As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents lstPilotFlights As ListBox
End Class
