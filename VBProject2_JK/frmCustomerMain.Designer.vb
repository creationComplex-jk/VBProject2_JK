<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustomerMain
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
        btnUpdateCustomer = New Button()
        btnCustomerFlights = New Button()
        btnShowFlights = New Button()
        SuspendLayout()
        ' 
        ' btnUpdateCustomer
        ' 
        btnUpdateCustomer.Location = New Point(153, 87)
        btnUpdateCustomer.Name = "btnUpdateCustomer"
        btnUpdateCustomer.Size = New Size(141, 103)
        btnUpdateCustomer.TabIndex = 0
        btnUpdateCustomer.Text = "Update Customer Profile"
        btnUpdateCustomer.UseVisualStyleBackColor = True
        ' 
        ' btnCustomerFlights
        ' 
        btnCustomerFlights.Location = New Point(522, 87)
        btnCustomerFlights.Name = "btnCustomerFlights"
        btnCustomerFlights.Size = New Size(141, 103)
        btnCustomerFlights.TabIndex = 1
        btnCustomerFlights.Text = "Add Flight"
        btnCustomerFlights.UseVisualStyleBackColor = True
        ' 
        ' btnShowFlights
        ' 
        btnShowFlights.Location = New Point(342, 249)
        btnShowFlights.Name = "btnShowFlights"
        btnShowFlights.Size = New Size(141, 103)
        btnShowFlights.TabIndex = 2
        btnShowFlights.Text = "Show Flights"
        btnShowFlights.UseVisualStyleBackColor = True
        ' 
        ' frmCustomerMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnShowFlights)
        Controls.Add(btnCustomerFlights)
        Controls.Add(btnUpdateCustomer)
        Name = "frmCustomerMain"
        Text = "CustomerMain"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdateCustomer As Button
    Friend WithEvents btnCustomerFlights As Button
    Friend WithEvents btnShowFlights As Button
End Class
