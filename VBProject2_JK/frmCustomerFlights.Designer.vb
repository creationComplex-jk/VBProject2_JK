<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustomerFlights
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
        cboFlights = New ComboBox()
        txtSeatNumber = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        btnSubmit = New Button()
        btnExit = New Button()
        numAge = New NumericUpDown()
        Label3 = New Label()
        radReservedSeat = New RadioButton()
        radDesignatedSeat = New RadioButton()
        GroupBox1 = New GroupBox()
        CType(numAge, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' cboFlights
        ' 
        cboFlights.FormattingEnabled = True
        cboFlights.Location = New Point(202, 47)
        cboFlights.Margin = New Padding(5, 4, 5, 4)
        cboFlights.Name = "cboFlights"
        cboFlights.Size = New Size(243, 38)
        cboFlights.TabIndex = 0
        ' 
        ' txtSeatNumber
        ' 
        txtSeatNumber.Location = New Point(244, 378)
        txtSeatNumber.Margin = New Padding(5, 4, 5, 4)
        txtSeatNumber.Name = "txtSeatNumber"
        txtSeatNumber.Size = New Size(201, 38)
        txtSeatNumber.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(102, 47)
        Label1.Margin = New Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(90, 30)
        Label1.TabIndex = 2
        Label1.Text = "Flights:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(73, 383)
        Label2.Margin = New Padding(5, 0, 5, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(156, 30)
        Label2.TabIndex = 3
        Label2.Text = "Seat Number:"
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
        btnSubmit.Location = New Point(35, 459)
        btnSubmit.Margin = New Padding(5, 4, 5, 4)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(228, 94)
        btnSubmit.TabIndex = 4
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
        btnExit.Location = New Point(320, 459)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(226, 94)
        btnExit.TabIndex = 25
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' numAge
        ' 
        numAge.Location = New Point(202, 121)
        numAge.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        numAge.Name = "numAge"
        numAge.Size = New Size(150, 38)
        numAge.TabIndex = 26
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(102, 123)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 30)
        Label3.TabIndex = 27
        Label3.Text = "Age:"
        ' 
        ' radReservedSeat
        ' 
        radReservedSeat.AutoSize = True
        radReservedSeat.Location = New Point(13, 41)
        radReservedSeat.Name = "radReservedSeat"
        radReservedSeat.Size = New Size(184, 34)
        radReservedSeat.TabIndex = 28
        radReservedSeat.TabStop = True
        radReservedSeat.Text = "Reserved Seat"
        radReservedSeat.UseVisualStyleBackColor = True
        ' 
        ' radDesignatedSeat
        ' 
        radDesignatedSeat.AutoSize = True
        radDesignatedSeat.Location = New Point(13, 96)
        radDesignatedSeat.Name = "radDesignatedSeat"
        radDesignatedSeat.Size = New Size(333, 34)
        radDesignatedSeat.TabIndex = 29
        radDesignatedSeat.TabStop = True
        radDesignatedSeat.Text = "Designated Seat at Check-In"
        radDesignatedSeat.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.Control
        GroupBox1.Controls.Add(radDesignatedSeat)
        GroupBox1.Controls.Add(radReservedSeat)
        GroupBox1.FlatStyle = FlatStyle.Flat
        GroupBox1.ForeColor = SystemColors.ActiveCaptionText
        GroupBox1.Location = New Point(73, 217)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(473, 139)
        GroupBox1.TabIndex = 30
        GroupBox1.TabStop = False
        GroupBox1.Text = "grpSeat"
        ' 
        ' frmCustomerFlights
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(582, 579)
        Controls.Add(GroupBox1)
        Controls.Add(Label3)
        Controls.Add(numAge)
        Controls.Add(btnExit)
        Controls.Add(btnSubmit)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtSeatNumber)
        Controls.Add(cboFlights)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmCustomerFlights"
        Text = "Book Flight"
        CType(numAge, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents txtSeatNumber As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents numAge As NumericUpDown
    Friend WithEvents Label3 As Label
    Friend WithEvents radReservedSeat As RadioButton
    Friend WithEvents radDesignatedSeat As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
End Class
