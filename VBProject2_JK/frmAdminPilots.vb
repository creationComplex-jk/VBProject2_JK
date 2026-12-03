Public Class frmAdminPilots
    Private Sub btnAddPilots_Click(sender As Object, e As EventArgs) Handles btnAddPilots.Click
        frmAdminAddPilots.ShowDialog()
    End Sub

    Private Sub btnAddPilotFlights_Click(sender As Object, e As EventArgs) Handles btnAddPilotFlights.Click
        frmAdminPilotFlights.ShowDialog()
    End Sub
End Class