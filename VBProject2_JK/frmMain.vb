Public Class frmMain
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        frmCustomerSelect.ShowDialog()
    End Sub

    Private Sub btnEmployee_Click(sender As Object, e As EventArgs) Handles btnEmployee.Click
        frmEmployeeSelect.ShowDialog()
    End Sub

    Private Sub btnAdministration_Click(sender As Object, e As EventArgs)
        frmAdminMain.ShowDialog
    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        frmOverallStatistics.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OpenDatabaseConnection()
    End Sub

    Private Sub frmMain_Close(sender As Object, e As EventArgs) Handles MyBase.FormClosing
        CloseDatabaseConnection()
    End Sub
End Class
