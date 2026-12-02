<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantShowFlights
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
        lstAttendantFlights = New ListBox()
        SuspendLayout()
        ' 
        ' lblTotalMilesFlown
        ' 
        lblTotalMilesFlown.AutoSize = True
        lblTotalMilesFlown.Location = New Point(144, 349)
        lblTotalMilesFlown.Name = "lblTotalMilesFlown"
        lblTotalMilesFlown.Size = New Size(13, 20)
        lblTotalMilesFlown.TabIndex = 32
        lblTotalMilesFlown.Text = " "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(11, 349)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 20)
        Label2.TabIndex = 31
        Label2.Text = "Total Miles Flown:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(2, 7)
        Label1.Name = "Label1"
        Label1.Size = New Size(874, 20)
        Label1.TabIndex = 30
        Label1.Text = "Flight ID, Flight Number, Flight Date, Departure Time, Landing Time, Origin Airport, Destination Airport, Miles Flown, Plane Number"
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(820, 72)
        btnExit.Margin = New Padding(2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 218)
        btnExit.TabIndex = 29
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lstAttendantFlights
        ' 
        lstAttendantFlights.FormattingEnabled = True
        lstAttendantFlights.Location = New Point(11, 39)
        lstAttendantFlights.Margin = New Padding(2)
        lstAttendantFlights.Name = "lstAttendantFlights"
        lstAttendantFlights.Size = New Size(778, 284)
        lstAttendantFlights.TabIndex = 28
        ' 
        ' frmAttendantShowFlights
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(928, 371)
        Controls.Add(lblTotalMilesFlown)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Controls.Add(lstAttendantFlights)
        Name = "frmAttendantShowFlights"
        Text = "ShowAttendantFlights"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTotalMilesFlown As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents lstAttendantFlights As ListBox
End Class
