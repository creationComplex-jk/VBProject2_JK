Imports System.Data.SQLite

Public Class frmCustomerSelect
    Dim strLoginID As String
    Dim strLoginPassword As String

    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles btnAddCustomer.Click
        frmCustomerAdd.Show()
    End Sub

    Private Sub txtLoginID_TextChanged(sender As Object, e As EventArgs) Handles txtLoginID.TextChanged
        strLoginID = txtLoginID.Text
    End Sub

    Private Sub txtLoginPassword_TextChanged(sender As Object, e As EventArgs) Handles txtLoginPassword.TextChanged
        strLoginPassword = txtLoginPassword.Text
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strLoginQuery As String =
                $"
                SELECT strPassengerPassword, intPassengerID
                FROM TPassengers
                WHERE strPassengerLoginID = '{strLoginID}'
                "
            Using command As New SQLiteCommand(strLoginQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    If reader.Read() = Nothing Then
                        MessageBox.Show("No customer under that ID")
                    Else
                        If reader.GetString(0) = strLoginPassword Then
                            Dim intCustomerID As Integer = reader.GetInt32(1)
                            Dim frmCustomerMain As New frmCustomerMain(intCustomerID)
                            frmCustomerMain.ShowDialog()
                        Else
                            MessageBox.Show($"Incorrect password for {strLoginID}")
                        End If

                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub


End Class