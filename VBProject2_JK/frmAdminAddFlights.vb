Imports System.Data.SQLite

Public Class frmAdminAddFlights

    Private Sub frmAdminAddFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strQuery As String =
                    "
                SELECT intPlaneID, strPlaneNumber 
                FROM TPlanes
                "
        Using command As New SQLiteCommand(strQuery, conn)
            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()
            adapter.Fill(dataTable)

            cboPlaneNumber.DataSource = dataTable
            cboPlaneNumber.DisplayMember = "strPlaneNumber"
            cboPlaneNumber.ValueMember = "intPlaneID"
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextFlightKey As Integer
        Dim strKeyQuery As String =
                "
            SELECT MAX(intFlightID) + 1
            FROM TFlights
            "
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                intNextFlightKey = reader.GetInt32(0)
            End Using
            End Using

        Dim strInsertQuery As String =
                $"
            INSERT INTO TPilots
            VALUES
            ({intNextFlightKey}, '{txtFlightNumber.Text}', '{txtFlightDate.Text}', {txtDepartureTime.Text}, '{txtLandingTime.Text}', {numOrigin.Value}, {numDestination.Value}, {numMilesFlown.Value}, {cboPlaneNumber.SelectedValue});
            "
        Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            MessageBox.Show("Flight Added!")
        End Using
        End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class