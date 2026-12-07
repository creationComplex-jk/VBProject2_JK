Imports System.Data.SQLite

Public Class frmCustomerFlights
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
    End Sub
    Private Sub frmCustomerFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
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
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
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
                ({intNextPrimaryKey}, {cboFlights.SelectedValue}, {intCustomerID}, '{txtSeatNumber.Text}')
                "

            Using command As New SQLiteCommand(strAddQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Flight Added!")
            End Using
        End Using

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class