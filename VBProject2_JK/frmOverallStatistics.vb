Imports System.Data.SQLite

Public Class frmOverallStatistics
    Private Sub frmOverallStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strCustomersQuery As String =
                "
                SELECT COUNT(intPassengerID)
                FROM TPassengers
                "
            Dim strFlightsQuery As String =
                "
                SELECT COUNT(intFlightPassengerID)
                FROM TFlightPassengers
                "
            Dim strMilesQuery As String =
                "
                SELECT AVG(intMilesFlown)
                FROM TFLights
                "
            Dim strPilotsQuery As String =
                "
                SELECT (strFirstName || ' ' || strLastName || ': ' || SUM(intMilesFlown) || ' Miles Flown') AS strPilotStatistics
                FROM TPilots LEFT JOIN TPilotFlights LEFT JOIN TFlights
                ON TPilots.intPilotID = TPilotFlights.intPilotID AND TPilotFlights.intFlightID = TFlights.intFlightID
                GROUP BY TPilots.intPilotID
                ORDER BY TPilots.intPilotID
                "
            Dim strAttendantsQuery As String =
                "
                SELECT (strFirstName || ' ' || strLastName || ': ' || SUM(intMilesFlown) || ' Miles Flown') AS strAttendantStatistics
                FROM TAttendants LEFT JOIN TAttendantFlights LEFT JOIN TFlights
                ON TAttendants.intAttendantID = TAttendantFlights.intAttendantID AND TAttendantFlights.intFlightID = TFlights.intFlightID
                GROUP BY TAttendants.intAttendantID
                ORDER BY TAttendants.intAttendantID
                "
            Using command As New SQLiteCommand(strCustomersQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    lblTotalCustomers.Text = reader.GetInt32(0)
                End Using
            End Using

            Using command As New SQLiteCommand(strFlightsQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    lblTotalFlights.Text = reader.GetInt32(0)
                End Using
            End Using

            Using command As New SQLiteCommand(strMilesQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    lblAverageMiles.Text = reader.GetFloat(0)
                End Using
            End Using

            Using command As New SQLiteCommand(strPilotsQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)
                Dim intCount = 0
                For Each row As DataRow In dataTable.Rows
                    intCount += 1
                    If row.IsNull("strPilotStatistics") = True Then
                        Call Null_Handler(conn, row, "Pilot", intCount)
                    End If
                Next
                lstPilots.DataSource = dataTable
                lstPilots.DisplayMember = "strPilotStatistics"
            End Using

            Using command As New SQLiteCommand(strAttendantsQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)
                Dim intCount = 0
                For Each row As DataRow In dataTable.Rows
                    intCount += 1
                    If row.IsNull("strAttendantStatistics") = True Then
                        Call Null_Handler(conn, row, "Attendant", intCount)
                    End If
                Next
                lstAttendants.DataSource = dataTable
                lstAttendants.DisplayMember = "strAttendantStatistics"
            End Using

        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub Null_Handler(ByRef conn As SQLiteConnection, row As DataRow, ByVal strSubject As String, ByVal intCount As Integer)
        Dim strReplacementQuery As String =
            $"
            SELECT (strFirstName || ' ' || strLastName || ': 0 Miles Flown') AS strFullName
            FROM T{strSubject}s
            ORDER BY int{strSubject}ID
            "
        Using nullcommand As New SQLiteCommand(strReplacementQuery, conn)
            Using reader As SQLiteDataReader = nullcommand.ExecuteReader()
                For y As Integer = 1 To intCount
                    reader.Read()
                Next
                row($"str{strSubject}Statistics") = reader.GetString(0)
            End Using
        End Using
    End Sub
End Class