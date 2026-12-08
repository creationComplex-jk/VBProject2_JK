Imports System.Data.SQLite

Public Class frmEmployeeSelect
    Dim strLoginID As String
    Dim strLoginPassword As String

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
                SELECT strEmployeePassword, strEmployeeRole, intEmployeeTableKey
                FROM TStaff
                WHERE strEmployeeLoginID = '{strLoginID}'
                "
            Using command As New SQLiteCommand(strLoginQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    If reader.Read() = Nothing Then
                        MessageBox.Show("No employee under that ID")
                    Else
                        If reader.GetString(0) = strLoginPassword Then
                            Dim intEmployeeID As Integer = reader.GetInt32(2)
                            If reader.GetString(1) = "Admin" Then
                                frmAdminMain.ShowDialog()
                            ElseIf reader.GetString(1) = "Pilot" Then
                                Dim frmPilotMain As New frmPilotMain(intEmployeeID)
                                frmPilotMain.ShowDialog()
                            ElseIf reader.GetString(1) = "Attendant" Then
                                Dim frmAttendantMain As New frmAttendantMain(intEmployeeID)
                                frmAttendantMain.ShowDialog()
                            End If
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