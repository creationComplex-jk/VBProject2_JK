Imports System.Data.SQLite

Public Class frmCustomerFlights
    Dim intCustomerID As Integer
    Dim intMilesFlown As Integer
    Dim intFlightsTaken As Integer
    Dim intPassengers As Integer
    Dim strPlaneType As String
    Dim strDestination As String
    Dim dblFinalFlightCost As Double
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
    End Sub
    Private Sub frmCustomerFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strFlightQuery As String =
            "
            SELECT *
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

        Dim strMilesQuery As String =
            $"
            SELECT SUM(intMilesFlown)
            FROM TPassengers JOIN TFlightPassengers JOIN TFlights
            ON TPassengers.intPassengerID = TFlightPassengers.intPassengerID AND TFlightPassengers.intFlightID = TFlights.intFlightID
            WHERE TPassengers.intPassengerID = {intCustomerID}
            GROUP BY TPassengers.intPassengerID
            "
        Using command As New SQLiteCommand(strMilesQuery, conn)
            Using reader As SQLiteDataReader = command.ExecuteReader()
                If reader.Read() = True Then
                    intMilesFlown = reader.GetInt32(0)
                Else
                    intMilesFlown = 0
                End If
            End Using
        End Using

        Dim strPassengerFlightsQuery As String =
            $"
            SELECT COUNT(TFlights.intFlightID)
            FROM TPassengers JOIN TFlightPassengers JOIN TFlights
            ON TPassengers.intPassengerID = TFlightPassengers.intPassengerID AND TFlightPassengers.intFlightID = TFlights.intFlightID
            WHERE TPassengers.intPassengerID = {intCustomerID}
            GROUP BY TPassengers.intPassengerID
            "
        Using command As New SQLiteCommand(strPassengerFlightsQuery, conn)
            Using reader As SQLiteDataReader = command.ExecuteReader()
                If reader.Read() = True Then
                    intFlightsTaken = reader.GetInt32(0)
                Else
                    intFlightsTaken = 0
                End If
            End Using
        End Using
    End Sub

    Private Sub Flight_Querying(sender As Object, e As EventArgs) Handles cboFlights.SelectedIndexChanged
        If TypeOf cboFlights.SelectedValue Is DataRowView OrElse cboFlights.SelectedValue Is Nothing Then
            Exit Sub
        Else
            Dim strPassengerQuery As String =
                $"
                SELECT COUNT(TFlightPassengers.intPassengerID)
                FROM TFlights JOIN TFlightPassengers
                ON TFlights.intFlightID = TFlightPassengers.intFlightID
                WHERE TFlights.intFlightID = {cboFlights.SelectedValue}
                "
            Using command As New SQLiteCommand(strPassengerQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intPassengers = reader.GetInt32(0)
                End Using
            End Using

            Dim strPlaneQuery As String =
                $"
                SELECT strPlaneType
                FROM TFlights JOIN TPlanes JOIN TPlaneTypes
                ON TFlights.intPlaneID = TPlanes.intPlaneID AND TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID
                WHERE TFlights.intFlightID = {cboFlights.SelectedValue}
                "
            Using command As New SQLiteCommand(strPlaneQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    strPlaneType = reader.GetString(0)
                End Using
            End Using

            Dim strDestinationQuery As String =
                $"
                SELECT TAirports.strAirportCode
                FROM TFlights JOIN TAirports
                ON TFlights.intToAirportID = TAirports.intAirportID
                WHERE TFlights.intFlightID = {cboFlights.SelectedValue}
                "
            Using command As New SQLiteCommand(strDestinationQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    strDestination = reader.GetString(0)
                End Using
            End Using
            Call Calculate_Prices()
        End If
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If TypeOf cboFlights.SelectedValue Is DataRowView OrElse cboFlights.SelectedValue Is Nothing Then
            Exit Sub
        Else
            Dim strSeatQuery As String =
                $"
                SELECT strSeat
                FROM TFlightPassengers
                WHERE intFlightID = {cboFlights.SelectedValue}
                "
            If radReservedSeat.Checked = True Then
                Using command As New SQLiteCommand(strSeatQuery, conn)
                    Using reader As SQLiteDataReader = command.ExecuteReader()
                        While reader.Read()
                            For Each row In reader
                                If txtSeatNumber.Text = reader.GetString(0) Then
                                    txtSeatNumber.Text = ""
                                    MessageBox.Show("That seat is already booked.")
                                    Exit Sub
                                End If
                            Next
                        End While
                    End Using
                End Using
            End If
        End If

        Call Calculate_Prices()

        Dim intNextPrimaryKey As Integer
        Dim strKeyQuery As String =
            "
            SELECT MAX(intFlightPassengerID) + 1
            FROM TFlightPassengers
            "
        Using command As New SQLiteCommand(strKeyQuery, conn)
            Using reader As SQLiteDataReader = command.ExecuteReader()
                reader.Read()
                intNextPrimaryKey = reader.GetInt32(0)
            End Using
        End Using

        Dim strAddQuery As String =
            $"
            INSERT INTO TFlightPassengers
            VALUES
            ({intNextPrimaryKey}, {cboFlights.SelectedValue}, {intCustomerID}, '{txtSeatNumber.Text}', {dblFinalFlightCost})
            "

        Using command As New SQLiteCommand(strAddQuery, conn)
            command.ExecuteNonQuery()
            MessageBox.Show("Flight Added!")
        End Using

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub Calculate_Prices()
        Dim intAge As Integer = numAge.Value
        Dim decCost As Decimal = 250
        Dim decReservedCost As Decimal
        Dim decDesignatedCost As Decimal
        If intMilesFlown > 750 Then
            decCost += 50
        End If
        If intPassengers > 8 Then
            decCost += 100
        ElseIf intPassengers < 4 Then
            decCost -= 50
        End If
        If strPlaneType = "Airbus A350" Then
            decCost += 35
        ElseIf strPlaneType = "Boeing 747-8" Then
            decCost -= 25
        End If
        If strDestination = "MIA" Then
            decCost += 15
        End If
        decReservedCost = decCost + 125
        decDesignatedCost = decCost
        If intAge >= 65 Then
            decReservedCost *= 0.8
            decDesignatedCost *= 0.8
        ElseIf intAge <= 5 Then
            decReservedCost *= 0.35
            decDesignatedCost *= 0.35
        End If
        If intFlightsTaken >= 5 Then
            If intFlightsTaken >= 10 Then
                decReservedCost *= 0.8
                decDesignatedCost *= 0.8
            Else
                decReservedCost *= 0.9
                decDesignatedCost *= 0.9
            End If
        End If
        radReservedSeat.Text = $"Reserved Seat: ${decReservedCost}"
        radDesignatedSeat.Text = $"Designated Seat at Check-In: ${decDesignatedCost}"
        If radReservedSeat.Checked = True Then
            dblFinalFlightCost = decReservedCost
            txtSeatNumber.Text = ""
        Else
            dblFinalFlightCost = decDesignatedCost
        End If
    End Sub

    Private Sub SeatOption_Chosen(sender As Object, e As EventArgs) Handles radReservedSeat.CheckedChanged, radDesignatedSeat.CheckedChanged
        Call Calculate_Prices()
        If radDesignatedSeat.Checked = True Then
            txtSeatNumber.Enabled = False
            txtSeatNumber.Text = "Check-In"
        Else
            txtSeatNumber.Enabled = True
        End If
    End Sub

    Private Sub numAge_ValueChanged(sender As Object, e As EventArgs) Handles numAge.ValueChanged
        Call Calculate_Prices()
    End Sub
End Class