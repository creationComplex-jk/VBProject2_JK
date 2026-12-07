Imports System.Data.SQLite

Public Class frmAdminPilotFlights
    Private Sub frmAdminPilotFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPilotQuery As String =
                "
                SELECT intPilotID, (strFirstName || ' ' || strLastName) AS strFullName
                FROM TPilots
                "
            Using command As New SQLiteCommand(strPilotQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboPilots.DataSource = dataTable
                cboPilots.DisplayMember = "strFullName"
                cboPilots.ValueMember = "intPilotID"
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
                SELECT MAX(intPilotFlightID) + 1
                FROM TPilotFlights
                "
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
                $"
                INSERT INTO TPilotFlights
                VALUES
                ({intNextPrimaryKey}, {cboPilots.SelectedValue}, {cboFlights.SelectedValue});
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