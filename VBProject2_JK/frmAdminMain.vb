Public Class frmAdminMain
    Private Sub btnManagePilots_Click(sender As Object, e As EventArgs) Handles btnManagePilots.Click
        frmAdminPilots.ShowDialog()
    End Sub

    Private Sub btnManageAttendants_Click(sender As Object, e As EventArgs) Handles btnManageAttendants.Click
        frmAdminAttendants.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnAdminFlights_Click(sender As Object, e As EventArgs) Handles btnAdminFlights.Click
        frmAdminAddFlights.ShowDialog()










    End Sub
End Class