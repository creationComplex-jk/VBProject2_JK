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
        SuspendLayout()
        ' 
        ' cboFlights
        ' 
        cboFlights.FormattingEnabled = True
        cboFlights.Location = New Point(124, 66)
        cboFlights.Name = "cboFlights"
        cboFlights.Size = New Size(151, 28)
        cboFlights.TabIndex = 0
        ' 
        ' txtSeatNumber
        ' 
        txtSeatNumber.Location = New Point(150, 266)
        txtSeatNumber.Name = "txtSeatNumber"
        txtSeatNumber.Size = New Size(125, 27)
        txtSeatNumber.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(63, 66)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 20)
        Label1.TabIndex = 2
        Label1.Text = "Flights:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(45, 269)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 20)
        Label2.TabIndex = 3
        Label2.Text = "Seat Number:"
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(105, 311)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(140, 63)
        btnSubmit.TabIndex = 4
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' frmCustomerFlights
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(358, 386)
        Controls.Add(btnSubmit)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtSeatNumber)
        Controls.Add(cboFlights)
        Name = "frmCustomerFlights"
        Text = "frmCustomerFlight"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents txtSeatNumber As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnSubmit As Button
End Class
