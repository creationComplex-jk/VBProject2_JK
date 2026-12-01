Imports System.Data.SQLite

Public Class frmShowPilotFlights
    Dim intPilotID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
    End Sub

    Private Sub frmShowPassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strFlightQuery As String =
                $"
                SELECT (TFlights.intFlightID || ', ' || TFlights.strFlightNumber || ', ' || TFlights.dtmFlightDate || ', ' || TFlights.dtmTimeOfDeparture || ', ' || TFlights.dtmTimeOfLanding || ', ' || TFlights.intFromAirportID || ', ' || TFlights.intToAirportID || ', ' || TFlights.intMilesFlown || ', ' || TPlanes.strPlaneNumber) AS FlightData
                FROM TPlanes JOIN TFlights JOIN TPilotFlights JOIN TPilots
                ON TPlanes.intPlaneID = TFlights.intPlaneID AND TFlights.intFlightID = TPilotFlights.intFlightID AND TPilotFlights.intPilotID = TPilots.intPilotID
                WHERE TPilots.intPilotID = {intPilotID}
                "
            Using command As New SQLiteCommand(strFlightQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                lstCustomerFlights.DataSource = dataTable
                lstCustomerFlights.DisplayMember = "FlightData"
            End Using

            Dim strMilesQuery As String =
                $"
                SELECT SUM(intMilesFlown)
                FROM TFlights JOIN TPilotFlights JOIN TPilots
                ON TFlights.intPlaneID AND TFlights.intFlightID = TPilotFlights.intFlightID AND TPilotFlights.intPilotID = TPilots.intPilotID
                WHERE TPilots.intPilotID = {intPilotID}
                "
            Using command As New SQLiteCommand(strMilesQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    lblTotalMilesFlown.Text = reader.GetInt32(0)
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class