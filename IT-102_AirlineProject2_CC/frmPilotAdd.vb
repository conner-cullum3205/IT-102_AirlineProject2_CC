Imports System.Data.SQLite

Public Class frmPilotAdd
    Private Sub frmPilotAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPilotRoleQuery As String = "
            SELECT intPilotRoleID, strPilotRole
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
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextPrimaryKey As Integer
        Dim strFirstName As String = txtFirstName.Text
        Dim strLastName As String = txtLastName.Text
        Dim strEmployeeID As String = txtEmployeeID.Text
        Dim dtmDateOfHire As String = txtDateOfHire.Text
        Dim dtmDateOfTermination As String = txtDateOfTermination.Text
        Dim dtmDateOfLicense As String = txtDateOFLicense.Text
        Dim intPilotRoleID As Integer

        If strFirstName = "" Or strLastName = "" Or strEmployeeID = "" Or dtmDateOfHire = "" Or dtmDateOfTermination = "" Or dtmDateOfLicense = "" Then
            MessageBox.Show("Please fill out all fields.")
        Else
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Dim strPrimaryKeyQuery As String = "SELECT MAX(intPilotID) + 1 FROM TPilots;"
                Using command As New SQLiteCommand(strPrimaryKeyQuery, conn)
                    Using reader As SQLiteDataReader = command.ExecuteReader()
                        reader.Read()
                        intNextPrimaryKey = reader.GetInt32(0)
                    End Using
                End Using

                Dim strInsertQuery As String =
                $"INSERT INTO TPilots VALUES
                ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', 
                '{strEmployeeID}', '{dtmDateOfHire}', {dtmDateOfTermination}, '{dtmDateOfLicense}', 
                {intPilotRoleID});"
                Using command As New SQLiteCommand(strInsertQuery, conn)
                    command.ExecuteNonQuery()

                End Using
            End Using

            MessageBox.Show("Pilot added successfully.")

        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class