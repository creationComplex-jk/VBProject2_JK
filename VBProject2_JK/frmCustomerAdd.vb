Imports System.Data.SQLite

Public Class frmCustomerAdd
    Private Sub frmCustomerAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strStateQuery As String =
                    "
                SELECT *
                FROM TStates
                "
            Using command As New SQLiteCommand(strStateQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboStates.DataSource = dataTable
                cboStates.DisplayMember = "strState"
                cboStates.ValueMember = "intStateID"
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim intNextPrimaryKey As Integer
            Dim strKeyQuery As String =
                "
                SELECT MAX(intPassengerID) + 1 FROM TPassengers
                "
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strAddQuery As String =
                $"
                INSERT INTO TPassengers
                VALUES
                ({intNextPrimaryKey}, '{txtFirstName.Text}', '{txtLastName.Text}', '{txtAddress.Text}', '{txtCity.Text}', {cboStates.SelectedValue}, '{txtZip.Text}', '{txtPhoneNumber.Text}', '{txtEmail.Text}', '{txtID.Text}', '{txtPassword.Text}');
                "
            Using command As New SQLiteCommand(strAddQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Passenger Added!")
            End Using
        End Using
    End Sub
End Class