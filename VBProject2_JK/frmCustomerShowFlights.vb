Imports System.Data.SQLite

Public Class frmCustomerShowFlights
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
    End Sub

    Private Sub frmCustomerShowFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strFlightQuery As String =
                $"
                SELECT (TFlights.intFlightID || ', ' || TFlights.strFlightNumber || ', ' || TFlights.dtmFlightDate || ', ' || TFlights.dtmTimeOfDeparture || ', ' || TFlights.dtmTimeOfLanding || ', ' || TFlights.intFromAirportID || ', ' || TFlights.intToAirportID || ', ' || TFlights.intMilesFlown || ', ' || TPlanes.strPlaneNumber) AS FlightData
                FROM TPlanes JOIN TFlights JOIN TFlightPassengers JOIN TPassengers
                ON TPlanes.intPlaneID = TFlights.intPlaneID AND TFlights.intFlightID = TFlightPassengers.intFlightID AND TFlightPassengers.intPassengerID = TPassengers.intPassengerID
                WHERE TPassengers.intPassengerID = {intCustomerID}
                "
            Using command As New SQLiteCommand(strFlightQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    If reader.Read() = Nothing Then
                        lstCustomerFlights.Items.Add("No Flights")
                    Else
                        reader.Close()
                        Dim adapter As New SQLiteDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        lstCustomerFlights.DataSource = dataTable
                        lstCustomerFlights.DisplayMember = "FlightData"
                    End If
                End Using
            End Using

            Dim strMilesQuery As String =
                $"
                SELECT SUM(intMilesFlown)
                FROM TFlights JOIN TFlightPassengers JOIN TPassengers
                ON TFlights.intPlaneID AND TFlights.intFlightID = TFlightPassengers.intFlightID AND TFlightPassengers.intPassengerID = TPassengers.intPassengerID
                WHERE TPassengers.intPassengerID = {intCustomerID}
                "
            Using command As New SQLiteCommand(strMilesQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    If reader.IsDBNull(0) = True Then
                        lblTotalMilesFlown.Text = 0
                    Else
                        lblTotalMilesFlown.Text = reader.GetInt32(0)
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class