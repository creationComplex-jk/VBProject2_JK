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
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnUpdateCustomer
        ' 
        btnUpdateCustomer.Location = New Point(42, 43)
        btnUpdateCustomer.Margin = New Padding(5, 4, 5, 4)
        btnUpdateCustomer.Name = "btnUpdateCustomer"
        btnUpdateCustomer.Size = New Size(229, 154)
        btnUpdateCustomer.TabIndex = 0
        btnUpdateCustomer.Text = "Update Customer Profile"
        btnUpdateCustomer.UseVisualStyleBackColor = True
        ' 
        ' btnCustomerFlights
        ' 
        btnCustomerFlights.Location = New Point(350, 43)
        btnCustomerFlights.Margin = New Padding(5, 4, 5, 4)
        btnCustomerFlights.Name = "btnCustomerFlights"
        btnCustomerFlights.Size = New Size(229, 154)
        btnCustomerFlights.TabIndex = 1
        btnCustomerFlights.Text = "Add Flight"
        btnCustomerFlights.UseVisualStyleBackColor = True
        ' 
        ' btnShowFlights
        ' 
        btnShowFlights.Location = New Point(42, 260)
        btnShowFlights.Margin = New Padding(5, 4, 5, 4)
        btnShowFlights.Name = "btnShowFlights"
        btnShowFlights.Size = New Size(229, 154)
        btnShowFlights.TabIndex = 2
        btnShowFlights.Text = "Show Flights"
        btnShowFlights.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(350, 260)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(229, 154)
        btnExit.TabIndex = 25
        btnExit.Text = "Back"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmCustomerMain
        ' 
        AutoScaleDimensions = New SizeF(13F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(622, 455)
        Controls.Add(btnExit)
        Controls.Add(btnShowFlights)
        Controls.Add(btnCustomerFlights)
        Controls.Add(btnUpdateCustomer)
        Font = New Font("Comic Sans MS", 13F)
        Margin = New Padding(5, 4, 5, 4)
        Name = "frmCustomerMain"
        Text = "Customer Menu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnUpdateCustomer As Button
    Friend WithEvents btnCustomerFlights As Button
    Friend WithEvents btnShowFlights As Button
    Friend WithEvents btnExit As Button
End Class
