Imports System.Data.SQLite

Public Class frmCustomerSelect
    Private Sub frmCustomerSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strQuery As String =
            "SELECT strFirstName,
                    strLastName
            FROM TPassengers;"
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim strFirstName As String = reader.GetString(0)
                        Dim strLastName As String = reader.GetString(1)
                        Dim strFullName As String = strFirstName & " " & strLastName
                        cboPassengers.Items.Add(strFullName)

                    End While
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim frmCustomerMainMenu As New frmCustomerMainMenu(cboPassengers.SelectedValue)
        frmCustomerMainMenu.ShowDialog()

    End Sub

    Private Sub btnNewCustomer_Click(sender As Object, e As EventArgs) Handles btnNewCustomer.Click
        Dim frmCustomerAdd As New frmCustomerAdd
        frmCustomerAdd.ShowDialog()

    End Sub

End Class