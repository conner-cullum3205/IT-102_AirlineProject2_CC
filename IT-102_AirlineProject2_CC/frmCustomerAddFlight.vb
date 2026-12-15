Imports System.Data.SQLite

Public Class frmCustomerAddFlight
    Dim intCustomerID As Integer
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue

    End Sub

    Private Sub frmCustomerAddFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String =
            "SELECT intFlightID, strFlightNumber
            FROM TFlights;"
            Using command As New SQLiteCommand(strQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboFlights.DataSource = dataTable
                cboFlights.DisplayMember = "strFlightNumber"
                cboFlights.ValueMember = "intFlightID"

            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextPrimaryKey As Integer
        Dim strSeat As String
        Dim intFlightID As Integer

        strSeat = txtSeat.Text
        intFlightID = cboFlights.SelectedValue

        MessageBox.Show("Passenger Flight information added successfully.")

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT MAX(intPassengerFlights) + 1 FROM TPassengerFlights;"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using
            Dim strInsertQuery As String =
            $"INSERT INTO TPassengerFlights VALUES
            ({intNextPrimaryKey}, {intCustomerID}, {intFlightID}, {strSeat});"
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()

            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class