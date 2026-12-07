Imports System.Data.SQLite

Public Class frmCustomerSelect
    Private Sub frmCustomerSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPassengerQuery As String =
                "
                SELECT intPassengerID, (strFirstName || ' ' || strLastName) AS strFullName
                FROM TPassengers
                "
            Using command As New SQLiteCommand(strPassengerQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboCustomers.DataSource = dataTable
                cboCustomers.DisplayMember = "strFullName"
                cboCustomers.ValueMember = "intPassengerID"
            End Using
        End Using
    End Sub

    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles btnAddCustomer.Click
        frmCustomerAdd.Show()
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim frmCustomerMain As New frmCustomerMain(cboCustomers.SelectedValue)
        frmCustomerMain.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class