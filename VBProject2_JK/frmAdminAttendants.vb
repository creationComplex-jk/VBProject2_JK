Public Class frmAdminAttendants
    Private Sub btnAddAttendants_Click(sender As Object, e As EventArgs) Handles btnAddAttendants.Click
        frmAdminAddAttendants.ShowDialog()
    End Sub

    Private Sub btnAddAttendantFlights_Click(sender As Object, e As EventArgs) Handles btnAddAttendantFlights.Click
        frmAdminAttendantFlights.ShowDialog()
    End Sub
End Class