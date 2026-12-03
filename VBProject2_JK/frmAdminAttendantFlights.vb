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
                FROM TPilotRoles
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

    End Sub
End Class