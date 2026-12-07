Public Class frmCustomerMain
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
    End Sub

    Private Sub btnUpdateCustomer_Click(sender As Object, e As EventArgs) Handles btnUpdateCustomer.Click
        Dim frmCustomerUpdate As New frmCustomerUpdate(intCustomerID)
        frmCustomerUpdate.ShowDialog()
    End Sub

    Private Sub btnCustomerFlights_Click(sender As Object, e As EventArgs) Handles btnCustomerFlights.Click
        Dim frmCustomerFlights As New frmCustomerFlights(intCustomerID)
        frmCustomerFlights.ShowDialog()
    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click
        Dim frmShowFlights As New frmCustomerShowFlights(intCustomerID)
        frmShowFlights.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class