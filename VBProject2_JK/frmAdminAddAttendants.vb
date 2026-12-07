Imports System.Data.SQLite

Public Class frmAdminAddAttendants
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim intNextPrimaryKey As Integer
            Dim strKeyQuery As String =
                "
                SELECT MAX(intAttendantID) + 1
                FROM TAttendants
                "
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
                $"
                INSERT INTO TAttendants
                VALUES
                ({intNextPrimaryKey}, '{txtFirstName.Text}', '{txtLastName.Text}', {txtEmployeeID.Text}, '{txtDateOfHire.Text}', '{txtDateOfTermination.Text}');
                "
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Attendant Added!")
            End Using
        End Using
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class