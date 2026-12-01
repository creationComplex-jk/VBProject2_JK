Public Class frmPilotMain
    Dim intPilotID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
    End Sub

    Private Sub btnUpdatePilots_Click(sender As Object, e As EventArgs) Handles btnUpdatePilots.Click
        Dim frmUpdatePilots As New frmUpdatePilots(intPilotID)
        frmUpdatePilots.ShowDialog()
    End Sub

    Private Sub btnShowPilotFlights_Click(sender As Object, e As EventArgs) Handles btnShowPilotFlights.Click
        Dim frmShowPilotFlights As New frmShowPilotFlights(intPilotID)
        frmShowPilotFlights.ShowDialog()
    End Sub
End Class