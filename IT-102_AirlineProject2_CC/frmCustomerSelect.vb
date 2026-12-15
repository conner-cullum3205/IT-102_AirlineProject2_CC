Imports System.Data.SQLite

Public Class frmCustomerSelect
    Private Sub frmCustomerSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPassengerQuery As String =
                "SELECT intPassengerID, strFirstName || ' ' || strLastName As strFullName
                FROM TPassengers;"
            Using command As New SQLiteCommand(strPassengerQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboPassengers.DataSource = dataTable
                cboPassengers.DisplayMember = "strFullName"
                cboPassengers.ValueMember = "intPassengerID"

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

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class