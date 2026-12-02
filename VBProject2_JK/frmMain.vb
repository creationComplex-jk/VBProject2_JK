Public Class frmMain
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        frmCustomerSelect.ShowDialog()
    End Sub

    Private Sub btnPilot_Click(sender As Object, e As EventArgs) Handles btnPilot.Click
        frmPilotSelect.ShowDialog()
    End Sub

    Private Sub btnAttendant_Click(sender As Object, e As EventArgs) Handles btnAttendant.Click
        frmAttendantSelect.ShowDialog()
    End Sub

    Private Sub btnAdministration_Click(sender As Object, e As EventArgs) Handles btnAdministration.Click
        MessageBox.Show("Under Construction.")
        btnAdministration.Enabled = False
    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        'Console.WriteLine("lorem ipsum")
        frmOverallStatistics.ShowDialog()
    End Sub
End Class
