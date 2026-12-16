Imports System.Data.SQLite

Public Class frmAttendantUpdate
    Dim intAttendantID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
        Console.WriteLine("Received value: " & intAttendantID)

    End Sub

    Private Sub frmAttendantUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPilotQuery As String =
                $"SELECT strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination
                FROM TAttendants
                WHERE intAttendantID = {intAttendantID};"
            Using command As New SQLiteCommand(strPilotQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    txtFirstName.Text = reader.GetString(0)
                    txtLastName.Text = reader.GetString(1)
                    txtEmployeeID.Text = reader.GetString(2)
                    txtDateOfHire.Text = reader.GetDateTime(3)
                    txtDateOfTermination.Text = reader.GetDateTime(4)

                End Using
            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As String
        Dim dtmDateOfHire As DateTime
        Dim dtmDateOfTermination As DateTime

        strFirstName = txtFirstName.Text
        strLastName = txtLastName.Text
        strEmployeeID = txtEmployeeID.Text
        dtmDateOfHire = txtDateOfHire.Text
        dtmDateOfTermination = txtDateOfTermination.Text

        Dim strUpdateQuery As String =
            $"UPDATE TAttendants
            SET strFirstName = '{strFirstName}',
                strLastName = '{strLastName}',
                strEmployeeID = '{strEmployeeID}',
                dtmDateOfHire = '{dtmDateOfHire}',
                dtmDateOfTermination = '{dtmDateOfTermination}'
            WHERE intAttendantID = {intAttendantID};"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.ExecuteNonQuery()

            End Using
        End Using

        MessageBox.Show("Attendant information updated successfully.")

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class