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
        SuspendLayout()
        ' 
        ' btnAddCustomer
        ' 
        btnAddCustomer.Location = New Point(43, 162)
        btnAddCustomer.Name = "btnAddCustomer"
        btnAddCustomer.Size = New Size(118, 106)
        btnAddCustomer.TabIndex = 0
        btnAddCustomer.Text = "New Customer"
        btnAddCustomer.UseVisualStyleBackColor = True
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(353, 246)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(110, 63)
        btnSubmit.TabIndex = 1
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' cboCustomers
        ' 
        cboCustomers.FormattingEnabled = True
        cboCustomers.Location = New Point(353, 146)
        cboCustomers.Name = "cboCustomers"
        cboCustomers.Size = New Size(151, 28)
        cboCustomers.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(272, 149)
        Label1.Name = "Label1"
        Label1.Size = New Size(75, 20)
        Label1.TabIndex = 3
        Label1.Text = "Customer:"
        ' 
        ' frmCustomerSelect
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(567, 418)
        Controls.Add(Label1)
        Controls.Add(cboCustomers)
        Controls.Add(btnSubmit)
        Controls.Add(btnAddCustomer)
        Name = "frmCustomerSelect"
        Text = "frmCustomerSelect"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAddCustomer As Button
    Friend WithEvents btnSubmit As Button
    Friend WithEvents cboCustomers As ComboBox
    Friend WithEvents Label1 As Label
End Class
