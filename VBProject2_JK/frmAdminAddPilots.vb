Imports System.Data.SQLite

Public Class frmAdminAddPilots
    Private Sub frmAdminAddPilots_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String =
                "
                SELECT intPilotRoleID, strPilotRole 
                FROM TPilotRoles
                "
            Using command As New SQLiteCommand(strQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboPilotRoles.DataSource = dataTable
                cboPilotRoles.DisplayMember = "strPilotRole"
                cboPilotRoles.ValueMember = "intPilotRoleID"
            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim intNextPrimaryKey As Integer
            Dim strKeyQuery As String =
                "
                SELECT MAX(intPilotID) + 1
                FROM TPilots
                "
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
                $"
                INSERT INTO TPilots
                VALUES
                ({intNextPrimaryKey}, '{txtFirstName.Text}', '{txtLastName.Text}', {txtEmployeeID.Text}, '{txtDateOfHire.Text}', '{txtDateOfTermination.Text}', '{txtDateOfLicense.Text}', {cboPilotRoles.SelectedValue});
                "
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Pilot Added!")
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class