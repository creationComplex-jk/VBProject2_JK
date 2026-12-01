<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmShowPilotFlights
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
        lstCustomerFlights = New ListBox()
        SuspendLayout()
        ' 
        ' lblTotalMilesFlown
        ' 
        lblTotalMilesFlown.AutoSize = True
        lblTotalMilesFlown.Location = New Point(144, 362)
        lblTotalMilesFlown.Name = "lblTotalMilesFlown"
        lblTotalMilesFlown.Size = New Size(13, 20)
        lblTotalMilesFlown.TabIndex = 27
        lblTotalMilesFlown.Text = " "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(11, 362)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 20)
        Label2.TabIndex = 26
        Label2.Text = "Total Miles Flown:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(2, 20)
        Label1.Name = "Label1"
        Label1.Size = New Size(874, 20)
        Label1.TabIndex = 25
        Label1.Text = "Flight ID, Flight Number, Flight Date, Departure Time, Landing Time, Origin Airport, Destination Airport, Miles Flown, Plane Number"
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(820, 85)
        btnExit.Margin = New Padding(2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 218)
        btnExit.TabIndex = 24
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lstCustomerFlights
        ' 
        lstCustomerFlights.FormattingEnabled = True
        lstCustomerFlights.Location = New Point(11, 52)
        lstCustomerFlights.Margin = New Padding(2)
        lstCustomerFlights.Name = "lstCustomerFlights"
        lstCustomerFlights.Size = New Size(778, 284)
        lstCustomerFlights.TabIndex = 23
        ' 
        ' frmShowPilotFlights
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(922, 395)
        Controls.Add(lblTotalMilesFlown)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Controls.Add(lstCustomerFlights)
        Name = "frmShowPilotFlights"
        Text = "ShowPilotFlights"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTotalMilesFlown As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents lstCustomerFlights As ListBox
End Class
