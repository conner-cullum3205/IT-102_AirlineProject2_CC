Imports System.Data.SQLite

Public Class frmAttendantAdd
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextPrimaryKey As Integer
        Dim strFirstName As String = txtFirstName.Text
        Dim strLastName As String = txtLastName.Text
        Dim strEmployeeID As String = txtEmployeeID.Text
        Dim dtmDateOfHire As String = txtDateOfHire.Text
        Dim dtmDateOfTermination As String = txtDateOfTermination.Text

        If strFirstName = "" Or strLastName = "" Or strEmployeeID = "" Or dtmDateOfHire = "" Or dtmDateOfTermination = "" Then
            MessageBox.Show("Please fill out all fields.")
        Else
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Dim strPrimaryKeyQuery As String = "SELECT MAX(intAttendantID) + 1 FROM TAttendants;"
                Using command As New SQLiteCommand(strPrimaryKeyQuery, conn)
                    Using reader As SQLiteDataReader = command.ExecuteReader()
                        reader.Read()
                        intNextPrimaryKey = reader.GetInt32(0)
                    End Using
                End Using

                Dim strInsertQuery As String =
                $"INSERT INTO TAttendants VALUES
                ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', 
                '{strEmployeeID}', '{dtmDateOfHire}', {dtmDateOfTermination});"
                Using command As New SQLiteCommand(strInsertQuery, conn)
                    command.ExecuteNonQuery()

                End Using
            End Using

            MessageBox.Show("Attendant added successfully.")

        End If
    End Sub
End Class