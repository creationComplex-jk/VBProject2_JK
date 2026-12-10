Imports System.Data.SQLite

Public Class frmCustomerUpdate
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
    End Sub
    Private Sub frmUpdatePassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

            Dim strPassengerQuery As String =
                    $"
                    SELECT *
                    FROM TPassengers
                    WHERE intPassengerID = {intCustomerID}
                    "
            Using command As New SQLiteCommand(strPassengerQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    txtFirstName.Text = reader.GetString(1)
                    txtLastName.Text = reader.GetString(2)
                    txtAddress.Text = reader.GetString(3)
                    txtCity.Text = reader.GetString(4)
                    cboStates.SelectedValue = reader.GetInt32(5)
                    txtZip.Text = reader.GetString(6)
                    txtPhoneNumber.Text = reader.GetString(7)
                    txtEmail.Text = reader.GetString(8)
                    txtID.Text = reader.GetString(9)
                    txtPassword.Text = reader.GetString(10)
                End Using
            End Using
        End Using


    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strUpdateQuery As String =
                $"
                UPDATE TPassengers
                SET strFirstName = '{txtFirstName.Text}', strLastName = '{txtLastName.Text}', strAddress = '{txtAddress.Text}', strCity = '{txtCity.Text}', intStateID = '{cboStates.SelectedValue}', strZip = '{txtZip.Text}', strPhoneNumber = '{txtPhoneNumber.Text}', strEmail = '{txtEmail.Text}', strPassengerLoginID = '{txtID.Text}', strPassengerPassword = '{txtPassword.Text}'
                WHERE intPassengerID = {intCustomerID}
                "
            Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Information Updated!")
            End Using
        End Using
    End Sub
End Class