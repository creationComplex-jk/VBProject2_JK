<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCustomerShowFlights
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lstCustomerFlights = New ListBox()
        btnExit = New Button()
        Label1 = New Label()
        Label2 = New Label()
        lblTotalMilesFlown = New Label()
        SuspendLayout()
        ' 
        ' lstCustomerFlights
        ' 
        lstCustomerFlights.FormattingEnabled = True
        lstCustomerFlights.Location = New Point(21, 50)
        lstCustomerFlights.Margin = New Padding(2)
        lstCustomerFlights.Name = "lstCustomerFlights"
        lstCustomerFlights.Size = New Size(778, 284)
        lstCustomerFlights.TabIndex = 0
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(830, 83)
        btnExit.Margin = New Padding(2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 218)
        btnExit.TabIndex = 19
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(874, 20)
        Label1.TabIndex = 20
        Label1.Text = "Flight ID, Flight Number, Flight Date, Departure Time, Landing Time, Origin Airport, Destination Airport, Miles Flown, Plane Number"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(21, 360)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 20)
        Label2.TabIndex = 21
        Label2.Text = "Total Miles Flown:"
        ' 
        ' lblTotalMilesFlown
        ' 
        lblTotalMilesFlown.AutoSize = True
        lblTotalMilesFlown.Location = New Point(154, 360)
        lblTotalMilesFlown.Name = "lblTotalMilesFlown"
        lblTotalMilesFlown.Size = New Size(13, 20)
        lblTotalMilesFlown.TabIndex = 22
        lblTotalMilesFlown.Text = " "
        ' 
        ' frmShowFlights
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(935, 389)
        Controls.Add(lblTotalMilesFlown)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnExit)
        Controls.Add(lstCustomerFlights)
        Font = New Font("Segoe UI", 9F)
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmShowFlights"
        Text = "frmShowFlights"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lstCustomerFlights As ListBox
    Friend WithEvents btnExit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTotalMilesFlown As Label
End Class
