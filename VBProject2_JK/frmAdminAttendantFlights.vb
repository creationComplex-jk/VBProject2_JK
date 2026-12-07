Imports System.Data.SQLite

Public Class frmAdminAttendantFlights
    Private Sub frmAdminAttendantFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String =
                "
                SELECT intAttendantID, (strFirstName || ' ' || strLastName) AS strFullName
                FROM TAttendants
                "
            Using command As New SQLiteCommand(strQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboAttendants.DataSource = dataTable
                cboAttendants.DisplayMember = "strFullName"
                cboAttendants.ValueMember = "intAttendantID"
            End Using

            Dim strFlightQuery As String =
                "
                SELECT intFlightID, strFlightNumber
                FROM TFlights
                "
            Using command As New SQLiteCommand(strFlightQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboFlights.DataSource = dataTable
                cboFlights.DisplayMember = "strFlightNumber"
                cboFlights.ValueMember = "intFlightID"
            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim intNextPrimaryKey As Integer
            Dim strKeyQuery As String =
                "
                SELECT MAX(intAttendantFlightID) + 1
                FROM TAttendantFlights
                "
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
                $"
                INSERT INTO TAttendantFlights
                VALUES
                ({intNextPrimaryKey}, '{cboAttendants.SelectedValue}', '{cboFlights.SelectedValue}');
                "
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Flight Added!")
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class