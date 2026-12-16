Imports System.Data.SQLite

Public Class frmPilotSelect
    Private Sub frmPilotSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPilotQuery As String =
                "SELECT intPilotID, strFirstName || ' ' || strLastName As strFullName
                FROM TPilots;"
            Using command As New SQLiteCommand(strPilotQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboPilots.DataSource = dataTable
                cboPilots.DisplayMember = "strFullName"
                cboPilots.ValueMember = "intPilotID"

            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim frmPilotMainMenu As New frmPilotMainMenu(cboPilots.SelectedValue)
        frmPilotMainMenu.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class