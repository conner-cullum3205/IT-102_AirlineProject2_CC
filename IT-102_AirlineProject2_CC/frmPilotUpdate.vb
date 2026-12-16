Imports System.Data.SQLite

Public Class frmPilotUpdate
    Dim intPilotID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intPilotID = intReceivedValue
        'Console.WriteLine("Received value: " & intPilotID)

    End Sub

    Private Sub frmPilotUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPilotRoleQuery As String =
                "SELECT intPilotRoleID, strPilotRole
                FROM TPilotRoles;"
            Using command As New SQLiteCommand(strPilotRoleQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)
                cboPilotRole.DataSource = dataTable
                cboPilotRole.DisplayMember = "strPilotRole"
                cboPilotRole.ValueMember = "intPilotRoleID"

            End Using
        End Using

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPilotQuery As String =
                $"SELECT strFirstName, strLastName, strEmployeeID, dtmDateOfHire, dtmDateOfTermination, dtmDateOfLicense, intPilotRoleID
                FROM TPilots
                WHERE intPilotID = {intPilotID};"
            Using command As New SQLiteCommand(strPilotQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    txtFirstName.Text = reader.GetString(0)
                    txtLastName.Text = reader.GetString(1)
                    txtEmployeeID.Text = reader.GetString(2)
                    txtDateOfHire.Text = reader.GetDateTime(3)
                    txtDateOfTermination.Text = reader.GetDateTime(4)
                    txtDateOFLicense.Text = reader.GetDateTime(5)
                    cboPilotRole.SelectedValue = reader.GetInt32(6)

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
        Dim dtmDateOfLicense As DateTime
        Dim intPilotRoleID As Integer

        strFirstName = txtFirstName.Text
        strLastName = txtLastName.Text
        strEmployeeID = txtEmployeeID.Text
        dtmDateOfHire = txtDateOfHire.Text
        dtmDateOfTermination = txtDateOfTermination.Text
        dtmDateOfLicense = txtDateOFLicense.Text
        intPilotRoleID = cboPilotRole.SelectedValue

        Dim strUpdateQuery As String =
            $"UPDATE TPilots
            SET strFirstName = '{strFirstName}',
                strLastName = '{strLastName}',
                strEmployeeID = '{strEmployeeID}',
                dtmDateOfHire = '{dtmDateOfHire}',
                dtmDateOfTermination = '{dtmDateOfTermination}',
                dtmDateOfLicense = '{dtmDateOfLicense}',
                intPilotRoleID = {intPilotRoleID}
            WHERE intPilotID = {intPilotID};"

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.ExecuteNonQuery()

            End Using
        End Using

        MessageBox.Show("Pilot information updated successfully.")

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class