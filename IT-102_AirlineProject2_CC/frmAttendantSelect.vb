Imports System.Data.SQLite

Public Class frmAttendantSelect
    Private Sub frmAttendantSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strAttendantQuery As String =
                "SELECT intAttendantID, strFirstName || ' ' || strLastName As strFullName
                FROM TAttendants;"
            Using command As New SQLiteCommand(strAttendantQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboAttendants.DataSource = dataTable
                cboAttendants.DisplayMember = "strFullName"
                cboAttendants.ValueMember = "intAttendantID"

            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim frmAttendantMainMenu As New frmAttendantMainMenu(cboAttendants.SelectedValue)
        frmAttendantMainMenu.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class