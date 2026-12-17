<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminAddFlights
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
        btnSubmit = New Button()
        txtFlightNumber = New TextBox()
        txtFlightDate = New TextBox()
        txtLandingTime = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        NumericUpDown1 = New NumericUpDown()
        txtDepartureTime = New TextBox()
        btnExit = New Button()
        Label9 = New Label()
        cboPlaneNumber = New ComboBox()
        Label7 = New Label()
        numOrigin = New NumericUpDown()
        numDestination = New NumericUpDown()
        numMilesFlown = New NumericUpDown()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(numOrigin, ComponentModel.ISupportInitialize).BeginInit()
        CType(numDestination, ComponentModel.ISupportInitialize).BeginInit()
        CType(numMilesFlown, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        btnSubmit.Location = New Point(59, 67)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(122, 209)
        btnSubmit.TabIndex = 0
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' txtFlightNumber
        ' 
        txtFlightNumber.Location = New Point(506, 100)
        txtFlightNumber.Name = "txtFlightNumber"
        txtFlightNumber.Size = New Size(184, 38)
        txtFlightNumber.TabIndex = 2
        ' 
        ' txtFlightDate
        ' 
        txtFlightDate.Location = New Point(506, 148)
        txtFlightDate.Name = "txtFlightDate"
        txtFlightDate.Size = New Size(184, 38)
        txtFlightDate.TabIndex = 5
        ' 
        ' txtLandingTime
        ' 
        txtLandingTime.Location = New Point(508, 242)
        txtLandingTime.Name = "txtLandingTime"
        txtLandingTime.Size = New Size(182, 38)
        txtLandingTime.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(266, 100)
        Label1.Name = "Label1"
        Label1.Size = New Size(167, 30)
        Label1.TabIndex = 8
        Label1.Text = "Flight Number:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(264, 148)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 30)
        Label2.TabIndex = 9
        Label2.Text = "Flight Date:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(264, 193)
        Label3.Name = "Label3"
        Label3.Size = New Size(181, 30)
        Label3.TabIndex = 10
        Label3.Text = "Departure Time:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(266, 242)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 30)
        Label4.TabIndex = 11
        Label4.Text = "Landing Time:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(266, 296)
        Label5.Name = "Label5"
        Label5.Size = New Size(167, 30)
        Label5.TabIndex = 12
        Label5.Text = "Origin Airport:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(266, 353)
        Label6.Name = "Label6"
        Label6.Size = New Size(221, 30)
        Label6.TabIndex = 13
        Label6.Text = "Destination Airport:"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(0, 0)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(120, 27)
        NumericUpDown1.TabIndex = 0
        ' 
        ' txtDepartureTime
        ' 
        txtDepartureTime.Location = New Point(506, 193)
        txtDepartureTime.Margin = New Padding(5, 4, 5, 4)
        txtDepartureTime.Name = "txtDepartureTime"
        txtDepartureTime.Size = New Size(184, 38)
        txtDepartureTime.TabIndex = 15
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
        btnExit.Location = New Point(59, 321)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 210)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(266, 407)
        Label9.Name = "Label9"
        Label9.Size = New Size(139, 30)
        Label9.TabIndex = 75
        Label9.Text = "Miles Flown:"
        ' 
        ' cboPlaneNumber
        ' 
        cboPlaneNumber.FormattingEnabled = True
        cboPlaneNumber.Location = New Point(506, 461)
        cboPlaneNumber.Name = "cboPlaneNumber"
        cboPlaneNumber.Size = New Size(184, 38)
        cboPlaneNumber.TabIndex = 1
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(264, 461)
        Label7.Name = "Label7"
        Label7.Size = New Size(160, 30)
        Label7.TabIndex = 14
        Label7.Text = "Plane Number:"
        ' 
        ' numOrigin
        ' 
        numOrigin.Location = New Point(508, 296)
        numOrigin.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        numOrigin.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numOrigin.Name = "numOrigin"
        numOrigin.Size = New Size(182, 38)
        numOrigin.TabIndex = 76
        numOrigin.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' numDestination
        ' 
        numDestination.Location = New Point(506, 353)
        numDestination.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        numDestination.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numDestination.Name = "numDestination"
        numDestination.Size = New Size(184, 38)
        numDestination.TabIndex = 77
        numDestination.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' numMilesFlown
        ' 
        numMilesFlown.Location = New Point(506, 405)
        numMilesFlown.Maximum = New Decimal(New Integer() {12400, 0, 0, 0})
        numMilesFlown.Name = "numMilesFlown"
        numMilesFlown.Size = New Size(184, 38)
        numMilesFlown.TabIndex = 78
        ' 
        ' frmAdminAddFlights
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(793, 667)
        Controls.Add(numMilesFlown)
        Controls.Add(numDestination)
        Controls.Add(numOrigin)
        Controls.Add(Label9)
        Controls.Add(btnExit)
        Controls.Add(txtDepartureTime)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtLandingTime)
        Controls.Add(txtFlightDate)
        Controls.Add(txtFlightNumber)
        Controls.Add(cboPlaneNumber)
        Controls.Add(btnSubmit)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 6, 5, 6)
        Name = "frmAdminAddFlights"
        Text = "New Flight"
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(numOrigin, ComponentModel.ISupportInitialize).EndInit()
        CType(numDestination, ComponentModel.ISupportInitialize).EndInit()
        CType(numMilesFlown, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtFlightNumber As TextBox
    Friend WithEvents txtFlightDate As TextBox
    Friend WithEvents txtLandingTime As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents txtDepartureTime As TextBox
    Friend WithEvents btnExit As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents cboPlaneNumber As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents numOrigin As NumericUpDown
    Friend WithEvents numDestination As NumericUpDown
    Friend WithEvents numMilesFlown As NumericUpDown
End Class
