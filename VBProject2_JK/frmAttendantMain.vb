Public Class frmAttendantMain
    Dim intAttendantID As Integer ' A class variable
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub btnUpdateAttendants_Click(sender As Object, e As EventArgs) Handles btnUpdateAttendants.Click
        Dim frmAttendantUpdate As New frmAttendantUpdate(intAttendantID)
        frmAttendantUpdate.ShowDialog()
    End Sub

    Private Sub btnShowAttendantFlights_Click(sender As Object, e As EventArgs) Handles btnShowAttendantFlights.Click
        Dim frmAttendantShowFlights As New frmAttendantShowFlights(intAttendantID)
        frmAttendantShowFlights.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class