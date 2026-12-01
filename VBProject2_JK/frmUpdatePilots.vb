Imports System.Data.SQLite

Public Class frmUpdatePilots
    Dim intPilotID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
    End Sub

    Private Sub frmUpdatePilots_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strRoleQuery As String =
                "
                SELECT *
                FROM TPilotRoles
                "
            Using command As New SQLiteCommand(strRoleQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboPilotRole.DataSource = dataTable
                cboPilotRole.DisplayMember = "strPilotRole"
                cboPilotRole.ValueMember = "intPilotRoleID"
            End Using

            Dim strPilotsQuery As String =
                    $"
                    SELECT *
                    FROM TPilots
                    WHERE intPilotID = {intPilotID}
                    "
            Using command As New SQLiteCommand(strPilotsQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    txtFirstName.Text = reader.GetString(1)
                    txtLastName.Text = reader.GetString(2)
                    txtEmployeeID.Text = reader.GetString(3)
                    txtHireDate.Text = reader.GetString(4)
                    txtTerminationDate.Text = reader.GetString(5)
                    txtLicenseDate.Text = reader.GetString(6)
                    cboPilotRole.SelectedValue = reader.GetInt32(7)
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
                UPDATE TPilots
                SET strFirstName = '{txtFirstName.Text}', strLastName = '{txtLastName.Text}', strEmployeeID = '{txtEmployeeID.Text}', dtmDateOfHire = '{txtHireDate.Text}', dtmDateOfTermination = '{txtTerminationDate.Text}', dtmDateOfLicense = '{txtLicenseDate.Text}', intPilotRoleID = '{cboPilotRole.SelectedValue}'
                WHERE intPassengerID = {intPilotID}
                "
            Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Information Updated!")
            End Using
        End Using
    End Sub
End Class