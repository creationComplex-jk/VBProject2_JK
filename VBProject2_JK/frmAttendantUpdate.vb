Imports System.Data.SQLite

Public Class frmAttendantUpdate
    Dim intAttendantID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub frmAttendantUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strAttendantsQuery As String =
                    $"
                    SELECT *
                    FROM TAttendants JOIN TStaff
                    ON intEmployeeTableKey = intAttendantID
                    WHERE intAttendantID = {intAttendantID} AND strEmployeeRole = 'Attendant'
                    "
            Using command As New SQLiteCommand(strAttendantsQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    txtFirstName.Text = reader.GetString(1)
                    txtLastName.Text = reader.GetString(2)
                    txtEmployeeID.Text = reader.GetString(3)
                    txtHireDate.Text = reader.GetString(4)
                    txtTerminationDate.Text = reader.GetString(5)
                    txtID.Text = reader.GetString(7)
                    txtPassword.Text = reader.GetString(8)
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
            Dim strUpdateQuery =
                $"
                UPDATE TAttendants 
                SET strFirstName = '{txtFirstName.Text}', strLastName = '{txtLastName.Text}', strEmployeeID = '{txtEmployeeID.Text}', dtmDateOfHire = '{txtHireDate.Text}', dtmDateOfTermination = '{txtTerminationDate.Text}'
                WHERE intAttendantID = {intAttendantID};

                UPDATE TStaff
                SET strEmployeeLoginID = '{txtID.Text}', strEmployeePassword = '{txtPassword.Text}'
                WHERE strEmployeeRole = 'Attendant' AND intEmployeeTableKey = {txtEmployeeID.Text}
                "
            Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.ExecuteNonQuery()
                MessageBox.Show("Information Updated!")
            End Using
        End Using
    End Sub
End Class