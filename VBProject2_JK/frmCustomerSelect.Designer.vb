<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustomerSelect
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
        btnAddCustomer = New Button()
        btnSubmit = New Button()
        cboCustomers = New ComboBox()
        Label1 = New Label()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnAddCustomer
        ' 
        btnAddCustomer.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddCustomer.FlatAppearance.BorderColor = Color.Black
        btnAddCustomer.FlatAppearance.BorderSize = 4
        btnAddCustomer.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnAddCustomer.FlatAppearance.MouseOverBackColor = Color.Gray
        btnAddCustomer.FlatStyle = FlatStyle.Flat
        btnAddCustomer.ForeColor = Color.White
        btnAddCustomer.Location = New Point(500, 158)
        btnAddCustomer.Margin = New Padding(5, 4, 5, 4)
        btnAddCustomer.Name = "btnAddCustomer"
        btnAddCustomer.Size = New Size(179, 101)
        btnAddCustomer.TabIndex = 0
        btnAddCustomer.Text = "New Customer"
        btnAddCustomer.UseVisualStyleBackColor = False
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
        btnSubmit.Location = New Point(500, 39)
        btnSubmit.Margin = New Padding(5, 4, 5, 4)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(179, 94)
        btnSubmit.TabIndex = 1
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' cboCustomers
        ' 
        cboCustomers.FormattingEnabled = True
        cboCustomers.Location = New Point(166, 68)
        cboCustomers.Margin = New Padding(5, 4, 5, 4)
        cboCustomers.Name = "cboCustomers"
        cboCustomers.Size = New Size(243, 38)
        cboCustomers.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(34, 73)
        Label1.Margin = New Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(116, 30)
        Label1.TabIndex = 3
        Label1.Text = "Customer:"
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
        btnExit.Location = New Point(500, 285)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(179, 101)
        btnExit.TabIndex = 25
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' frmCustomerSelect
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gray
        ClientSize = New Size(729, 426)
        Controls.Add(btnExit)
        Controls.Add(Label1)
        Controls.Add(cboCustomers)
        Controls.Add(btnSubmit)
        Controls.Add(btnAddCustomer)
        Font = New Font("Comic Sans MS", 13F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmCustomerSelect"
        Text = "Customer Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAddCustomer As Button
    Friend WithEvents btnSubmit As Button
    Friend WithEvents cboCustomers As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
End Class
